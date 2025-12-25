using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.Write("Введіть шлях до директорії: ");
        string directoryPath = Console.ReadLine();

        if (!Directory.Exists(directoryPath))
        {
            Console.WriteLine("Директорія не знайдена.");
            return;
        }

        Console.Write("Введіть слово для пошуку: ");
        string word = Console.ReadLine();

        Console.WriteLine("Пошук починається...");

        var results = await SearchWordInDirectoryAsync(directoryPath, word);

        Console.WriteLine("\nЗвіт про результати пошуку:");

        if (results.Count == 0)
        {
            Console.WriteLine("Жодних входжень слова не знайдено.");
        }
        else
        {
            foreach (var result in results)
            {
                Console.WriteLine($"Назва файлу: {result.FileName}");
                Console.WriteLine($"Шлях до файлу: {result.FilePath}");
                Console.WriteLine($"Кількість входжень слова: {result.Count}");
                Console.WriteLine(new string('-', 40));
            }
        }
    }

    class SearchResult
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public int Count { get; set; }
    }

    static async Task<List<SearchResult>> SearchWordInDirectoryAsync(string directoryPath, string word)
    {
        var results = new List<SearchResult>();

        string[] files = Directory.GetFiles(directoryPath, "*.*", SearchOption.AllDirectories);

        foreach (var file in files)
        {
            int count = await CountWordInFileAsync(file, word);
            if (count > 0)
            {
                results.Add(new SearchResult
                {
                    FileName = Path.GetFileName(file),
                    FilePath = Path.GetFullPath(file),
                    Count = count
                });
            }
        }

        return results;
    }

    static async Task<int> CountWordInFileAsync(string filePath, string word)
    {
        int occurrences = 0;

        try
        {
            using (var reader = new StreamReader(filePath))
            {
                string line;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    occurrences += CountOccurrences(line, word);
                }
            }
        }
        catch (Exception ex)
        {
            
            Console.WriteLine($"Помилка читання файлу {filePath}: {ex.Message}");
        }

        return occurrences;
    }

    static int CountOccurrences(string text, string word)
    {
        int count = 0;
        int index = 0;

        while ((index = text.IndexOf(word, index, StringComparison.OrdinalIgnoreCase)) != -1)
        {
            count++;
            index += word.Length;
        }

        return count;
    }
}
