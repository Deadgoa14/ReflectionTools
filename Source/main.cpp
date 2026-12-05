#include <iostream>
#include "Enemy.h"


int main()
{
    Enemy enemy;
    enemy.Health = 100;
    enemy.Speed = 5.0f;
    enemy.Name = "Goblin";

    // 通过反射系统查询
    const ClassInfo* info = enemy.GetClassInfo();
    std::cout << "类名: " << info->className << std::endl;
    std::cout << "属性数量: " << info->props.size() << std::endl;

    for (const auto& prop : info->props)
    {
        std::cout << "  - " << prop.name 
                  << " (" << prop.typeName 
                  << ", offset=" << prop.offset 
                  << ", size=" << prop.size << ")" << std::endl;
    }

    return 0;
}