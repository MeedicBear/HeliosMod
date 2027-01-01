#include "bridge_internal.hpp"

#include <windows.h>
#include <bcrypt.h>

#include <algorithm>
#include <cctype>
#include <cmath>
#include <cstdio>
#include <cstdlib>
#include <cstring>
#include <sstream>
#include <vector>

namespace helios {


std::wstring GetModuleDir(void* module_handle) {
    wchar_t path[MAX_PATH]{};
    const DWORD len = GetModuleFileNameW(static_cast<HMODULE>(module_handle), path, MAX_PATH);
    if (len == 0 || len >= MAX_PATH) return {};
    std::wstring full(path, len);
    const auto slash = full.find_last_of(L"\\/");
    return (slash == std::wstring::npos) ? std::wstring{} : full.substr(0, slash);
}

std::string ReadFileUtf8(const std::wstring& path) {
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

std::string WideToUtf8(const wchar_t* wstr, int count) {
    if (!wstr) return {};
    const int len = WideCharToMultiByte(CP_UTF8, 0, wstr, count, nullptr, 0, nullptr, nullptr);
    if (len <= 0) return {};
    std::string out(static_cast<std::size_t>(len), '\0');
    WideCharToMultiByte(CP_UTF8, 0, wstr, count, out.data(), len, nullptr, nullptr);
    if (count == -1 && !out.empty() && out.back() == '\0') {
        out.pop_back();
    }
    return out;
}

std::wstring Utf8ToWide(const std::string& s) {
    if (s.empty()) return {};
    const int wlen = MultiByteToWideChar(CP_UTF8, 0, s.c_str(), static_cast<int>(s.size()), nullptr, 0);
    if (wlen <= 0) return {};
    std::wstring out(static_cast<std::size_t>(wlen), L'\0');
    MultiByteToWideChar(CP_UTF8, 0, s.c_str(), static_cast<int>(s.size()), out.data(), wlen);
    return out;
}

std::string ToLowerAscii(std::string s) {
    std::transform(s.begin(), s.end(), s.begin(), [](unsigned char c) {
        return static_cast<char>(std::tolower(c));
    });
    return s;
}

int HexDigit(char c) {
    if (c >= '0' && c <= '9') return c - '0';
    if (c >= 'a' && c <= 'f') return 10 + (c - 'a');
    if (c >= 'A' && c <= 'F') return 10 + (c - 'A');
    return -1;
}

void AppendUtf8CodePoint(std::string& out, uint32_t cp) {
    if (cp <= 0x7F) {
        out.push_back(static_cast<char>(cp));
    } else if (cp <= 0x7FF) {
        out.push_back(static_cast<char>(0xC0 | (cp >> 6)));
        out.push_back(static_cast<char>(0x80 | (cp & 0x3F)));
    } else if (cp <= 0xFFFF) {
        out.push_back(static_cast<char>(0xE0 | (cp >> 12)));
        out.push_back(static_cast<char>(0x80 | ((cp >> 6) & 0x3F)));
        out.push_back(static_cast<char>(0x80 | (cp & 0x3F)));
    }
}

std::string CurrentUtcIso8601() {
    SYSTEMTIME st{};
    GetSystemTime(&st);
    char buf[32];
    std::snprintf(buf, sizeof(buf), "%04u-%02u-%02uT%02u:%02u:%02uZ",
                  st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond);
    return buf;
}

std::size_t FindJsonStringEnd(const std::string& json, std::size_t open_quote) {
    std::size_t p = open_quote + 1;
    while (p < json.size()) {
        const char c = json[p];
        if (c == '\\') {
            p += 2;
            continue;
        }
        if (c == '"') {
            return p;
        }
        ++p;
    }
    return std::string::npos;
}

std::string UnescapeJsonString(const std::string& raw) {
    std::string out;
    out.reserve(raw.size());
    for (std::size_t i = 0; i < raw.size(); ++i) {
        if (raw[i] != '\\' || i + 1 >= raw.size()) {
            out.push_back(raw[i]);
            continue;
        }
        const char esc = raw[++i];
        switch (esc) {
            case '"': out.push_back('"'); break;
            case '\\': out.push_back('\\'); break;
            case '/': out.push_back('/'); break;
            case 'b': out.push_back('\b'); break;
            case 'f': out.push_back('\f'); break;
            case 'n': out.push_back('\n'); break;
            case 'r': out.push_back('\r'); break;
            case 't': out.push_back('\t'); break;
            case 'u':
                if (i + 4 < raw.size()) {
                    const int d0 = HexDigit(raw[i + 1]);
                    const int d1 = HexDigit(raw[i + 2]);
                    const int d2 = HexDigit(raw[i + 3]);
                    const int d3 = HexDigit(raw[i + 4]);
                    if (d0 >= 0 && d1 >= 0 && d2 >= 0 && d3 >= 0) {
                        const uint32_t cp = static_cast<uint32_t>((d0 << 12) | (d1 << 8) | (d2 << 4) | d3);
                        AppendUtf8CodePoint(out, cp);
                        i += 4;
                    }
                }
                break;
            default:
                out.push_back(esc);
                break;
        }
    }
    return out;
}

std::string ExtractString(const std::string& json, const std::string& key, std::size_t from) {
    const std::string needle = "\"" + key + "\"";
    const auto kp = json.find(needle, from);
    if (kp == std::string::npos) return {};
    const auto colon = json.find(':', kp + needle.size());
    if (colon == std::string::npos) return {};
    std::size_t p = colon + 1;
    while (p < json.size() && std::isspace(static_cast<unsigned char>(json[p]))) ++p;
    if (p >= json.size() || json[p] != '"') return {};
    const auto end = FindJsonStringEnd(json, p);
    if (end == std::string::npos) return {};
    return UnescapeJsonString(json.substr(p + 1, end - p - 1));
}

std::string ExtractRawValue(const std::string& json, const std::string& key, std::size_t from) {
    const std::string needle = "\"" + key + "\"";
    const auto kp = json.find(needle, from);
    if (kp == std::string::npos) return {};
    const auto colon = json.find(':', kp + needle.size());
    if (colon == std::string::npos) return {};
    std::size_t p = colon + 1;
    while (p < json.size() && std::isspace(static_cast<unsigned char>(json[p]))) ++p;
    if (p >= json.size()) return {};
    if (json[p] == '"') {
        const auto end = FindJsonStringEnd(json, p);
        if (end == std::string::npos) return {};
        return json.substr(p, end - p + 1);
    }
    std::size_t end = p;
    while (end < json.size() && json[end] != ',' && json[end] != '}' && !std::isspace(static_cast<unsigned char>(json[end]))) {
        ++end;
    }
    return json.substr(p, end - p);
}

std::string StripSurroundingQuotes(const std::string& s) {
    if (s.size() >= 2 && s.front() == '"' && s.back() == '"') {
        return s.substr(1, s.size() - 2);
    }
    return s;
}

int32_t ExtractInt(const std::string& json, const std::string& key, int32_t fallback) {
    const std::string raw = StripSurroundingQuotes(ExtractRawValue(json, key));
    if (raw.empty()) return fallback;
    char* end = nullptr;
    const long v = std::strtol(raw.c_str(), &end, 10);
    return (end != raw.c_str()) ? static_cast<int32_t>(v) : fallback;
}

bool ExtractBool(const std::string& json, const std::string& key, bool fallback) {
    const std::string raw = ToLowerAscii(StripSurroundingQuotes(ExtractRawValue(json, key)));
    if (raw == "true") return true;
    if (raw == "false") return false;
    return fallback;
}

bool FileExistsW(const std::wstring& path) {
    const DWORD attrs = GetFileAttributesW(path.c_str());
    return attrs != INVALID_FILE_ATTRIBUTES && (attrs & FILE_ATTRIBUTE_DIRECTORY) == 0;
}

std::string GenerateRandomHexToken(std::size_t num_bytes) {
    std::vector<uint8_t> bytes(num_bytes, 0);
    if (BCryptGenRandom(nullptr, bytes.data(), static_cast<ULONG>(bytes.size()), BCRYPT_USE_SYSTEM_PREFERRED_RNG) != 0) {
        return {};
    }
    static constexpr char kHex[] = "0123456789abcdef";
    std::string out;
    out.reserve(num_bytes * 2);
    for (uint8_t b : bytes) {
        out.push_back(kHex[(b >> 4) & 0xF]);
        out.push_back(kHex[b & 0xF]);
    }
    return out;
}

std::wstring NormalizeRelativePath(const std::wstring& base_dir, const std::string& rel_utf8) {
    std::wstring rel = Utf8ToWide(rel_utf8);
    std::replace(rel.begin(), rel.end(), L'/', L'\\');
    if (rel.size() >= 2 && rel[1] == L':') {
        return rel;
    }
    if (!rel.empty() && rel[0] == L'\\') {
        return rel;
    }
    return base_dir + L"\\" + rel;
}

float ExtractFloat(const std::string& json, const std::string& key, std::size_t from, float fallback) {
    const std::string raw = StripSurroundingQuotes(ExtractRawValue(json, key, from));
    if (raw.empty()) return fallback;
    char* end = nullptr;
    const float v = std::strtof(raw.c_str(), &end);
    return (end != raw.c_str()) ? v : fallback;
}

std::string JsonEscape(const std::string& s) {
    static constexpr char kHex[] = "0123456789abcdef";
    std::string out;
    out.reserve(s.size() + 4);
    for (unsigned char uc : s) {
        const char c = static_cast<char>(uc);
        switch (c) {
            case '"': out += "\\\""; break;
            case '\\': out += "\\\\"; break;
            case '\b': out += "\\b"; break;
            case '\f': out += "\\f"; break;
            case '\n': out += "\\n"; break;
            case '\r': out += "\\r"; break;
            case '\t': out += "\\t"; break;
            default:
                if (uc < 0x20) {
                    out += "\\u00";
                    out.push_back(kHex[(uc >> 4) & 0xF]);
                    out.push_back(kHex[uc & 0xF]);
                } else {
                    out.push_back(c);
                }
                break;
        }
    }
    return out;
}

std::string HexPtr(const void* p) {
    std::ostringstream oss;
    oss << "0x" << std::hex << std::uppercase << reinterpret_cast<std::uintptr_t>(p);
    return oss.str();
}

std::string HexOffset(int32_t off) {
    if (off < 0) return "-1";
    std::ostringstream oss;
    oss << "0x" << std::hex << off;
    return oss.str();
}

std::vector<InterceptRule> ParseInterceptRules(const std::string& json) {
    std::vector<InterceptRule> rules;
    const auto arr_key = json.find("\"rules\"");
    if (arr_key == std::string::npos) return rules;
    const auto arr_start = json.find('[', arr_key);
    if (arr_start == std::string::npos) return rules;

    // Locate matching ']' while skipping quoted strings.
    std::size_t arr_end = std::string::npos;
    int bracket_depth = 0;
    for (std::size_t i = arr_start; i < json.size(); ++i) {
        if (json[i] == '"') {
            const auto str_end = FindJsonStringEnd(json, i);
            if (str_end == std::string::npos) return rules;
            i = str_end;
            continue;
        }
        if (json[i] == '[') ++bracket_depth;
        else if (json[i] == ']') {
            if (--bracket_depth == 0) {
                arr_end = i;
                break;
            }
        }
    }
    if (arr_end == std::string::npos) return rules;

    std::size_t cursor = arr_start + 1;
    while (cursor < arr_end) {
        const auto obj_start = json.find('{', cursor);
        if (obj_start == std::string::npos || obj_start >= arr_end) break;

        std::size_t obj_end = std::string::npos;
        int brace_depth = 0;
        for (std::size_t i = obj_start; i < arr_end; ++i) {
            if (json[i] == '"') {
                const auto str_end = FindJsonStringEnd(json, i);
                if (str_end == std::string::npos || str_end >= arr_end) break;
                i = str_end;
                continue;
            }
            if (json[i] == '{') ++brace_depth;
            else if (json[i] == '}') {
                if (--brace_depth == 0) {
                    obj_end = i;
                    break;
                }
            }
        }
        if (obj_end == std::string::npos) break;

        const std::string obj = json.substr(obj_start, obj_end - obj_start + 1);
        InterceptRule rule;
        rule.id = ExtractString(obj, "id");
        rule.event_type = ExtractString(obj, "eventType");
        rule.match_prefix = ExtractString(obj, "matchPrefix");
        rule.suppress_original = ExtractBool(obj, "suppressOriginal", true);
        if (!rule.id.empty() || !rule.match_prefix.empty()) {
            rules.push_back(std::move(rule));
        }
        cursor = obj_end + 1;
    }
    return rules;
}

void WriteBoolProperty(void* base, const ue4::FBoolProperty* prop, bool value) {
    if (!base || !prop || prop->offset_internal < 0 || prop->field_mask == 0) return;
    auto* byte_ptr = static_cast<uint8_t*>(base) + prop->offset_internal + prop->byte_offset;
    if (prop->field_mask == 0xFF) {
        *byte_ptr = value ? 1 : 0;
    } else if (value) {
        *byte_ptr |= prop->field_mask;
    } else {
        *byte_ptr &= static_cast<uint8_t>(~prop->field_mask);
    }
}

bool WriteValueAtOffsetChecked(std::vector<uint8_t>& buf, int32_t offset, const void* src, std::size_t size) {
    if (offset < 0 || static_cast<std::size_t>(offset) + size > buf.size()) return false;
    std::memcpy(buf.data() + offset, src, size);
    return true;
}


std::string ReadFStringAtOffset(const void* base, int32_t offset) {
    if (!base || offset < 0) return {};
    const auto* fs = reinterpret_cast<const ue4::FString*>(
        static_cast<const uint8_t*>(base) + offset);
    if (!fs->data || fs->count <= 0 || fs->count > 4096) return {};
    return WideToUtf8(fs->data, fs->count - 1);
}

void WriteFStringIntoBuffer(std::vector<uint8_t>& buf, int32_t offset, const std::wstring& value) {
    if (offset < 0 || static_cast<std::size_t>(offset) + sizeof(ue4::FString) > buf.size()) return;
    ue4::FString fs{};
    if (!value.empty()) {
        fs.data = const_cast<wchar_t*>(value.c_str());
        fs.count = static_cast<int32_t>(value.size()) + 1;
        fs.max = fs.count;
    }
    std::memcpy(buf.data() + offset, &fs, sizeof(fs));
}

bool IsVanillaIcarusCommand(const std::string& cmd_lower) {
    return cmd_lower == "adminlogin" ||
           cmd_lower == "adminlogout" ||
           cmd_lower == "adminsay" ||
           cmd_lower == "kickplayer" ||
           cmd_lower == "banplayer" ||
           cmd_lower == "unbanplayer" ||
           cmd_lower == "unstuck";
}

void SplitCommandParts(const std::string& raw,
                       const std::string& matched_prefix,
                       std::string& out_cmd,
                       std::vector<std::string>& out_args) {
    out_cmd.clear();
    out_args.clear();
    std::size_t start = 0;
    while (start < raw.size() && std::isspace(static_cast<unsigned char>(raw[start]))) {
        ++start;
    }
    if (!matched_prefix.empty() && raw.compare(start, matched_prefix.size(), matched_prefix) == 0) {
        start += matched_prefix.size();
    } else if (start < raw.size() && raw[start] == '/') {
        ++start;
    }
    std::istringstream iss(raw.substr(start));
    std::string tok;
    while (iss >> tok) {
        if (out_cmd.empty()) out_cmd = tok;
        else out_args.push_back(std::move(tok));
    }
}

int32_t ReadNumParamAsInt(const void* buf, int32_t offset, bool is_float, int32_t fallback) {
    if (!buf || offset < 0) return fallback;
    if (is_float) {
        return static_cast<int32_t>(std::lround(ReadValueAtOffset<float>(buf, offset, static_cast<float>(fallback))));
    }
    return ReadValueAtOffset<int32_t>(buf, offset, fallback);
}

void WriteNumParam(std::vector<uint8_t>& buf, int32_t offset, bool is_float, int32_t value) {
    if (offset < 0) return;
    if (is_float) {
        const float fval = static_cast<float>(value);
        WriteValueAtOffsetChecked(buf, offset, &fval, sizeof(fval));
    } else {
        WriteValueAtOffsetChecked(buf, offset, &value, sizeof(value));
    }
}


}  // namespace helios