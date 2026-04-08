using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace UserActionStack
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ConcurrentStack<string> stack = new ConcurrentStack<string>();

            List<Task> producerTasks = new List<Task>();

            producerTasks.Add(Task.Run(() => AddActions(stack, "Потік 1", new List<string>
            {
                "Відкрив документ",
                "Змінив заголовок",
                "Зберіг документ"
            })));

            producerTasks.Add(Task.Run(() => AddActions(stack, "Потік 2", new List<string>
            {
                "Вставив зображення",
                "Видалив абзац",
                "Закрив документ"
            })));

            producerTasks.Add(Task.Run(() => AddActions(stack, "Потік 3", new List<string>
            {
                "Створив новий файл",
                "Скопіював текст",
                "Надрукував документ"
            })));

            await Task.WhenAll(producerTasks);

            Console.WriteLine();
            Console.WriteLine("Усі дії додані у стек.");
            Console.WriteLine();

            Console.WriteLine("Скасування дій:");
            while (!stack.IsEmpty)
            {
                if (stack.TryPop(out string action))
                {
                    Console.WriteLine($"Скасовано дію: {action}");
                    await Task.Delay(500);
                }
            }

            Console.WriteLine();
            Console.WriteLine("Стек порожній.");
            Console.ReadKey();
        }

        static void AddActions(ConcurrentStack<string> stack, string threadName, List<string> actions)
        {
            foreach (string action in actions)
            {
                stack.Push(action);
                Console.WriteLine($"{threadName} додав дію: {action}");
                Thread.Sleep(300);
            }
        }
    }
}