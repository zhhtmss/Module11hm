using System.Text;

namespace Module11hm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Task1();
            Task2();
            Task3();
            Task4();
            Task5();
        }

        static void Task1()
        {
            Console.WriteLine("=== TASK 1: GENERATE NUMBERS AND SAVE PRIMES/FIBONACCI ===");
            Random rand = new Random();
            List<int> numbers = new List<int>();
            List<int> primes = new List<int>();
            List<int> fibonacci = new List<int>();

            for (int i = 0; i < 100; i++)
            {
                numbers.Add(rand.Next(1, 1001));
            }
            foreach (int num in numbers)
            {
                if (isPrime(num)) primes.Add(num);
                if (isFibonacci(num)) fibonacci.Add(num);
            }
            File.WriteAllLines("primes.txt", primes.Select(n => n.ToString()));
            File.WriteAllLines("fibonacci.txt", fibonacci.Select(n => n.ToString()));

            Console.WriteLine("=== STATISTICS ===");
            Console.WriteLine($"Generated numbers: {numbers.Count}");
            Console.WriteLine($"Prime numbers found: {primes.Count}");
            Console.WriteLine($"Fibonacci numbers found: {fibonacci.Count}");
            Console.WriteLine($"Prime numbers: {string.Join(", ", primes)}");
            Console.WriteLine($"Fibonacci numbers: {string.Join(", ", fibonacci)}");
            Console.WriteLine();
        }
        static bool isPrime(int number)
        {
            if (number <= 1) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }
        static bool isFibonacci(int number)
        {
            int a = 0, b = 1;
            while (b < number)
            {
                int temp = b;
                b = a + b;
                a = temp;
            }
            return b == number || number == 0;
        }
        /*--------------------------------------------------------------*/
        static void Task2()
        {
            Console.WriteLine("=== TASK 2: FIND AND REPLACE WORDS IN FILE ===");
            Console.Write("Enter search word: ");
            string searchWord = Console.ReadLine();

            Console.Write("Enter replace word: ");
            string replaceWord = Console.ReadLine();

            Console.Write("Enter file path: ");
            string filePath = Console.ReadLine();
            if (!File.Exists(filePath))
            {
                Console.WriteLine("File not found.");
                return;
            }
            string content = File.ReadAllText(filePath);
            int originalOccurrences = CountOccurrences(content, searchWord);

            string newContent = content.Replace(searchWord, replaceWord);
            File.WriteAllText(filePath, newContent);

            Console.WriteLine("\n=== STATISTICS ===");
            Console.WriteLine($"Search word: '{searchWord}'");
            Console.WriteLine($"Replace word: '{replaceWord}'");
            Console.WriteLine($"Replacements made: {originalOccurrences}");
            Console.WriteLine($"File successfully updated: {filePath}");
            Console.WriteLine();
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

        /*--------------------------------------------------------------*/
        static void Task3()
        {
            Console.WriteLine("=== TASK 3: TEXT MODERATOR ===");
            Console.Write("Enter path to text file: ");
            string textFilePath = Console.ReadLine();

            Console.Write("Enter path to moderation words file: ");
            string moderationFilePath = Console.ReadLine();
            if (!File.Exists(textFilePath) || !File.Exists(moderationFilePath))
            {
                Console.WriteLine("One or both files not found!");
                return;
            }
            string[] moderationWords = File.ReadAllLines(moderationFilePath)
                                          .SelectMany(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                                          .Where(word => !string.IsNullOrWhiteSpace(word))
                                          .ToArray();
            string text = File.ReadAllText(textFilePath);
            string originalText = text;
            int totalReplacements = 0;
            foreach (string word in moderationWords)
            {
                string stars = new string('*', word.Length);
                int count = 0;
                text = ReplaceWholeWord(text, word, stars, count);
                totalReplacements += count;
            }
            string outputPath = Path.Combine(Path.GetDirectoryName(textFilePath),Path.GetFileName(textFilePath));
            File.WriteAllText(outputPath, text);
            Console.WriteLine("\n=== MODERATION STATISTICS ===");
            Console.WriteLine($"Moderation words: {string.Join(", ", moderationWords)}");
            Console.WriteLine($"Total replacements: {totalReplacements}");
            Console.WriteLine($"Original file: {textFilePath}");
            Console.WriteLine($"Moderated file: {outputPath}");
            Console.WriteLine("\nPreview:");
            Console.WriteLine("BEFORE: " + (originalText.Length > 50 ? originalText.Substring(0, 50) + "..." : originalText));
            Console.WriteLine("AFTER:  " + (text.Length > 50 ? text.Substring(0, 50) + "..." : text));
        }
        static string ReplaceWholeWord(string text, string word, string replacement, int count)
        {
            int index = 0;
            while ((index = text.IndexOf(word, index, StringComparison.OrdinalIgnoreCase)) != -1)
            {
                if (IsWholeWord(text, index, word.Length))
                {
                    text = text.Remove(index, word.Length).Insert(index, replacement);
                    count++;
                    index += replacement.Length;
                }
                else
                {
                    index += word.Length;
                }
            }
            return text;
        }
        static bool IsWholeWord(string text, int index, int length)
        {
            if (index > 0 && char.IsLetterOrDigit(text[index - 1]))
                return false;

            if (index + length < text.Length && char.IsLetterOrDigit(text[index + length]))
                return false;

            return true;
        }

        /*--------------------------------------------------------------*/
        static void Task4()
        {
            Console.WriteLine("=== TASK 4: REVERSE FILE CONTENT ===");
            Console.Write("Enter file path: ");
            string filePath = Console.ReadLine();
            if (!File.Exists(filePath))
            {
                Console.WriteLine("File not found.");
                return;
            }
            string[] lines = File.ReadAllLines(filePath);
            Array.Reverse(lines);
            string reversedContent = string.Join(Environment.NewLine, lines);
            string newFilePath = Path.Combine(Path.GetDirectoryName(filePath), "reversed_" + Path.GetFileName(filePath));
            File.WriteAllText(newFilePath, reversedContent);
            Console.WriteLine("\n=== STATISTICS ===");
            Console.WriteLine($"Original file: {filePath}");
            Console.WriteLine($"New file: {newFilePath}");
            Console.WriteLine($"Line count: {lines.Length}");
            Console.WriteLine($"File size: {new FileInfo(newFilePath).Length} bytes");
            Console.WriteLine();
        }

        static void Task5()
        {
            Console.WriteLine("=== TASK 5: ANALYZE NUMBER FILE AND CREATE CATEGORIES ===");
            Console.Write("Enter path to numbers file: ");
            string filePath = Console.ReadLine();
            if (!File.Exists(filePath))
            {
                Console.WriteLine("File not found.");
                return;
            }
            List<int> numbers = new List<int>();
            try
            {
                numbers = File.ReadAllLines(filePath)
                             .Where(line => !string.IsNullOrWhiteSpace(line))
                             .Select(line => int.Parse(line.Trim()))
                             .ToList();
            }
            catch (FormatException)
            {
                Console.WriteLine("The file contains invalid number formats.");
                return;
            }
            List<int> positiveNumbers = numbers.Where(n => n > 0).ToList();
            List<int> negativeNumbers = numbers.Where(n => n < 0).ToList();
            List<int> twoDigitNumbers = numbers.Where(n => (n >= 10 && n <= 99) || (n <= -10 && n >= -99)).ToList();
            List<int> fiveDigitNumbers = numbers.Where(n => (n >= 10000 && n <= 99999) || (n <= -10000 && n >= -99999)).ToList();
            WriteNumbersToFile("positive_numbers.txt", positiveNumbers);
            WriteNumbersToFile("negative_numbers.txt", negativeNumbers);
            WriteNumbersToFile("two_digit_numbers.txt", twoDigitNumbers);
            WriteNumbersToFile("five_digit_numbers.txt", fiveDigitNumbers);

            Console.WriteLine("\n=== FILE ANALYSIS STATISTICS ===");
            Console.WriteLine($"Total numbers: {numbers.Count}");
            Console.WriteLine($"Positive numbers: {positiveNumbers.Count}");
            Console.WriteLine($"Negative numbers: {negativeNumbers.Count}");
            Console.WriteLine($"Two-digit numbers: {twoDigitNumbers.Count}");
            Console.WriteLine($"Five-digit numbers: {fiveDigitNumbers.Count}");

            Console.WriteLine($"\nNumber range: from {numbers.Min()} to {numbers.Max()}");
            Console.WriteLine($"Average value: {numbers.Average()}");
            Console.WriteLine();
        }
        static void WriteNumbersToFile(string filename, List<int> numbers)
        {
            if (numbers.Any())
            {
                File.WriteAllLines(filename, numbers.Select(n => n.ToString()));
            }
            else
            {
                File.WriteAllText(filename, "No numbers found");
            }
        }
    }
}
