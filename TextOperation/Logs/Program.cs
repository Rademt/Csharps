using System;
using System.IO;

namespace Logs
class MessagePublisher
{
    public event Action<string> OnSend;

    public void Send(string text)
    {
        OnSend?.Invoke(text);
    }
}

class FileLogger
{
    public void Save(string text)
    {
        string time = DateTime.Now.ToString("HH:mm:ss");
        File.AppendAllText("logPD22.txt", $"[{time}] {text}\n");
    }
}

class Program
{
    static void Main()
    {
        MessagePublisher pub = new MessagePublisher();
        FileLogger log = new FileLogger();

        pub.OnSend += log.Save;

        Console.WriteLine("Програма логування повідомлень ПД-22");
        Console.WriteLine("Будь ласка, введіть 4 рядки тексту:");

        for (int i = 0; i < 4; i++)
        {
            Console.Write($"{i + 1}. Введіть текст: ");
            string input = Console.ReadLine();
            pub.Send(input);
        }

        Console.WriteLine("Готово! Всі повідомлення збережені у файлі.");
    }
}