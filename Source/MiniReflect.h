// MiniReflect.h —— 标记宏，对编译器几乎无意义
#pragma once
#include <string>
#include <vector>
#include <cstddef>  // offsetof

#define UCLASS(...)
#define UPROPERTY(...)
#define GENERATED_BODY()
//不能在这里#define GENERATED_BODY()，因为其实每个UCLASS类对应的GENERATED_BODY()都不一样。

// ============================================
// 属性信息：描述一个 UPROPERTY 字段
// ============================================
struct PropertyInfo {
    const char* name;      // 字段名，如 "Health"
    size_t offset;         // 在类中的内存偏移量
    size_t size;           // 字段大小（字节）
    const char* typeName;  // 类型名，如 "int" / "float"
};

// ============================================
// 类信息：描述一个 UCLASS 类的元数据
// ============================================
struct ClassInfo {
    const char* className;          // 类名，如 "Enemy"
    std::vector<PropertyInfo> props; // 所有属性
};

// ============================================
// 反射对象基类：所有 UCLASS 类必须继承它
// ============================================
class ReflectObject {
public:
    virtual ~ReflectObject() = default;

    // 纯虚函数：强制每个子类通过 GENERATED_BODY() 提供实现
    virtual const ClassInfo* GetClassInfo() const = 0;
};