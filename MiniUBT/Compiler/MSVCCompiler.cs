using System;
using System.Diagnostics;
using System.IO;

namespace ReflectionTools.MiniUBT.Compiler
{
    /// <summary>
    /// 封装 MSVC 编译器 (cl.exe) 的调用
    /// </summary>
    public class MSVCCompiler
    {
        /// <summary>
        /// 编译并链接生成可执行文件
        /// </summary>
        /// <param name="sourceFiles">要编译的 .cpp 文件列表</param>
        /// <param name="outputExe">输出的 .exe 文件名</param>
        /// <param name="includeDirs">头文件搜索目录</param>
        /// <returns>是否编译成功</returns>
        public bool Compile(string[] sourceFiles, string outputExe, string[] includeDirs = null)
        {
            // 构建 cl.exe 命令行参数
            string args = "/EHsc /std:c++17 /Fe:" + outputExe;

            // 添加头文件搜索路径
            if (includeDirs != null)
            {
                foreach (var dir in includeDirs)
                {
                    args += $" /I\"{dir}\"";
                }
            }

            // 添加源文件
            foreach (var file in sourceFiles)
            {
                args += $" \"{file}\"";
            }

            Console.WriteLine($"[Compiler] 执行: cl.exe {args}");

            var psi = new ProcessStartInfo("cl.exe", args)
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            using (var process = Process.Start(psi))
            {
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();

                if (!string.IsNullOrEmpty(output))
                    Console.WriteLine(output);
                if (!string.IsNullOrEmpty(error))
                    Console.Error.WriteLine(error);

                return process.ExitCode == 0;
            }
        }
    }
}