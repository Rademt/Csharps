using System;
using System.IO;
using System.Text;

class Program
{
    public delegate string TextOperation(string text);

    static void Main()
    {
        string inputFile = "textPD22.txt";
        string outputFile = "resultPD22.txt";

        if (!File.Exists(inputFile))
        {
            Console.WriteLine($"Error: Файл {inputFile} не знайден у папці с програмою!");
            return;
        }

        File.WriteAllText(outputFile, string.Empty);

        Console.WriteLine("Обробка тексту...");

        ProcessFile(inputFile, outputFile, ToUpperCase);
        ProcessFile(inputFile, outputFile, CountChars);
        ProcessFile(inputFile, outputFile, CountWords);

        Console.WriteLine($"Готово! Перевір файл {outputFile}");
    }

    static string ToUpperCase(string text) => "UPPERCASE:\n" + text.ToUpper();

    static string CountChars(string text) => "Number of characters in the file : " + text.Length;

    static string CountWords(string text)
    {
        var words = text.Split(new[] { ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        return "Number of words in the file : " + words.Length;
    }

    static void ProcessFile(string inputPath, string outputPath, TextOperation operation)
    {
        try
        {
            string text = File.ReadAllText(inputPath);
            string result = operation(text);

            File.AppendAllText(outputPath, result + "\n" + new string(' ', 20) + "\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }
}