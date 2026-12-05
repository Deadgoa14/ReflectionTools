using ReflectionTools.MiniUHT.Models;

namespace ReflectionTools.MiniUHT.Generator
{
    /// <summary>
    /// 代码生成器基类，定义生成接口
    /// </summary>
    public abstract class CodeGenerator
    {
        /// <summary>
        /// 为指定类生成代码，返回生成的文件路径
        /// </summary>
        public abstract string Generate(ClassInfo classInfo, string outputDir);

        /// <summary>
        /// 生成文件头部注释
        /// </summary>
        protected string GetFileHeader()
        {
            return "// ============================================\n" +
                   "// 由 MiniUHT 自动生成，请勿手动修改！\n" +
                   "// ============================================\n";
        }
    }
}