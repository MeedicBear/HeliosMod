#pragma once

#include <cstdint>
#include <cstring>
#include <string>
#include <vector>

#include "hooks.hpp"
#include "ue4_types.hpp"

namespace helios {

std::wstring GetModuleDir(void* module_handle);
std::string ReadFileUtf8(const std::wstring& path);
std::string WideToUtf8(const wchar_t* wstr, int count = -1);
std::wstring Utf8ToWide(const std::string& s);
std::string ToLowerAscii(std::string s);
int HexDigit(char c);
void AppendUtf8CodePoint(std::string& out, uint32_t cp);
std::string CurrentUtcIso8601();
std::size_t FindJsonStringEnd(const std::string& json, std::size_t open_quote);
std::string UnescapeJsonString(const std::string& raw);
std::string ExtractString(const std::string& json, const std::string& key, std::size_t from = 0);
std::string ExtractRawValue(const std::string& json, const std::string& key, std::size_t from = 0);
std::string StripSurroundingQuotes(const std::string& s);
int32_t ExtractInt(const std::string& json, const std::string& key, int32_t fallback);
bool ExtractBool(const std::string& json, const std::string& key, bool fallback);
bool FileExistsW(const std::wstring& path);
std::string GenerateRandomHexToken(std::size_t num_bytes);
std::wstring NormalizeRelativePath(const std::wstring& base_dir, const std::string& rel_utf8);
float ExtractFloat(const std::string& json, const std::string& key, std::size_t from = 0, float fallback = 0.0f);
std::string JsonEscape(const std::string& s);
std::string HexPtr(const void* p);
std::string HexOffset(int32_t off);
std::vector<InterceptRule> ParseInterceptRules(const std::string& json);
void WriteBoolProperty(void* base, const ue4::FBoolProperty* prop, bool value);
bool WriteValueAtOffsetChecked(std::vector<uint8_t>& buf, int32_t offset, const void* src, std::size_t size);

template <typename T>
T ReadValueAtOffset(const void* base, int32_t offset, T fallback = T{}) {
    if (!base || offset < 0) return fallback;
    T value{};
    std::memcpy(&value, static_cast<const uint8_t*>(base) + offset, sizeof(T));
    return value;
}

std::string ReadFStringAtOffset(const void* base, int32_t offset);
void WriteFStringIntoBuffer(std::vector<uint8_t>& buf, int32_t offset, const std::wstring& value);
bool IsVanillaIcarusCommand(const std::string& cmd_lower);
void SplitCommandParts(const std::string& raw,
                       const std::string& matched_prefix,
                       std::string& out_cmd,
                       std::vector<std::string>& out_args);
int32_t ReadNumParamAsInt(const void* buf, int32_t offset, bool is_float, int32_t fallback = 0);
void WriteNumParam(std::vector<uint8_t>& buf, int32_t offset, bool is_float, int32_t value);

// Zero-initialized inline buffer to avoid heap allocations for small UE4 ProcessEvent parameter blocks.
class SmallParamBuf {
public:
    explicit SmallParamBuf(std::size_t size) : size_(size) {
        if (size_ > sizeof(stack_)) {
            heap_.assign(size_, 0);
        } else if (size_ > 0) {
            std::memset(stack_, 0, size_);
        }
    }
    uint8_t* data() { return heap_.empty() ? stack_ : heap_.data(); }
    const uint8_t* data() const { return heap_.empty() ? stack_ : heap_.data(); }
    std::size_t size() const { return size_; }

private:
    alignas(16) uint8_t stack_[64]{};
    std::vector<uint8_t> heap_;
    std::size_t size_{0};
};

}  // namespace helios
