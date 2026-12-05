using System.IO;
using System.Text;
using ReflectionTools.MiniUHT.Models;

namespace ReflectionTools.MiniUHT.Generator
{
    /// <summary>
    /// 生成 .reflected.h 文件
    /// 内容：GENERATED_BODY 宏定义 + ClassInfo 声明
    /// </summary>
    public class HeaderGenerator : CodeGenerator
    {
        public override string Generate(ClassInfo classInfo, string outputDir)
        {
            string filePath = Path.Combine(outputDir, $"{classInfo.Name}.reflected.h");

            var sb = new StringBuilder();
            sb.AppendLine("#pragma once");
            sb.AppendLine("#include \"MiniReflect.h\"");
            sb.AppendLine();
            sb.AppendLine(GetFileHeader());
            sb.AppendLine();

            // GENERATED_BODY 宏：声明 StaticClassInfo + 实现 GetClassInfo
            sb.AppendLine("#define GENERATED_BODY() \\");
            sb.AppendLine("public: \\");
            sb.AppendLine($"    static ClassInfo& StaticClassInfo(); \\");
            sb.AppendLine("    const ClassInfo* GetClassInfo() const override { \\");
            sb.AppendLine("        return &StaticClassInfo(); \\");
            sb.AppendLine("    } \\");
            sb.AppendLine("private:");
            
            //写入文件
            File.WriteAllText(filePath, sb.ToString());
            return filePath;
        }
    }
}