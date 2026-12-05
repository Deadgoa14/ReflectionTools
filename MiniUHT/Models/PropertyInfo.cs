namespace ReflectionTools.MiniUHT.Models
{
    /// <summary>
    /// 解析后的属性信息，对应一个 UPROPERTY 标记的字段
    /// </summary>
    public class PropertyInfo
    {
        /// <summary>字段名，如 "Health"</summary>
        public string Name { get; set; }

        /// <summary>字段类型，如 "int"、"float"、"std::string"</summary>
        public string Type { get; set; }

        /// <summary>UPROPERTY 括号里的说明符，如 "EditAnywhere, BlueprintReadWrite"</summary>
        public string Specifiers { get; set; }

        public PropertyInfo(string name, string type, string specifiers = "")
        {
            Name = name;
            Type = type;
            Specifiers = specifiers;
        }

        /// <summary>
        /// 清理类型名（去掉指针/引用符号），用于 sizeof 和 typeName 字符串
        /// </summary>
        public string CleanType => Type.Replace("*", "").Replace("&", "").Trim();
    }
}