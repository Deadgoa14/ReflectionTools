using System;
using System.IO;
using System.Linq;
using ReflectionTools.MiniUHT;
using ReflectionTools.MiniUBT.Compiler;

namespace MiniUBT
{
    /// <summary>
    /// MiniUBT 主程序
    /// 职责：扫描项目 → 调用 UHT 生成反射代码 → 调用编译器编译
    /// 对标 UE 的 UnrealBuildTool 主流程
    /// </summary>
    class Program
    {
        static int Main(string[] args)
        {
            // 用法: MiniUBT.exe <项目目录>
            if (args.Length < 1)
            {
                Console.WriteLine("用法: MiniUBT.exe <项目目录>");
                Console.WriteLine("示例: MiniUBT.exe ../TestProject");
                return 1;
            }

            string projectDir = args[0];
            if (!Directory.Exists(projectDir))
            {
                Console.WriteLine($"目录不存在: {projectDir}");
                return 1;
            }

            Console.WriteLine("=== MiniUBT 构建开始 ===");
            Console.WriteLine($"项目目录: {projectDir}");
            Console.WriteLine();

            // ========== 阶段 1：扫描头文件，调用 UHT 生成反射代码 ==========
            Console.WriteLine("--- 阶段 1: UHT 代码生成 ---");
            var uht = new UHTDriver();
            var headerFiles = Directory.GetFiles(projectDir, "*.h")
                .Where(f => !f.EndsWith(".reflected.h")) // 排除已生成的文件
                .ToArray();

            int generatedCount = 0;
            foreach (var header in headerFiles)
            {
                // 只处理包含 UCLASS 标记的头文件
                string content = File.ReadAllText(header);
                if (content.Contains("UCLASS"))
                {
                    if (uht.ProcessHeader(header))
                        generatedCount++;
                }
            }
            Console.WriteLine($"UHT 完成，共处理 {generatedCount} 个头文件");
            Console.WriteLine();

            // ========== 阶段 2：收集所有 .cpp 文件，调用编译器 ==========
            Console.WriteLine("--- 阶段 2: C++ 编译 ---");
            var compiler = new MSVCCompiler();

            // 收集所有 .cpp 文件（包括 UHT 生成的 .reflected.cpp）
            var sourceFiles = Directory.GetFiles(projectDir, "*.cpp")
                .Select(f => Path.GetFullPath(f))
                .ToArray();

            Console.WriteLine($"待编译文件: {string.Join(", ", sourceFiles.Select(Path.GetFileName))}");

            // 编译并链接
            string outputExe = Path.Combine(projectDir, "TestProject.exe");
            bool success = compiler.Compile(sourceFiles, outputExe, new[] { projectDir });

            Console.WriteLine();
            if (success)
            {
                Console.WriteLine("=== 构建成功！===");
                Console.WriteLine($"输出: {outputExe}");
                return 0;
            }
            else
            {
                Console.WriteLine("=== 构建失败！===");
                return 1;
            }
        }
    }
}