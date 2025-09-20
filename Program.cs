using System;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        ProcessStartInfo processInfo1 = new ProcessStartInfo
        {
            FileName = "notepad.exe",
            Arguments = "",
            UseShellExecute = false,
            RedirectStandardOutput = false,
            CreateNoWindow = false
        };

        Console.WriteLine($"Launching child process: {processInfo1.FileName}");

        try
        {
            using (Process process1 = new Process())
            {
                process1.StartInfo = processInfo1;
                process1.Start();

                process1.WaitForExit();

                int exitCode = process1.ExitCode;
                Console.WriteLine($"Child process finished with exit code: {exitCode}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to launch child process: {ex.Message}");
        }


        ProcessStartInfo processInfo2 = new ProcessStartInfo
        {
            FileName = "notepad.exe",
            Arguments = "",
            UseShellExecute = false,
            RedirectStandardOutput = false,
            CreateNoWindow = false
        };

        Console.WriteLine($"Launching child process: {processInfo2.FileName}");
        string termKey = Console.ReadLine();
        try
        {
            using (Process process2 = new Process())
            {
                process2.StartInfo = processInfo1;
                process2.Start();
                if (termKey == "0")
                {
                    process2.WaitForExit();
                }
                else if (termKey == "1")
                {
                    process2.Kill();
                }

                int exitCode = process2.ExitCode;
                Console.WriteLine($"Child process finished with exit code: {exitCode}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to launch child process: {ex.Message}");
        }

        try
        {
            Console.WriteLine("Enter the first number:");
            if (!double.TryParse(Console.ReadLine(), out double num1))
            {
                Console.WriteLine("Invalid first number.");
                return;
            }

            Console.WriteLine("Enter the second number:");
            if (!double.TryParse(Console.ReadLine(), out double num2))
            {
                Console.WriteLine("Invalid second number.");
                return;
            }

            Console.WriteLine("Enter the operation (+, -, *, /):");
            string operation = Console.ReadLine();

            if (operation != "+" && operation != "-" && operation != "*" && operation != "/")
            {
                Console.WriteLine("Invalid operation. Use +, -, *, or /.");
                return;
            }

            string arguments = $"{num1} {operation} {num2}";
            ProcessStartInfo processInfo = new ProcessStartInfo
            {
                FileName = "ChildCalculator.exe",
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true 
            };

            Console.WriteLine($"Launching child process: {processInfo.FileName} {arguments}");

            using (Process process = new Process())
            {
                process.StartInfo = processInfo;
                process.Start();

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                process.WaitForExit();

                if (!string.IsNullOrEmpty(error))
                {
                    Console.WriteLine($"Error from child process: {error}");
                }
                else
                {
                    Console.WriteLine($"Result from child process: {output}");
                }

                Console.WriteLine($"Child process finished with exit code: {process.ExitCode}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to launch child process: {ex.Message}");
        }


        try
        {
            Console.WriteLine("Enter absolute path:");
            string path = Console.ReadLine();

            Console.WriteLine("Enter a word:");
            string word = Console.ReadLine();


            string arguments = $"{path} {word}";
            ProcessStartInfo processInfo = new ProcessStartInfo
            {
                FileName = "WordFinder.exe",
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            Console.WriteLine($"Launching child process: {processInfo.FileName} {arguments}");

            using (Process process = new Process())
            {
                process.StartInfo = processInfo;
                process.Start();

                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                process.WaitForExit();

                if (!string.IsNullOrEmpty(error))
                {
                    Console.WriteLine($"Error: {error}");
                }
                else if (int.TryParse(output, out int count))
                {
                    Console.WriteLine($"The word '{word}' appears {count} time(s) in the file.");
                }
                else
                {
                    Console.WriteLine("Failed to parse the result.");
                }

                Console.WriteLine($"Child process finished with exit code: {process.ExitCode}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to launch child process: {ex.Message}");
        }
    }
}