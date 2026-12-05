using System;
using System.IO;
using ReflectionTools.MiniUHT.Parser;
using ReflectionTools.MiniUHT.Generator;

namespace ReflectionTools.MiniUHT
{
    /// <summary>
    /// UHT 入口驱动器
    /// 职责：协调解析器 + 代码生成器，完成从 .h 到 .reflected.h/.cpp 的流程
    /// 对标 UE 的 UnrealHeaderTool 主流程
    /// </summary>
    public class UHTDriver
    {
        private readonly HeaderParser _parser;
        private readonly HeaderGenerator _headerGen;
        private readonly SourceGenerator _sourceGen;

        public UHTDriver()
        {
            _parser = new HeaderParser();
            _headerGen = new HeaderGenerator();
            _sourceGen = new SourceGenerator();
        }

        /// <summary>
        /// 处理单个头文件，生成反射代码
        /// </summary>
        /// <param name="headerFilePath">输入头文件路径（如 Enemy.h）</param>
        /// <param name="outputDir">输出目录，默认与头文件同目录</param>
        /// <returns>是否成功生成</returns>
        public bool ProcessHeader(string headerFilePath, string outputDir = null)
        {
            Console.WriteLine($"[UHT] 开始处理: {headerFilePath}");

            // 1. 解析头文件
            var classInfo = _parser.Parse(headerFilePath);
            if (classInfo == null)
            {
                Console.WriteLine("[UHT] 解析失败，跳过");
                return false;
            }

            // 2. 确定输出目录
            if (string.IsNullOrEmpty(outputDir))
                outputDir = Path.GetDirectoryName(headerFilePath);

            // 3. 生成 .reflected.h
            string headerPath = _headerGen.Generate(classInfo, outputDir);
            Console.WriteLine($"[UHT] 生成头文件: {headerPath}");

            // 4. 生成 .reflected.cpp
            string sourcePath = _sourceGen.Generate(classInfo, outputDir);
            Console.WriteLine($"[UHT] 生成源文件: {sourcePath}");

            Console.WriteLine("[UHT] 处理完成");
            return true;
        }
    }
}