#pragma once

#include <cstdint>
#include <functional>
#include <map>
#include <string>
#include <vector>

#include "ue4_types.hpp"

namespace helios {

struct PatternCandidate {
    std::string pattern;
    int32_t rip_relative_offset{0};
    int32_t instruction_length{0};
};

struct SignatureEntry {
    std::string status{"pending_phase0"};
    std::string pattern;
    int32_t rip_relative_offset{0};
    int32_t instruction_length{0};
    std::string pdb_symbol;
    std::vector<PatternCandidate> fallback_patterns;
};

struct PropertyDescriptor {
    std::string name;
    std::string type_name;
    int32_t offset{0};
    int32_t element_size{0};
};

struct ResolvedEnginePointers {
    std::uintptr_t module_base{0};
    std::size_t module_size{0};
    ue4::FUObjectArray* uobject_array{nullptr};
    ue4::FNamePool* gnames{nullptr};
    void* process_event{nullptr};
    void* uworld_tick{nullptr};
    void* glog_get{nullptr};
    void* glog_serialize{nullptr};
    std::map<std::string, std::string> resolution_source;
    std::vector<std::string> self_heal_logs;

    std::map<std::string, bool> StatusMap() const {
        return {
            {"GUObjectArray", uobject_array != nullptr},
            {"GNames", gnames != nullptr},
            {"ProcessEvent", process_event != nullptr},
            {"UWorldTick", uworld_tick != nullptr},
            {"GLog", glog_get != nullptr && glog_serialize != nullptr},
        };
    }

    bool AllResolved() const {
        return uobject_array != nullptr && gnames != nullptr &&
               process_event != nullptr && uworld_tick != nullptr;
    }
};

class ReflectionManager {
public:
    bool LoadSignaturesFile(const std::wstring& path);
    ResolvedEnginePointers ScanMainModule();

    // Safe UE 4.27 FNamePool & FUObjectArray helpers.
    std::string GetNameString(ue4::FName name) const;
    std::string GetObjectName(const ue4::UObjectBase* obj) const;
    std::string GetObjectClassName(const ue4::UObjectBase* obj) const;
    std::string GetObjectFullName(const ue4::UObjectBase* obj) const;
    bool IsA(const ue4::UObjectBase* obj, const std::string& class_name) const;
    bool IsA(const ue4::UObjectBase* obj, const ue4::UClass* target_class) const;
    static bool IsLiveObjectFlags(const ue4::UObjectBase* obj);
    int32_t GetObjectCount() const;
    void ForEachObject(const std::function<bool(ue4::UObjectBase*)>& visitor) const;
    void ForEachGcObject(const std::function<bool(ue4::UObjectBase*)>& visitor) const;

    // Dynamic UE 4.27 reflection lookups.
    void BatchResolveObjects(const std::vector<std::string>& class_names,
                             const std::vector<std::string>& struct_names,
                             const std::vector<std::string>& cdo_class_names,
                             std::map<std::string, ue4::UClass*>& out_classes,
                             std::map<std::string, ue4::UStruct*>& out_structs,
                             std::map<std::string, ue4::UObjectBase*>& out_cdos) const;
    ue4::UClass* FindClass(const std::string& class_name) const;
    ue4::UStruct* FindScriptStruct(const std::string& struct_name) const;
    ue4::UObjectBase* FindClassDefaultObject(const std::string& class_name) const;
    ue4::UFunction* FindFunction(const std::string& class_name, const std::string& function_name) const;
    ue4::UFunction* FindFunctionInClass(ue4::UClass* cls, const std::string& function_name) const;
    ue4::FProperty* FindProperty(ue4::UStruct* owner, const std::string& property_name) const;
    int32_t FindPropertyOffset(ue4::UStruct* owner, const std::string& property_name) const;
    bool FindEnumValue(const std::string& enum_name, const std::string& entry_suffix, int64_t* out_value) const;
    std::vector<PropertyDescriptor> DescribeProperties(ue4::UStruct* owner, bool include_super = false) const;
    std::string FormatPropertyList(const std::vector<PropertyDescriptor>& props) const;
    ue4::UObjectBase* FindFirstLiveInstance(const std::string& class_name) const;
    ue4::UObjectBase* FindFirstLiveInstance(const ue4::UClass* target_class) const;
    std::vector<ue4::UObjectBase*> FindLiveInstances(const std::string& class_name) const;
    std::vector<ue4::UObjectBase*> FindLiveInstances(const ue4::UClass* target_class) const;

    const std::string& ServerBuild() const { return server_build_; }
    const ResolvedEnginePointers& Pointers() const { return pointers_; }

    static std::uintptr_t ScanPattern(const std::uint8_t* base, std::size_t size, const std::string& pattern);

private:
    bool ResolveMissingFromLocalPdb(const std::wstring& cache_path,
                                    const std::uint8_t* module_base,
                                    std::size_t module_size,
                                    std::map<std::string, void*>& resolved_ptrs,
                                    std::map<std::string, std::string>& sources,
                                    std::vector<std::string>& logs) const;

    std::string server_build_{"pending_phase0"};
    std::wstring signatures_dir_;
    std::map<std::string, SignatureEntry> signatures_;
    ResolvedEnginePointers pointers_{};
};

}  // namespace helios
