using System.Collections.Generic;

namespace ReflectionTools.MiniUHT.Models
{
    /// <summary>
    /// 解析后的类信息，对应一个 UCLASS 标记的类
    /// </summary>
    public class ClassInfo
    {
        /// <summary>类名，如 "Enemy"</summary>
        public string Name { get; set; }

        /// <summary>父类名，如 "ReflectObject"</summary>
        public string ParentClass { get; set; }

        /// <summary>UCLASS 括号里的说明符</summary>
        public string Specifiers { get; set; }

        /// <summary>该类所有 UPROPERTY 标记的属性</summary>
        public List<PropertyInfo> Properties { get; set; } = new List<PropertyInfo>();

        public ClassInfo(string name, string parentClass, string specifiers = "")
        {
            Name = name;
            ParentClass = parentClass;
            Specifiers = specifiers;
        }
    }
}