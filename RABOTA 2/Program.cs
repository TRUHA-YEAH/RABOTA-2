using System;
using System.IO;

namespace Module02_Homework
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Mission completed,boss");
        }
    }

    // Использование параметризованных методов
    public class Logger
    {
        public void Log(string level, string message)
        {
            Console.WriteLine($"{level}: {message}");
        }
    }

    // Использование общих конфигурационных настроек
    public static class AppConfig
    {
        public const string ConnectionString = "Server=myServer;Database=myDb;User Id=myUser;Password=myPass;";
    }

    public class DatabaseService
    {
        public void Connect()
        {
            string connectionString = AppConfig.ConnectionString;
            Console.WriteLine($"Connecting using: {connectionString}"); 
        }
    }

    public class LoggingService
    {
        public void Log(string message)
        {
            string connectionString = AppConfig.ConnectionString;
            Console.WriteLine($"Logging to DB using: {connectionString}"); 
        }
    }

    // Избегание ненужного вложения кода
    public class NumberProcessor
    {
        public void ProcessNumbers(int[]? numbers) 
        {
            if (numbers == null || numbers.Length == 0) return;

            foreach (var number in numbers)
            {
                if (number > 0) Console.WriteLine(number);
            }
        }
    }

    // Избегание избыточного использования исключений
    public class Calculator
    {
        public int Divide(int a, int b)
        {
            if (b == 0) return 0;
            return a / b;
        }
    }

    // Создание многофункционального класса
    public class User
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
    }

    // Добавление ненужных настроек или конфигураций
    public class FileReader
    {
        public string ReadFile(string filePath)
        {
            return "file content";
        }
    }

    // Добавление ненужных методов и функций
    public class ReportGenerator
    {
        public void GeneratePdfReport()
        {
        }
    }
}