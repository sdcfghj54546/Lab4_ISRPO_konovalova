using System;
class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Привет!");
            Console.WriteLine("ФИО: Коновалова Ангелина");
            Console.WriteLine("Группа: ИСП242");
            Console.WriteLine($"Дата: {DateTime.Now}\n");
            Console.WriteLine("1 — Показать ФИО");
            Console.WriteLine("2 — Показать группу");
            Console.WriteLine("3 — Показать дату");
            Console.WriteLine("4 — Выход");
            Console.Write("Выберите пункт: ");

            string choice = Console.ReadLine();
            if (choice == "1") Console.WriteLine("Коновалова Ангелина");
            else if (choice == "2") Console.WriteLine("ИСП242");
            else if (choice == "3") Console.WriteLine(DateTime.Now);
            else if (choice == "4") break;

            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}