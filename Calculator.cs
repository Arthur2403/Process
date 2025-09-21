using System;

class Calculator
{
    static int Main(string[] args)
    {
        try
        {
            if (args.Length != 3)
            {
                Console.Error.WriteLine("Usage: ChildCalculator.exe <number1> <operation> <number2>");
                return 1;
            }

            if (!double.TryParse(args[0], out double num1))
            {
                Console.Error.WriteLine("Invalid first number.");
                return 1;
            }

            string operation = args[1];
            if (!double.TryParse(args[2], out double num2))
            {
                Console.WriteLine("Invalid second number.");
                return 1;
            }

            double result;
            switch (operation)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    if (num2 == 0)
                    {
                        Console.Error.WriteLine("Division by zero is not allowed.");
                        return 1;
                    }
                    result = num1 / num2;
                    break;
                default:
                    Console.Error.WriteLine("Invalid operation. Use +, -, *, or /.");
                    return 1;
            }

            result = Math.Round(result, 3);

            Console.WriteLine(result.ToString("F3"));
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }
}