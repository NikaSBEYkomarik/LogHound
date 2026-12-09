using LogHound.Core;

if (args.Length == 0)
{
    Console.Error.WriteLine("Ошибка: не указан путь к файлу лога.");
    return 1;
}

string logPath = args[0];
if (!File.Exists(logPath))
{
    Console.Error.WriteLine($"Ошибка: файл не найден: {logPath}");
    return 1;
}

int totalLines = 0;
int parsedLines = 0;

foreach (string line in File.ReadLines(logPath))
{
    totalLines++;

    if (LogParser.TryParse(line, out _))
    {
        parsedLines++;
    }
}

Console.WriteLine($"Всего строк: {totalLines}");
Console.WriteLine($"Разобрано: {parsedLines}");
Console.WriteLine($"Не разобрано: {totalLines - parsedLines}");
return 0;
