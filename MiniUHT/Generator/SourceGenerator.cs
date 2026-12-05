using System.IO;
using System.Text;
using ReflectionTools.MiniUHT.Models;

namespace ReflectionTools.MiniUHT.Generator
{
    /// <summary>
    /// 生成 .reflected.cpp 文件
    /// 内容：StaticClassInfo 的实现 + 属性数据填充
    /// </summary>
    public class SourceGenerator : CodeGenerator
    {
        public override string Generate(ClassInfo classInfo, string outputDir)
        {
            string filePath = Path.Combine(outputDir, $"{classInfo.Name}.reflected.cpp");

            var sb = new StringBuilder();
            sb.AppendLine($"#include \"{classInfo.Name}.h\"");
            sb.AppendLine($"#include \"{classInfo.Name}.reflected.h\"");
            sb.AppendLine();
            sb.AppendLine(GetFileHeader());
            sb.AppendLine();

            
            // 实现 StaticClassInfo
            sb.AppendLine($"ClassInfo& {classInfo.Name}::StaticClassInfo() {{");
            sb.AppendLine("    static ClassInfo info = {");
            sb.AppendLine($"        \"{classInfo.Name}\",  // 类名");
            sb.AppendLine("        {");

            // 填充每个属性的 PropertyInfo
            foreach (var prop in classInfo.Properties)
            {
                sb.AppendLine($"            {{ \"{prop.Name}\", offsetof({classInfo.Name}, {prop.Name}), sizeof({prop.CleanType}), \"{prop.CleanType}\" }},");
            }

            sb.AppendLine("        }");
            sb.AppendLine("    };");
            sb.AppendLine("    return info;");
            sb.AppendLine("}");
            
            /*
             *  #include “XXX.h”
             *  #include "XXX.reflected.h"
             *
             *  //由 MiniUHT 自动生成，请勿手动修改！
             *
             *  ClassInfo& XXX::StaticClassInfo()
             *  {
             *      static ClassInfo info =
             *      {
             *          "XXX", //类名
             *          ｛
             *              “Health”,
             *              ......
             *          }
             *      }
             *      return info;
             *  }
             */
            
            File.WriteAllText(filePath, sb.ToString());
            return filePath;
        }
    }
}