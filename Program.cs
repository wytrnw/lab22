using System.Collections.Generic;

HashSet<string> excludedWords = new HashSet<string> { "и", "в", "на" };

Console.Write("Введите слово для добавления в исключения: ");
string addWord = Console.ReadLine() ?? "";
addWord = addWord.Trim().ToLowerInvariant();

if (excludedWords.Add(addWord)) {
    Console.WriteLine("Исключение добавлено");
} else {
    Console.WriteLine("Такое исключение уже есть");
}

Console.Write("Введите слово для удаления из исключений: ");
string removeWord = Console.ReadLine() ?? "";
removeWord = removeWord.Trim().ToLowerInvariant();

if (excludedWords.Remove(removeWord)) {
    Console.WriteLine("Исключение удалено");
} else {
    Console.WriteLine("Такого исключения нет");
}

Console.WriteLine("Количество исключений: " + excludedWords.Count);

Console.Write("Введите текст: ");
string text = Console.ReadLine() ?? "";

string[] words = text.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);

Dictionary<string, int> frequencies = new Dictionary<string, int>();
int skipped = 0;

foreach (string word in words) {
    if (excludedWords.Contains(word)) {
        skipped = skipped + 1;
    } else {
        AddWord(frequencies, word);
    }
}

Console.WriteLine();
Console.WriteLine(">>> Анализ слов <<<");
Console.WriteLine();
Console.WriteLine("Исходная строка: [" + text + "]");
Console.WriteLine("Всего слов: " + words.Length);
Console.WriteLine("Пропущено слов: " + skipped);
Console.WriteLine("Учтено слов: " + SumFrequencies(frequencies));
Console.WriteLine("Разных учтённых слов: " + frequencies.Count);
Console.WriteLine();
Console.WriteLine("Частоты слов:");
PrintFrequencies(frequencies);

Console.WriteLine();
Console.Write("Введите слово для поиска: ");
string searchWord = Console.ReadLine() ?? "";
searchWord = searchWord.Trim().ToLowerInvariant();

if (frequencies.TryGetValue(searchWord, out int count)) {
    Console.WriteLine("Количество вхождений: " + count);
} else {
    Console.WriteLine("Слово не найдено");
}



void PrintFrequencies(Dictionary<string, int> frequencies) {
    if (frequencies.Count == 0) {
        Console.WriteLine("Нет слов для анализа");
        return;
    }

    foreach (KeyValuePair<string, int> entry in frequencies) {
        Console.WriteLine($"{entry.Key}: {entry.Value}");
    }
}



void AddWord(Dictionary<string, int> frequencies, string word) {
    if (frequencies.TryGetValue(word, out int count)) {
        frequencies[word] = count + 1;
    } else {
        frequencies.Add(word, 1);
    }
}



int SumFrequencies(Dictionary<string, int> frequencies) {
    int sum = 0;

    foreach (KeyValuePair<string, int> entry in frequencies) {
        sum += entry.Value;
    }
    return sum;
}



// Console.WriteLine("Вариант 1. Слова с заданной частотой");
// Console.Write("Введите порог частоты: ");
// int limit = int.Parse(Console.ReadLine() ?? "0");
// Console.WriteLine($"Слов с частотой не меньше {limit}: {CountFrequentWords(frequencies, limit)}");
// int CountFrequentWords(Dictionary<string, int> frequencies, int limit) {
//     int count = 0;

//     foreach (KeyValuePair<string, int> entry in frequencies) {
//         if (entry.Value >= limit) {
//             count++;
//         }
//     }

//     return count;
// }