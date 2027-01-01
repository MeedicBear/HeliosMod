#include "reflection.hpp"

#include <windows.h>

#include <cctype>
#include <cstdio>
#include <cstdlib>
#include <cstring>
#include <sstream>
#include <unordered_set>
#include <vector>

namespace helios {
namespace {

struct PatternByte {
    uint8_t value{0};
    bool wildcard{false};
};

std::vector<PatternByte> ParsePattern(const std::string& pattern) {
    std::vector<PatternByte> result;
    std::istringstream iss(pattern);
    std::string token;
    while (iss >> token) {
        if (token == "?" || token == "??") {
            result.push_back({0, true});
        } else {
            char* end = nullptr;
            const unsigned long val = std::strtoul(token.c_str(), &end, 16);
            if (end != token.c_str()) {
                result.push_back({static_cast<uint8_t>(val & 0xFF), false});
            }
        }
    }
    return result;
}

std::string ExtractJsonString(const std::string& text, const std::string& key, std::size_t start_pos = 0) {
    const std::string needle = "\"" + key + "\"";
    const auto kpos = text.find(needle, start_pos);
    if (kpos == std::string::npos) return {};
    const auto colon = text.find(':', kpos + needle.size());
    if (colon == std::string::npos) return {};
    const auto q1 = text.find('"', colon + 1);
    if (q1 == std::string::npos) return {};
    const auto q2 = text.find('"', q1 + 1);
    if (q2 == std::string::npos) return {};
    return text.substr(q1 + 1, q2 - q1 - 1);
}

std::string ReadNarrowFile(const std::wstring& path) {
    FILE* f = _wfopen(path.c_str(), L"rb");
    if (!f) return {};
    std::string content;
    char buf[4096];
    std::size_t n = 0;
    while ((n = std::fread(buf, 1, sizeof(buf), f)) > 0) {
        content.append(buf, n);
    }
    std::fclose(f);
    return content;
}

bool IsLiveInstance(const ue4::UObjectBase* obj, const std::string& name) {
    if (!obj) return false;
    if ((obj->object_flags & (ue4::kRfClassDefaultObject | ue4::kRfArchetypeObject)) != 0) {
        return false;
    }
    if (name.rfind("Default__", 0) == 0) {
        return false;
    }
    return true;
}

}  // namespace

std::uintptr_t ReflectionManager::ScanPattern(const std::uint8_t* base, std::size_t size, const std::string& pattern) {
    const auto bytes = ParsePattern(pattern);
    if (!base || bytes.empty() || size < bytes.size()) {
        return 0;
    }

    const std::size_t pat_len = bytes.size();
    const std::size_t limit = size - pat_len;

    // Find first non-wildcard anchor byte so std::memchr (SIMD in UCRT) can skip non-matching spans.
    std::size_t anchor_idx = pat_len;
    for (std::size_t j = 0; j < pat_len; ++j) {
        if (!bytes[j].wildcard) {
            anchor_idx = j;
            break;
        }
    }

    if (anchor_idx == pat_len) {
        return reinterpret_cast<std::uintptr_t>(base);
    }

    const uint8_t anchor_val = bytes[anchor_idx].value;
    std::size_t i = 0;
    while (i <= limit) {
        const std::size_t remaining = (limit - i) + 1;
        const auto* hit = static_cast<const uint8_t*>(
            std::memchr(base + i + anchor_idx, anchor_val, remaining));
        if (!hit) {
            return 0;
        }
        const std::size_t candidate = static_cast<std::size_t>(hit - base) - anchor_idx;
        bool match = true;
        for (std::size_t j = 0; j < pat_len; ++j) {
            if (!bytes[j].wildcard && base[candidate + j] != bytes[j].value) {
                match = false;
                break;
            }
        }
        if (match) {
            return reinterpret_cast<std::uintptr_t>(base + candidate);
        }
        i = candidate + 1;
    }
    return 0;
}

static std::string ExtractJsonStringBounded(const std::string& text,
                                            const std::string& key,
                                            std::size_t start_pos,
                                            std::size_t end_pos) {
    const std::string needle = "\"" + key + "\"";
    const auto kpos = text.find(needle, start_pos);
    if (kpos == std::string::npos || kpos >= end_pos) return {};
    const auto colon = text.find(':', kpos + needle.size());
    if (colon == std::string::npos || colon >= end_pos) return {};
    const auto q1 = text.find('"', colon + 1);
    if (q1 == std::string::npos || q1 >= end_pos) return {};
    const auto q2 = text.find('"', q1 + 1);
    if (q2 == std::string::npos || q2 >= end_pos) return {};
    return text.substr(q1 + 1, q2 - q1 - 1);
}

static int32_t ExtractJsonIntBounded(const std::string& text,
                                     const std::string& key,
                                     std::size_t start_pos,
                                     std::size_t end_pos,
                                     int32_t fallback = 0) {
    const std::string needle = "\"" + key + "\"";
    const auto kpos = text.find(needle, start_pos);
    if (kpos == std::string::npos || kpos >= end_pos) return fallback;
    const auto colon = text.find(':', kpos + needle.size());
    if (colon == std::string::npos || colon >= end_pos) return fallback;
    std::size_t pos = colon + 1;
    while (pos < end_pos && std::isspace(static_cast<unsigned char>(text[pos]))) ++pos;
    char* end = nullptr;
    const long val = std::strtol(text.c_str() + pos, &end, 10);
    return (end != text.c_str() + pos) ? static_cast<int32_t>(val) : fallback;
}

static std::size_t FindMatchingBrace(const std::string& text, std::size_t open_pos, char open_ch, char close_ch) {
    if (open_pos >= text.size() || text[open_pos] != open_ch) return std::string::npos;
    int depth = 0;
    bool in_str = false;
    for (std::size_t i = open_pos; i < text.size(); ++i) {
        const char c = text[i];
        if (in_str) {
            if (c == '\\') { ++i; continue; }
            if (c == '"') in_str = false;
            continue;
        }
        if (c == '"') in_str = true;
        else if (c == open_ch) ++depth;
        else if (c == close_ch) {
            if (--depth == 0) return i;
        }
    }
    return std::string::npos;
}

static std::string ComputeExeFingerprint(const std::wstring& exe_path) {
    WIN32_FILE_ATTRIBUTE_DATA fad{};
    if (!GetFileAttributesExW(exe_path.c_str(), GetFileExInfoStandard, &fad)) {
        return {};
    }
    const uint64_t size = (static_cast<uint64_t>(fad.nFileSizeHigh) << 32) | fad.nFileSizeLow;
    char buf[96];
    std::snprintf(buf, sizeof(buf), "%llx-%08lx-%08lx",
                  static_cast<unsigned long long>(size),
                  static_cast<unsigned long>(fad.ftLastWriteTime.dwHighDateTime),
                  static_cast<unsigned long>(fad.ftLastWriteTime.dwLowDateTime));
    return buf;
}

static std::string WideToUtf8Simple(const std::wstring& ws) {
    if (ws.empty()) return {};
    const int len = WideCharToMultiByte(CP_UTF8, 0, ws.c_str(), static_cast<int>(ws.size()), nullptr, 0, nullptr, nullptr);
    if (len <= 0) return {};
    std::string out(static_cast<std::size_t>(len), '\0');
    WideCharToMultiByte(CP_UTF8, 0, ws.c_str(), static_cast<int>(ws.size()), out.data(), len, nullptr, nullptr);
    return out;
}

static bool WriteFileAtomic(const std::wstring& path, const std::string& content) {
    const std::wstring tmp = path + L".tmp";
    FILE* f = _wfopen(tmp.c_str(), L"wb");
    if (!f) return false;
    const std::size_t written = std::fwrite(content.data(), 1, content.size(), f);
    std::fclose(f);
    if (written != content.size()) {
        DeleteFileW(tmp.c_str());
        return false;
    }
    return MoveFileExW(tmp.c_str(), path.c_str(), MOVEFILE_REPLACE_EXISTING | MOVEFILE_WRITE_THROUGH) != 0;
}

// Minimal Win64 SYMBOL_INFO layout (zero dependency on MinGW dbghelp.h).
#pragma pack(push, 8)
struct MinSymbolInfo {
    uint32_t size_of_struct;  // 0x00 (must be 88)
    uint32_t type_index;      // 0x04
    uint64_t reserved[2];     // 0x08
    uint32_t index;           // 0x18
    uint32_t size;            // 0x1C
    uint64_t mod_base;        // 0x20
    uint32_t flags;           // 0x28
    uint32_t pad0;            // 0x2C
    uint64_t value;           // 0x30
    uint64_t address;         // 0x38 (56)
    uint32_t reg;             // 0x40
    uint32_t scope;           // 0x44
    uint32_t tag;             // 0x48
    uint32_t name_len;        // 0x4C
    uint32_t max_name_len;    // 0x50
    char name[256];           // 0x54
};
#pragma pack(pop)
static_assert(offsetof(MinSymbolInfo, address) == 56, "MinSymbolInfo::address offset mismatch");
static_assert(offsetof(MinSymbolInfo, max_name_len) == 80, "MinSymbolInfo::max_name_len offset mismatch");
static_assert(offsetof(MinSymbolInfo, name) == 84, "MinSymbolInfo::name offset mismatch");

bool ReflectionManager::LoadSignaturesFile(const std::wstring& path) {
    const std::string json = ReadNarrowFile(path);
    if (json.empty()) {
        return false;
    }

    const auto slash = path.find_last_of(L"\\/");
    signatures_dir_ = (slash == std::wstring::npos) ? std::wstring{} : path.substr(0, slash);

    const std::string build = ExtractJsonString(json, "serverBuild");
    if (!build.empty()) {
        server_build_ = build;
    }

    static const char* kKeys[] = {"GUObjectArray", "GNames", "ProcessEvent", "UWorldTick", "GLogGet", "GLogSerialize"};
    for (const char* key : kKeys) {
        const std::string needle = std::string("\"") + key + "\"";
        const auto kpos = json.find(needle);
        if (kpos == std::string::npos) continue;
        const auto obj_start = json.find('{', kpos + needle.size());
        if (obj_start == std::string::npos) continue;
        const auto obj_end = FindMatchingBrace(json, obj_start, '{', '}');
        if (obj_end == std::string::npos) continue;

        SignatureEntry entry;
        entry.status = ExtractJsonStringBounded(json, "status", obj_start, obj_end);
        entry.pattern = ExtractJsonStringBounded(json, "pattern", obj_start, obj_end);
        entry.rip_relative_offset = ExtractJsonIntBounded(json, "ripRelativeOffset", obj_start, obj_end, 0);
        entry.instruction_length = ExtractJsonIntBounded(json, "instructionLength", obj_start, obj_end, 0);
        entry.pdb_symbol = ExtractJsonStringBounded(json, "pdbSymbol", obj_start, obj_end);

        const auto fb_key = json.find("\"fallbackPatterns\"", obj_start);
        if (fb_key != std::string::npos && fb_key < obj_end) {
            const auto arr_start = json.find('[', fb_key);
            const auto arr_end = (arr_start != std::string::npos) ? FindMatchingBrace(json, arr_start, '[', ']') : std::string::npos;
            if (arr_start != std::string::npos && arr_end != std::string::npos && arr_end < obj_end) {
                std::size_t cursor = arr_start + 1;
                while (cursor < arr_end) {
                    const auto c_start = json.find('{', cursor);
                    if (c_start == std::string::npos || c_start >= arr_end) break;
                    const auto c_end = FindMatchingBrace(json, c_start, '{', '}');
                    if (c_end == std::string::npos || c_end > arr_end) break;
                    PatternCandidate cand;
                    cand.pattern = ExtractJsonStringBounded(json, "pattern", c_start, c_end);
                    cand.rip_relative_offset = ExtractJsonIntBounded(json, "ripRelativeOffset", c_start, c_end, entry.rip_relative_offset);
                    cand.instruction_length = ExtractJsonIntBounded(json, "instructionLength", c_start, c_end, entry.instruction_length);
                    if (!cand.pattern.empty()) {
                        entry.fallback_patterns.push_back(std::move(cand));
                    }
                    cursor = c_end + 1;
                }
            }
        }

        signatures_[key] = std::move(entry);
    }

    return true;
}

bool ReflectionManager::ResolveMissingFromLocalPdb(const std::wstring& cache_path,
                                                   const std::uint8_t* module_base,
                                                   std::size_t module_size,
                                                   std::map<std::string, void*>& resolved_ptrs,
                                                   std::map<std::string, std::string>& sources,
                                                   std::vector<std::string>& logs) const {
    static const char* kKeys[] = {"GUObjectArray", "GNames", "ProcessEvent", "UWorldTick", "GLogGet", "GLogSerialize"};
    std::vector<std::string> missing;
    for (const char* key : kKeys) {
        auto it = resolved_ptrs.find(key);
        if (it == resolved_ptrs.end() || it->second == nullptr) {
            missing.emplace_back(key);
        }
    }
    if (missing.empty()) return false;

    wchar_t exe_buf[MAX_PATH]{};
    const DWORD exe_len = GetModuleFileNameW(nullptr, exe_buf, MAX_PATH);
    if (exe_len == 0 || exe_len >= MAX_PATH) return false;
    const std::wstring exe_path(exe_buf, exe_len);
    const auto slash = exe_path.find_last_of(L"\\/");
    const std::wstring exe_dir = (slash == std::wstring::npos) ? std::wstring{} : exe_path.substr(0, slash);
    const std::string fingerprint = ComputeExeFingerprint(exe_path);

    // 1) Fast path: check signatures.cache.json matching this exact executable fingerprint.
    std::map<std::string, std::uintptr_t> cached_rvas;
    if (!cache_path.empty() && !fingerprint.empty()) {
        const std::string cache_json = ReadNarrowFile(cache_path);
        if (!cache_json.empty() && ExtractJsonString(cache_json, "exeFingerprint") == fingerprint) {
            for (const char* key : kKeys) {
                const std::string rva_hex = ExtractJsonString(cache_json, key);
                if (!rva_hex.empty()) {
                    char* end = nullptr;
                    const unsigned long long rva = std::strtoull(rva_hex.c_str(), &end, 16);
                    if (end != rva_hex.c_str() && rva > 0 && rva < module_size) {
                        cached_rvas[key] = static_cast<std::uintptr_t>(rva);
                    }
                }
            }
        }
    }

    std::vector<std::string> still_missing;
    bool cache_dirty = false;
    for (const auto& key : missing) {
        auto cit = cached_rvas.find(key);
        if (cit != cached_rvas.end()) {
            resolved_ptrs[key] = const_cast<uint8_t*>(module_base + cit->second);
            sources[key] = "pdb_cache";
            char msg[160];
            std::snprintf(msg, sizeof(msg), "Self-heal [cache]: %s -> RVA 0x%llX",
                          key.c_str(), static_cast<unsigned long long>(cit->second));
            logs.emplace_back(msg);
        } else {
            still_missing.push_back(key);
        }
    }

    if (still_missing.empty()) return true;

    // 2) Slow path (once per Icarus build): dynamically load dbghelp.dll and query the shipped PDB.
    HMODULE dbghelp = LoadLibraryW(L"dbghelp.dll");
    if (!dbghelp) {
        logs.emplace_back("Self-heal: dbghelp.dll unavailable; skipping local PDB resolution.");
        return false;
    }

    using FnSymSetOptions = DWORD(WINAPI*)(DWORD);
    using FnSymInitializeW = BOOL(WINAPI*)(HANDLE, PCWSTR, BOOL);
    using FnSymLoadModuleExW = uint64_t(WINAPI*)(HANDLE, HANDLE, PCWSTR, PCWSTR, uint64_t, DWORD, void*, DWORD);
    using FnSymFromName = BOOL(WINAPI*)(HANDLE, PCSTR, void*);
    using FnSymCleanup = BOOL(WINAPI*)(HANDLE);

    auto* fn_set_opts = reinterpret_cast<FnSymSetOptions>(GetProcAddress(dbghelp, "SymSetOptions"));
    auto* fn_init = reinterpret_cast<FnSymInitializeW>(GetProcAddress(dbghelp, "SymInitializeW"));
    auto* fn_load_mod = reinterpret_cast<FnSymLoadModuleExW>(GetProcAddress(dbghelp, "SymLoadModuleExW"));
    auto* fn_from_name = reinterpret_cast<FnSymFromName>(GetProcAddress(dbghelp, "SymFromName"));
    auto* fn_cleanup = reinterpret_cast<FnSymCleanup>(GetProcAddress(dbghelp, "SymCleanup"));

    bool healed_any = false;
    if (fn_set_opts && fn_init && fn_load_mod && fn_from_name && fn_cleanup) {
        constexpr DWORD kSymOptDeferredLoads = 0x00000004;
        constexpr DWORD kSymOptExactSymbols = 0x00000010;
        constexpr DWORD kSymOptUndname = 0x00000002;

        HANDLE proc = GetCurrentProcess();
        fn_set_opts(kSymOptDeferredLoads | kSymOptExactSymbols);
        if (fn_init(proc, exe_dir.c_str(), FALSE)) {
            const uint64_t base_addr = reinterpret_cast<uint64_t>(module_base);
            const uint64_t loaded_mod = fn_load_mod(proc, nullptr, exe_path.c_str(), nullptr,
                                                    base_addr, static_cast<DWORD>(module_size), nullptr, 0);
            if (loaded_mod != 0) {
                logs.emplace_back("Self-heal: loaded local PDB symbols for " + WideToUtf8Simple(exe_path));
                for (const auto& key : still_missing) {
                    auto sit = signatures_.find(key);
                    if (sit == signatures_.end() || sit->second.pdb_symbol.empty()) continue;

                    MinSymbolInfo si{};
                    si.size_of_struct = 88;
                    si.max_name_len = 255;

                    BOOL ok = fn_from_name(proc, sit->second.pdb_symbol.c_str(), &si);
                    if (!ok) {
                        fn_set_opts(kSymOptDeferredLoads | kSymOptExactSymbols | kSymOptUndname);
                        std::memset(&si, 0, sizeof(si));
                        si.size_of_struct = 88;
                        si.max_name_len = 255;
                        ok = fn_from_name(proc, sit->second.pdb_symbol.c_str(), &si);
                        fn_set_opts(kSymOptDeferredLoads | kSymOptExactSymbols);
                    }

                    if (ok && si.address >= base_addr && si.address < base_addr + module_size) {
                        const std::uintptr_t rva = static_cast<std::uintptr_t>(si.address - base_addr);
                        resolved_ptrs[key] = reinterpret_cast<void*>(si.address);
                        sources[key] = "pdb_healed";
                        cached_rvas[key] = rva;
                        cache_dirty = true;
                        healed_any = true;
                        char msg[180];
                        std::snprintf(msg, sizeof(msg), "Self-heal [pdb]: %s -> RVA 0x%llX (%s)",
                                      key.c_str(), static_cast<unsigned long long>(rva), sit->second.pdb_symbol.c_str());
                        logs.emplace_back(msg);
                    } else {
                        logs.emplace_back("Self-heal [pdb]: FAILED to find " + key + " (" + sit->second.pdb_symbol + ")");
                    }
                }
            } else {
                logs.emplace_back("Self-heal: SymLoadModuleExW returned 0 (no matching local PDB?).");
            }
            fn_cleanup(proc);
        } else {
            logs.emplace_back("Self-heal: SymInitializeW failed.");
        }
    } else {
        logs.emplace_back("Self-heal: missing required exports in dbghelp.dll.");
    }
    FreeLibrary(dbghelp);

    if (cache_dirty && !cache_path.empty() && !fingerprint.empty()) {
        std::ostringstream oss;
        oss << "{\n  \"exeFingerprint\": \"" << fingerprint << "\",\n  \"rvas\": {\n";
        bool first = true;
        for (const auto& [k, rva] : cached_rvas) {
            if (!first) oss << ",\n";
            first = false;
            char hex[32];
            std::snprintf(hex, sizeof(hex), "0x%llX", static_cast<unsigned long long>(rva));
            oss << "    \"" << k << "\": \"" << hex << "\"";
        }
        oss << "\n  }\n}\n";
        if (WriteFileAtomic(cache_path, oss.str())) {
            logs.emplace_back("Self-heal: saved RVA cache to signatures.cache.json");
        }
    }
    return healed_any;
}

ResolvedEnginePointers ReflectionManager::ScanMainModule() {
    pointers_ = {};

    HMODULE main_mod = GetModuleHandleW(nullptr);
    if (!main_mod) {
        return pointers_;
    }

    auto* base = reinterpret_cast<const uint8_t*>(main_mod);
    auto* dos = reinterpret_cast<const IMAGE_DOS_HEADER*>(base);
    if (dos->e_magic != IMAGE_DOS_SIGNATURE) {
        return pointers_;
    }
    auto* nt = reinterpret_cast<const IMAGE_NT_HEADERS64*>(base + dos->e_lfanew);
    if (nt->Signature != IMAGE_NT_SIGNATURE) {
        return pointers_;
    }

    pointers_.module_base = reinterpret_cast<std::uintptr_t>(base);
    pointers_.module_size = nt->OptionalHeader.SizeOfImage;

    // Restrict scan to the first executable section (.text) when present for speed and accuracy.
    const uint8_t* scan_base = base;
    std::size_t scan_size = pointers_.module_size;
    auto* sec = IMAGE_FIRST_SECTION(nt);
    for (WORD i = 0; i < nt->FileHeader.NumberOfSections; ++i) {
        if (std::strncmp(reinterpret_cast<const char*>(sec[i].Name), ".text", 5) == 0) {
            scan_base = base + sec[i].VirtualAddress;
            scan_size = sec[i].Misc.VirtualSize;
            break;
        }
    }

    auto apply_pattern = [&](const std::string& pattern, int32_t rip_off, int32_t insn_len) -> void* {
        const std::uintptr_t hit = ScanPattern(scan_base, scan_size, pattern);
        if (hit == 0) return nullptr;
        // Reject ambiguous multi-hit patterns so fallback patterns or local PDB self-healing take over safely.
        const std::size_t hit_off = hit - reinterpret_cast<std::uintptr_t>(scan_base);
        if (hit_off + 1 < scan_size &&
            ScanPattern(scan_base + hit_off + 1, scan_size - (hit_off + 1), pattern) != 0) {
            return nullptr;
        }
        std::uintptr_t target = hit;
        if (insn_len > 0 && rip_off >= 0) {
            if (hit_off + static_cast<std::size_t>(rip_off) + sizeof(int32_t) > scan_size) return nullptr;
            const int32_t rel = *reinterpret_cast<const int32_t*>(hit + rip_off);
            target = static_cast<std::uintptr_t>(
                static_cast<intptr_t>(hit) + static_cast<intptr_t>(insn_len) + static_cast<intptr_t>(rel));
        }
        if (target < pointers_.module_base || target >= pointers_.module_base + pointers_.module_size) {
            return nullptr;
        }
        return reinterpret_cast<void*>(target);
    };

    std::map<std::string, void*> resolved;
    static const char* kKeys[] = {"GUObjectArray", "GNames", "ProcessEvent", "UWorldTick", "GLogGet", "GLogSerialize"};
    for (const char* key : kKeys) {
        resolved[key] = nullptr;
        pointers_.resolution_source[key] = "missing";
        auto it = signatures_.find(key);
        if (it == signatures_.end() || it->second.status == "pending_phase0") continue;

        if (!it->second.pattern.empty()) {
            if (void* ptr = apply_pattern(it->second.pattern, it->second.rip_relative_offset, it->second.instruction_length)) {
                resolved[key] = ptr;
                pointers_.resolution_source[key] = "aob";
                continue;
            }
        }
        for (const auto& fb : it->second.fallback_patterns) {
            if (void* ptr = apply_pattern(fb.pattern, fb.rip_relative_offset, fb.instruction_length)) {
                resolved[key] = ptr;
                pointers_.resolution_source[key] = "aob_fallback";
                break;
            }
        }
    }

    // Layer 1 self-healing: if ANY signature missed (e.g. weekly patch changed AOB bytes),
    // recover it automatically from signatures.cache.json or local PDB via dynamic dbghelp.dll.
    const std::wstring cache_path = signatures_dir_.empty()
                                        ? std::wstring{}
                                        : (signatures_dir_ + L"\\signatures.cache.json");
    ResolveMissingFromLocalPdb(cache_path, base, pointers_.module_size,
                               resolved, pointers_.resolution_source, pointers_.self_heal_logs);

    pointers_.uobject_array = reinterpret_cast<ue4::FUObjectArray*>(resolved["GUObjectArray"]);
    pointers_.gnames = reinterpret_cast<ue4::FNamePool*>(resolved["GNames"]);
    pointers_.process_event = resolved["ProcessEvent"];
    pointers_.uworld_tick = resolved["UWorldTick"];
    pointers_.glog_get = resolved["GLogGet"];
    pointers_.glog_serialize = resolved["GLogSerialize"];
    return pointers_;
}

std::string ReflectionManager::GetNameString(ue4::FName name) const {
    if (!pointers_.gnames) return {};

    const uint32_t idx = static_cast<uint32_t>(name.comparison_index);
    const uint32_t block = idx >> 16;
    const uint32_t offset = idx & 0xFFFF;
    if (block >= ue4::kNamePoolMaxBlocks || block > pointers_.gnames->current_block) {
        return {};
    }

    const uint8_t* block_ptr = pointers_.gnames->blocks[block];
    if (!block_ptr) return {};

    // UE 4.27 FNameEntry stride is 2 bytes; header uint16: bit0 = bIsWide, bits 6..15 = len.
    const uint8_t* entry = block_ptr + static_cast<std::size_t>(offset) * 2;
    uint16_t header = 0;
    std::memcpy(&header, entry, sizeof(header));

    const bool is_wide = (header & 1) != 0;
    const uint16_t len = header >> 6;
    if (len == 0 || len >= 1024) {
        return {};
    }

    std::string out;
    if (!is_wide) {
        out.assign(reinterpret_cast<const char*>(entry + 2), len);
    } else {
        const auto* wptr = reinterpret_cast<const wchar_t*>(entry + 2);
        const int utf8_len = WideCharToMultiByte(CP_UTF8, 0, wptr, len, nullptr, 0, nullptr, nullptr);
        if (utf8_len > 0) {
            out.resize(static_cast<std::size_t>(utf8_len));
            WideCharToMultiByte(CP_UTF8, 0, wptr, len, out.data(), utf8_len, nullptr, nullptr);
        }
    }

    if (name.number > 0) {
        out += '_';
        out += std::to_string(name.number - 1);
    }
    return out;
}

std::string ReflectionManager::GetObjectName(const ue4::UObjectBase* obj) const {
    if (!obj) return {};
    return GetNameString(obj->name_private);
}

std::string ReflectionManager::GetObjectClassName(const ue4::UObjectBase* obj) const {
    if (!obj || !obj->class_private) return {};
    return GetNameString(obj->class_private->name_private);
}

std::string ReflectionManager::GetObjectFullName(const ue4::UObjectBase* obj) const {
    if (!obj) return {};
    std::string name = GetObjectName(obj);
    if (name.empty()) return {};

    for (const ue4::UObjectBase* outer = obj->outer_private; outer != nullptr; outer = outer->outer_private) {
        const std::string outer_name = GetObjectName(outer);
        if (outer_name.empty()) break;
        name = outer_name + "." + name;
    }

    const std::string cls = GetObjectClassName(obj);
    return cls.empty() ? name : (cls + " " + name);
}

bool ReflectionManager::IsA(const ue4::UObjectBase* obj, const std::string& class_name) const {
    if (!obj || !obj->class_private || class_name.empty()) return false;
    for (const ue4::UStruct* s = obj->class_private; s != nullptr; s = s->super_struct) {
        if (GetNameString(s->name_private) == class_name) {
            return true;
        }
    }
    return false;
}

bool ReflectionManager::IsA(const ue4::UObjectBase* obj, const ue4::UClass* target_class) const {
    if (!obj || !obj->class_private || !target_class) return false;
    if (obj->class_private == target_class) return true;
    for (const ue4::UStruct* s = obj->class_private->super_struct; s != nullptr; s = s->super_struct) {
        if (s == target_class) {
            return true;
        }
    }
    return false;
}

bool ReflectionManager::IsLiveObjectFlags(const ue4::UObjectBase* obj) {
    return obj && (obj->object_flags & (ue4::kRfClassDefaultObject | ue4::kRfArchetypeObject)) == 0;
}

int32_t ReflectionManager::GetObjectCount() const {
    if (!pointers_.uobject_array) return 0;
    const int32_t count = pointers_.uobject_array->obj_objects.num_elements;
    return (count > 0) ? count : 0;
}

void ReflectionManager::ForEachObject(const std::function<bool(ue4::UObjectBase*)>& visitor) const {
    if (!pointers_.uobject_array || !visitor) return;
    const auto& arr = pointers_.uobject_array->obj_objects;
    if (!arr.objects || arr.num_elements <= 0 || arr.num_chunks <= 0) return;

    const int32_t total = arr.num_elements;
    const int32_t max_chunks = arr.max_chunks;
    for (int32_t i = 0; i < total; ++i) {
        const int32_t chunk_idx = i / ue4::kObjectsPerChunk;
        const int32_t item_idx = i % ue4::kObjectsPerChunk;
        if (chunk_idx >= max_chunks || chunk_idx >= arr.num_chunks) break;

        ue4::FUObjectItem* chunk = arr.objects[chunk_idx];
        if (!chunk) continue;

        ue4::FUObjectItem& item = chunk[item_idx];
        if (!item.object) continue;
        if ((item.flags & ue4::kObjItemFlagPendingKill) != 0) continue;

        if (!visitor(item.object)) {
            return;
        }
    }
}

void ReflectionManager::ForEachGcObject(const std::function<bool(ue4::UObjectBase*)>& visitor) const {
    if (!pointers_.uobject_array || !visitor) return;
    const auto& arr = pointers_.uobject_array->obj_objects;
    if (!arr.objects || arr.num_elements <= 0 || arr.num_chunks <= 0) return;

    const int32_t total = arr.num_elements;
    const int32_t max_chunks = arr.max_chunks;
    const int32_t last_non_gc = pointers_.uobject_array->obj_last_non_gc_index;
    const int32_t start = (last_non_gc >= 0 && last_non_gc + 1 < total) ? (last_non_gc + 1) : 0;

    for (int32_t i = start; i < total; ++i) {
        const int32_t chunk_idx = i / ue4::kObjectsPerChunk;
        const int32_t item_idx = i % ue4::kObjectsPerChunk;
        if (chunk_idx >= max_chunks || chunk_idx >= arr.num_chunks) break;

        ue4::FUObjectItem* chunk = arr.objects[chunk_idx];
        if (!chunk) continue;

        ue4::FUObjectItem& item = chunk[item_idx];
        if (!item.object) continue;
        if ((item.flags & ue4::kObjItemFlagPendingKill) != 0) continue;

        if (!visitor(item.object)) {
            return;
        }
    }
}

void ReflectionManager::BatchResolveObjects(const std::vector<std::string>& class_names,
                                            const std::vector<std::string>& struct_names,
                                            const std::vector<std::string>& cdo_class_names,
                                            std::map<std::string, ue4::UClass*>& out_classes,
                                            std::map<std::string, ue4::UStruct*>& out_structs,
                                            std::map<std::string, ue4::UObjectBase*>& out_cdos) const {
    out_classes.clear();
    out_structs.clear();
    out_cdos.clear();

    std::unordered_set<std::string> wanted_classes(class_names.begin(), class_names.end());
    std::unordered_set<std::string> wanted_structs(struct_names.begin(), struct_names.end());
    std::map<std::string, std::string> wanted_cdos;  // "Default__X" -> "X"
    for (const auto& cls_name : cdo_class_names) {
        if (!cls_name.empty()) {
            wanted_cdos["Default__" + cls_name] = cls_name;
        }
    }

    if (wanted_classes.empty() && wanted_structs.empty() && wanted_cdos.empty()) {
        return;
    }

    bool any_full_class_name = false;
    for (const auto& c : wanted_classes) {
        if (c.find('/') != std::string::npos) {
            any_full_class_name = true;
            break;
        }
    }

    const ue4::UClass* cls_class = nullptr;
    const ue4::UClass* cls_script_struct = nullptr;

    ForEachObject([&](ue4::UObjectBase* obj) {
        const ue4::UClass* obj_cls = obj->class_private;
        if (!obj_cls) return true;

        // Check CDOs first when flagged.
        if (!wanted_cdos.empty() && (obj->object_flags & ue4::kRfClassDefaultObject) != 0) {
            const std::string name = GetObjectName(obj);
            auto it = wanted_cdos.find(name);
            if (it != wanted_cdos.end()) {
                out_cdos[it->second] = obj;
                wanted_cdos.erase(it);
                if (wanted_classes.empty() && wanted_structs.empty() && wanted_cdos.empty()) {
                    return false;
                }
            }
            return true;
        }

        if (wanted_classes.empty() && wanted_structs.empty()) {
            return true;
        }

        bool is_class = false;
        bool is_struct = false;
        if (obj_cls == cls_class) {
            is_class = true;
        } else if (obj_cls == cls_script_struct) {
            is_struct = true;
        } else if (!cls_class || !cls_script_struct) {
            const std::string cls_name = GetNameString(obj_cls->name_private);
            if (!cls_class && cls_name == "Class") {
                cls_class = obj_cls;
                is_class = true;
            } else if (!cls_script_struct && cls_name == "ScriptStruct") {
                cls_script_struct = obj_cls;
                is_struct = true;
            }
        }

        if (is_class && !wanted_classes.empty()) {
            const std::string short_name = GetObjectName(obj);
            auto it = wanted_classes.find(short_name);
            if (it != wanted_classes.end()) {
                out_classes[*it] = reinterpret_cast<ue4::UClass*>(obj);
                wanted_classes.erase(it);
            } else if (any_full_class_name) {
                const std::string full = GetObjectFullName(obj);
                auto fit = wanted_classes.find(full);
                if (fit != wanted_classes.end()) {
                    out_classes[*fit] = reinterpret_cast<ue4::UClass*>(obj);
                    wanted_classes.erase(fit);
                }
            }
        } else if (is_struct && !wanted_structs.empty()) {
            const std::string short_name = GetObjectName(obj);
            auto it = wanted_structs.find(short_name);
            if (it != wanted_structs.end()) {
                out_structs[*it] = reinterpret_cast<ue4::UStruct*>(obj);
                wanted_structs.erase(it);
            }
        }

        return !(wanted_classes.empty() && wanted_structs.empty() && wanted_cdos.empty());
    });
}

ue4::UClass* ReflectionManager::FindClass(const std::string& class_name) const {
    if (class_name.empty()) return nullptr;
    ue4::UClass* found = nullptr;

    ForEachObject([&](ue4::UObjectBase* obj) {
        if (!obj->class_private) return true;
        if (GetNameString(obj->class_private->name_private) != "Class") {
            return true;
        }
        const std::string short_name = GetObjectName(obj);
        if (short_name == class_name) {
            found = reinterpret_cast<ue4::UClass*>(obj);
            return false;
        }
        if (class_name.find('/') != std::string::npos && GetObjectFullName(obj) == class_name) {
            found = reinterpret_cast<ue4::UClass*>(obj);
            return false;
        }
        return true;
    });

    return found;
}

ue4::UStruct* ReflectionManager::FindScriptStruct(const std::string& struct_name) const {
    if (struct_name.empty()) return nullptr;
    ue4::UStruct* found = nullptr;

    ForEachObject([&](ue4::UObjectBase* obj) {
        if (!obj->class_private) return true;
        if (GetNameString(obj->class_private->name_private) != "ScriptStruct") {
            return true;
        }
        if (GetObjectName(obj) == struct_name) {
            found = reinterpret_cast<ue4::UStruct*>(obj);
            return false;
        }
        return true;
    });

    return found;
}

ue4::UObjectBase* ReflectionManager::FindClassDefaultObject(const std::string& class_name) const {
    if (class_name.empty()) return nullptr;
    const std::string cdo_name = "Default__" + class_name;
    ue4::UObjectBase* found = nullptr;

    ForEachObject([&](ue4::UObjectBase* obj) {
        if ((obj->object_flags & ue4::kRfClassDefaultObject) == 0) {
            return true;
        }
        if (GetObjectName(obj) == cdo_name) {
            found = obj;
            return false;
        }
        return true;
    });

    return found;
}

ue4::UFunction* ReflectionManager::FindFunction(const std::string& class_name, const std::string& function_name) const {
    return FindFunctionInClass(FindClass(class_name), function_name);
}

ue4::UFunction* ReflectionManager::FindFunctionInClass(ue4::UClass* cls, const std::string& function_name) const {
    if (!cls || function_name.empty()) return nullptr;

    const ue4::UClass* cls_function = nullptr;
    for (ue4::UStruct* s = cls; s != nullptr; s = s->super_struct) {
        for (ue4::UField* field = s->children; field != nullptr; field = field->next) {
            if (GetNameString(field->name_private) == function_name) {
                const ue4::UClass* field_cls = field->class_private;
                if (!field_cls) continue;
                if (field_cls == cls_function) {
                    return reinterpret_cast<ue4::UFunction*>(field);
                }
                if (GetNameString(field_cls->name_private) == "Function") {
                    cls_function = field_cls;
                    return reinterpret_cast<ue4::UFunction*>(field);
                }
            }
        }
    }
    return nullptr;
}

ue4::FProperty* ReflectionManager::FindProperty(ue4::UStruct* owner, const std::string& property_name) const {
    if (!owner || property_name.empty()) return nullptr;

    for (ue4::UStruct* s = owner; s != nullptr; s = s->super_struct) {
        for (ue4::FField* f = s->child_properties; f != nullptr; f = f->next) {
            if (GetNameString(f->name_private) == property_name) {
                return static_cast<ue4::FProperty*>(f);
            }
        }
    }
    return nullptr;
}

int32_t ReflectionManager::FindPropertyOffset(ue4::UStruct* owner, const std::string& property_name) const {
    if (ue4::FProperty* prop = FindProperty(owner, property_name)) {
        return prop->offset_internal;
    }
    return -1;
}

bool ReflectionManager::FindEnumValue(const std::string& enum_name, const std::string& entry_suffix, int64_t* out_value) const {
    if (enum_name.empty() || entry_suffix.empty() || !out_value) return false;

    auto to_lower = [](std::string s) {
        for (char& c : s) c = static_cast<char>(std::tolower(static_cast<unsigned char>(c)));
        return s;
    };
    const std::string target_low = to_lower(entry_suffix);
    const std::string suffix_low = "::" + target_low;

    bool found = false;
    const ue4::UClass* cls_enum = nullptr;
    ForEachObject([&](ue4::UObjectBase* obj) {
        const ue4::UClass* obj_cls = obj->class_private;
        if (!obj_cls) return true;
        if (obj_cls != cls_enum) {
            if (cls_enum != nullptr) return true;
            if (GetNameString(obj_cls->name_private) != "Enum") return true;
            cls_enum = obj_cls;
        }
        if (GetObjectName(obj) != enum_name) return true;

        const auto* uenum = reinterpret_cast<const ue4::UEnum*>(obj);
        if (!uenum->names.data || uenum->names.count <= 0 || uenum->names.count > 4096) {
            return false;
        }
        for (int32_t i = 0; i < uenum->names.count; ++i) {
            const std::string nm_low = to_lower(GetNameString(uenum->names.data[i].name));
            if (nm_low == target_low ||
                (nm_low.size() > suffix_low.size() &&
                 nm_low.compare(nm_low.size() - suffix_low.size(), suffix_low.size(), suffix_low) == 0)) {
                *out_value = uenum->names.data[i].value;
                found = true;
                return false;
            }
        }
        return false;
    });
    return found;
}

std::vector<PropertyDescriptor> ReflectionManager::DescribeProperties(ue4::UStruct* owner, bool include_super) const {
    std::vector<PropertyDescriptor> out;
    if (!owner) return out;

    for (ue4::UStruct* s = owner; s != nullptr; s = include_super ? s->super_struct : nullptr) {
        for (ue4::FField* f = s->child_properties; f != nullptr; f = f->next) {
            auto* prop = static_cast<ue4::FProperty*>(f);
            PropertyDescriptor desc;
            desc.name = GetNameString(f->name_private);
            desc.type_name = f->class_private ? GetNameString(f->class_private->name) : "Unknown";
            desc.offset = prop->offset_internal;
            desc.element_size = prop->element_size;
            out.push_back(std::move(desc));
        }
    }
    return out;
}

std::string ReflectionManager::FormatPropertyList(const std::vector<PropertyDescriptor>& props) const {
    if (props.empty()) return "(none)";
    std::ostringstream oss;
    for (std::size_t i = 0; i < props.size(); ++i) {
        if (i > 0) oss << ", ";
        oss << props[i].name << ":" << props[i].type_name
            << "@0x" << std::hex << props[i].offset
            << "(" << std::dec << props[i].element_size << "B)";
    }
    return oss.str();
}

ue4::UObjectBase* ReflectionManager::FindFirstLiveInstance(const std::string& class_name) const {
    if (class_name.empty()) return nullptr;
    ue4::UObjectBase* found = nullptr;

    ForEachGcObject([&](ue4::UObjectBase* obj) {
        if (!IsA(obj, class_name)) return true;
        const std::string name = GetObjectName(obj);
        if (!IsLiveInstance(obj, name)) return true;
        found = obj;
        return false;
    });

    return found;
}

ue4::UObjectBase* ReflectionManager::FindFirstLiveInstance(const ue4::UClass* target_class) const {
    if (!target_class) return nullptr;
    ue4::UObjectBase* found = nullptr;

    ForEachGcObject([&](ue4::UObjectBase* obj) {
        if (!IsLiveObjectFlags(obj) || !IsA(obj, target_class)) return true;
        found = obj;
        return false;
    });

    return found;
}

std::vector<ue4::UObjectBase*> ReflectionManager::FindLiveInstances(const std::string& class_name) const {
    std::vector<ue4::UObjectBase*> results;
    if (class_name.empty()) return results;

    ForEachGcObject([&](ue4::UObjectBase* obj) {
        if (!IsA(obj, class_name)) return true;
        const std::string name = GetObjectName(obj);
        if (IsLiveInstance(obj, name)) {
            results.push_back(obj);
        }
        return true;
    });

    return results;
}

std::vector<ue4::UObjectBase*> ReflectionManager::FindLiveInstances(const ue4::UClass* target_class) const {
    std::vector<ue4::UObjectBase*> results;
    if (!target_class) return results;

    ForEachGcObject([&](ue4::UObjectBase* obj) {
        if (IsLiveObjectFlags(obj) && IsA(obj, target_class)) {
            results.push_back(obj);
        }
        return true;
    });

    return results;
}

}  // namespace helios
