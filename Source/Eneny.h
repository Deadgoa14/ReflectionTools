#pragma once
#include "MiniReflect.h"

UCLASS()
class Enemy : public ReflectObject
{
    GENERATED_BODY()
public:
    UPROPERTY(EditAnywhere)
    int Health;

    UPROPERTY(EditAnywhere)
    float Speed;

    UPROPERTY()
    std::string Name;
};