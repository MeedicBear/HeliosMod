#pragma once

#include <cstddef>
#include <cstdint>

namespace helios::ue4 {

// Verified UE 4.27.2 (Win64 Shipping, Stats: Off) reflection layouts.
// Cross-checked against RE-UE4SS v4.0.0 runtime output and shipped PDB.

constexpr int32_t kRfClassDefaultObject = 0x00000010;
constexpr int32_t kRfArchetypeObject = 0x00000020;
constexpr int32_t kObjItemFlagPendingKill = (1 << 29);
constexpr int32_t kObjectsPerChunk = 64 * 1024;  // 65536
constexpr uint32_t kNamePoolMaxBlocks = 8192;

struct FName {
    int32_t comparison_index{0};
    int32_t number{0};
};
static_assert(sizeof(FName) == 8, "UE 4.27 FName expected to be 8 bytes");

template <typename T>
struct TArray {
    T* data{nullptr};
    int32_t count{0};
    int32_t max{0};
};
static_assert(sizeof(TArray<void*>) == 0x10, "UE 4.27 TArray expected to be 16 bytes");

struct FString : TArray<wchar_t> {
    const wchar_t* CStr() const { return (data && count > 0) ? data : L""; }
};
static_assert(sizeof(FString) == 0x10, "UE 4.27 FString expected to be 16 bytes");

struct FVector {
    float x{0.0f};
    float y{0.0f};
    float z{0.0f};
};
static_assert(sizeof(FVector) == 12, "UE 4.27 FVector expected to be 12 bytes");

struct FRotator {
    float pitch{0.0f};
    float yaw{0.0f};
    float roll{0.0f};
};
static_assert(sizeof(FRotator) == 12, "UE 4.27 FRotator expected to be 12 bytes");

struct FNamePool {
    uint8_t lock[8]{};              // 0x00 (FRWLock)
    uint32_t current_block{0};      // 0x08
    uint32_t current_byte_cursor{0};// 0x0C
    uint8_t* blocks[kNamePoolMaxBlocks]{};  // 0x10
};
static_assert(offsetof(FNamePool, current_block) == 0x08, "FNamePool::CurrentBlock offset mismatch");
static_assert(offsetof(FNamePool, blocks) == 0x10, "FNamePool::Blocks offset mismatch");

struct UObjectBase {
    void** vtable{nullptr};          // 0x00
    int32_t object_flags{0};         // 0x08
    int32_t internal_index{0};       // 0x0C
    struct UClass* class_private{nullptr};  // 0x10
    FName name_private{};            // 0x18
    UObjectBase* outer_private{nullptr};    // 0x20
};
static_assert(offsetof(UObjectBase, object_flags) == 0x08);
static_assert(offsetof(UObjectBase, internal_index) == 0x0C);
static_assert(offsetof(UObjectBase, class_private) == 0x10);
static_assert(offsetof(UObjectBase, name_private) == 0x18);
static_assert(offsetof(UObjectBase, outer_private) == 0x20);
static_assert(sizeof(UObjectBase) == 0x28, "UE 4.27 UObjectBase expected to be 0x28 bytes");

struct UField : UObjectBase {
    UField* next{nullptr};           // 0x28
};
static_assert(sizeof(UField) == 0x30);

struct FFieldClass {
    FName name{};                    // 0x00
};

struct FFieldVariant {
    void* container{nullptr};        // 0x00 (UObject* or FField*)
    bool b_is_uobject{false};        // 0x08
    uint8_t pad[7]{};                // 0x09..0x0F
};
static_assert(sizeof(FFieldVariant) == 0x10, "UE 4.27 FFieldVariant expected to be 16 bytes");

struct FField {
    void** vtable{nullptr};          // 0x00
    FFieldClass* class_private{nullptr};  // 0x08
    FFieldVariant owner{};           // 0x10
    FField* next{nullptr};           // 0x20
    FName name_private{};            // 0x28
    uint32_t flags_private{0};       // 0x30
    uint32_t pad_field{0};           // 0x34
};
static_assert(offsetof(FField, next) == 0x20);
static_assert(offsetof(FField, name_private) == 0x28);
static_assert(sizeof(FField) == 0x38, "UE 4.27 FField expected to be 0x38 bytes");

struct FProperty : FField {
    int32_t array_dim{0};                     // 0x38
    int32_t element_size{0};                  // 0x3C
    uint64_t property_flags{0};               // 0x40
    uint16_t rep_index{0};                    // 0x48
    uint8_t blueprint_replication_condition{0};  // 0x4A
    uint8_t pad_prop0{0};                     // 0x4B
    int32_t offset_internal{0};               // 0x4C
    FName rep_notify_func{};                  // 0x50
    FProperty* property_link_next{nullptr};   // 0x58
    FProperty* next_ref{nullptr};             // 0x60
    FProperty* destructor_link_next{nullptr}; // 0x68
    FProperty* post_construct_link_next{nullptr};  // 0x70
};
static_assert(offsetof(FProperty, offset_internal) == 0x4C, "FProperty::Offset_Internal mismatch");
static_assert(sizeof(FProperty) == 0x78, "UE 4.27 FProperty expected to be 0x78 bytes");

struct FBoolProperty : FProperty {
    uint8_t field_size{0};   // 0x78
    uint8_t byte_offset{0};  // 0x79
    uint8_t byte_mask{0};    // 0x7A
    uint8_t field_mask{0};   // 0x7B
};
static_assert(offsetof(FBoolProperty, field_size) == 0x78, "UE 4.27 FBoolProperty::FieldSize offset mismatch");
static_assert(offsetof(FBoolProperty, byte_offset) == 0x79, "UE 4.27 FBoolProperty::ByteOffset offset mismatch");
static_assert(offsetof(FBoolProperty, field_mask) == 0x7B, "UE 4.27 FBoolProperty::FieldMask offset mismatch");
static_assert(sizeof(FBoolProperty) == 0x80, "UE 4.27 FBoolProperty expected to be 0x80 bytes (8-byte aligned)");

struct UStruct : UField {
    uint8_t pad_struct_0[0x10]{};    // 0x30 (FStructBaseChain)
    UStruct* super_struct{nullptr};  // 0x40
    UField* children{nullptr};       // 0x48
    FField* child_properties{nullptr};  // 0x50
    int32_t properties_size{0};      // 0x58
    int32_t min_alignment{0};        // 0x5C
};
static_assert(offsetof(UStruct, super_struct) == 0x40);
static_assert(offsetof(UStruct, children) == 0x48);
static_assert(offsetof(UStruct, child_properties) == 0x50);
static_assert(offsetof(UStruct, properties_size) == 0x58);

struct UClass : UStruct {
};

struct FEnumNamePair {
    FName name{};                    // 0x00
    int64_t value{0};                // 0x08
};
static_assert(sizeof(FEnumNamePair) == 16, "UE 4.27 FEnumNamePair expected to be 16 bytes");

struct UEnum : UField {
    FString cpp_type{};              // 0x30
    TArray<FEnumNamePair> names{};   // 0x40
};
static_assert(offsetof(UEnum, cpp_type) == 0x30, "UE 4.27 UEnum::CppType offset mismatch");
static_assert(offsetof(UEnum, names) == 0x40, "UE 4.27 UEnum::Names offset mismatch");

struct UFunction : UStruct {
    uint8_t pad_fn_prefix[0x50]{};   // Remaining UStruct fields in UE 4.27 (Script, etc.)
    uint32_t function_flags{0};
    uint8_t num_parms{0};
    uint8_t pad_fn0{0};
    uint16_t parms_size{0};
    uint16_t return_value_offset{0};
    uint16_t rpc_id{0};
    uint16_t rpc_response_id{0};
    uint16_t pad_fn1{0};
    FProperty* first_property_to_init{nullptr};
    UFunction* event_graph_function{nullptr};
    int32_t event_graph_call_offset{0};
    uint32_t pad_fn2{0};
    void* func{nullptr};
};

struct FUObjectItem {
    UObjectBase* object{nullptr};
    int32_t flags{0};
    int32_t cluster_root_index{0};
    int32_t serial_number{0};
    int32_t pad{0};
};
static_assert(sizeof(FUObjectItem) == 0x18, "UE 4.27 FUObjectItem expected to be 0x18 bytes");

struct FChunkedFixedUObjectArray {
    FUObjectItem** objects{nullptr};
    FUObjectItem* pre_allocated_objects{nullptr};
    int32_t max_elements{0};
    int32_t num_elements{0};
    int32_t max_chunks{0};
    int32_t num_chunks{0};
};

struct FUObjectArray {
    int32_t obj_first_gc_index{0};
    int32_t obj_last_non_gc_index{0};
    int32_t max_objects_not_considered_by_gc{0};
    bool open_for_disregard_for_gc{false};
    uint8_t pad[3]{};
    FChunkedFixedUObjectArray obj_objects{};
};
static_assert(offsetof(FUObjectArray, obj_objects) == 0x10);

}  // namespace helios::ue4
