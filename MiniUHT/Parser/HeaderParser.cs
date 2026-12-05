using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using ReflectionTools.MiniUHT.Models;

namespace ReflectionTools.MiniUHT.Parser
{
    /// <summary>
    /// 头文件解析器：用正则扫描 .h 文件，提取 UCLASS 和 UPROPERTY 信息
    /// 对标 UE 的 UHT 解析阶段
    /// </summary>
    public class HeaderParser
    {
        // 匹配: UCLASS(...) class ClassName : public ParentClass
        //元素1：Specifier
        //元素2：ClassName
        //元素3：ParentClass
        private static readonly Regex ClassRegex = new Regex(
            @"UCLASS\s*\(([^)]*)\)\s*class\s+(\w+)\s*(?::\s*public\s+(\w+))?",
            RegexOptions.Compiled);

        // 匹配: UPROPERTY(...) Type Name;
        //元素1：Specifier
        //元素2：Type
        //元素3：Name
        private static readonly Regex PropertyRegex = new Regex(
            @"UPROPERTY\s*\(([^)]*)\)\s+([\w:]+\s*[*&]?)\s+(\w+)\s*;",
            RegexOptions.Compiled);

        /// <summary>
        /// 解析指定头文件，返回提取到的类信息
        /// </summary>
        public ClassInfo Parse(string headerFilePath)
        {
            if (!File.Exists(headerFilePath))
                throw new FileNotFoundException($"头文件不存在: {headerFilePath}");
            
            //读取xxx.h的文本信息
            string content = File.ReadAllText(headerFilePath);

            // 1. 解析 UCLASS
            var classMatch = ClassRegex.Match(content);
            if (!classMatch.Success)
            {
                Console.WriteLine($"[Parser] 未找到 UCLASS 标记: {headerFilePath}");
                return null;
            }
            
            //根据正则表达式匹配到的UCLASS文本，创建反射信息。
            string classSpecifiers = classMatch.Groups[1].Value.Trim();
            string className = classMatch.Groups[2].Value;
            string parentClass = classMatch.Groups[3].Success
                ? classMatch.Groups[3].Value
                : "ReflectObject"; // 默认基类
            var classInfo = new ClassInfo(className, parentClass, classSpecifiers);
            Console.WriteLine($"[Parser] 发现类: {className} (继承 {parentClass})");

            // 2. 解析所有 UPROPERTY
            foreach (Match propMatch in PropertyRegex.Matches(content))
            {
                string specifiers = propMatch.Groups[1].Value.Trim();
                string type = propMatch.Groups[2].Value.Trim();
                string name = propMatch.Groups[3].Value;

                classInfo.Properties.Add(new PropertyInfo(name, type, specifiers));
                Console.WriteLine($"[Parser]   属性: {name} ({type}) [{specifiers}]");
            }

            return classInfo;
        }
    }
}