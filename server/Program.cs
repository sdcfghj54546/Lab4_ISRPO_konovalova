using System;
class Program
{
    static void Main()
    {
        Console.WriteLine("Привет!");
        Console.WriteLine("ФИО: Коновалова Ангелина");
        Console.WriteLine("Группа: ИСП242");
        Console.WriteLine($"Дата: {DateTime.Now}\n");

        Console.WriteLine("Меню:");
        Console.WriteLine("1 — Показать ФИО");
        Console.WriteLine("2 — Показать группу");
        Console.WriteLine("3 — Показать дату");
        Console.WriteLine("4 — Выход");
    }
}