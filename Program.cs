using System;

// Шаг 1. От while к for
int totalExercises = 8;

for (int number = totalExercises; number >= 1; number--)
{
    Console.WriteLine($"Упражнение {number}");
}

Console.WriteLine("Домашнее задание готово");


// Шаг 2. Шаг цикла
for (int room = 5; room <= 50; room += 5)
{
    Console.WriteLine($"Кабинет {room}");
}


// Шаг 3. Вложенные циклы
int totalWeeks = 3;

for (int week = 1; week <= totalWeeks; week++)
{
    for (int day = 1; day <= 5; day++)
    {
        Console.WriteLine($"Неделя {week}, день {day}");
    }

    Console.WriteLine("^_^");
}


// Шаг 4. break и continue
int skipped = 0;

for (int ticket = 1; ticket <= 30; ticket++)
{
    if (ticket == 4 || ticket == 12 || ticket == 19)
    {
        skipped++;
        continue;
    }

    Console.WriteLine($"Первый доступный билет: {ticket}");
    Console.WriteLine($"Пропущено билетов: {skipped}");
    break;
}


// Шаг 5. Знакомство с бесконечным for
for (; ; )
{
    Console.Write("Введите код группы (для выхода — «выход»): ");
    string groupCode = Console.ReadLine() ?? "";

    if (groupCode == "выход")
    {
        break;
    }

    Console.WriteLine($"Записан код группы: {groupCode}");
}

Console.WriteLine("Работа с журналом завершена");


// Самостоятельная задача А
{
    int n = 15;

    for (int i = 1; i <= n; i += 2)
    {
        Console.WriteLine(i);
    }
}


// Самостоятельная задача Г
{
    for (int i = 1; i <= 50; i++)
    {
        if (i % 3 == 0)
        {
            continue;
        }

        if (i % 7 == 0)
        {
            Console.WriteLine($"Первое число, кратное 7: {i}");
            break;
        }

        Console.WriteLine(i);
    }
}


// Индивидуальный вариант 1
{
    int n2 = 20;

    for (int i = 1; i <= n2; i++)
    {
        if (i % 3 == 0)
        {
            Console.WriteLine(i);
        }
    }
}


// Индивидуальный вариант 2
{
    int n3 = 20;
    int m = 3;

    for (int i = n3; i >= 0; i -= m)
    {
        Console.WriteLine(i);
    }
}
