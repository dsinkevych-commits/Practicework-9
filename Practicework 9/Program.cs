using System;

namespace LambdaTasksAllInOne
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ЛЯМБДА-ВИРАЗИ. МЕНЮ ===");
                Console.WriteLine("1 - Одиничні лямбди: F(x)");
                Console.WriteLine("2 - Func: сума трьох чисел");
                Console.WriteLine("3 - Predicate: ділиться на 3");
                Console.WriteLine("4 - Блоковий лямбда-вираз: пошук слова в тексті");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Task1_Fx();
                        break;
                    case "2":
                        Task2_SumThree();
                        break;
                    case "3":
                        Task3_DivisibleBy3();
                        break;
                    case "4":
                        Task4_WordSearch();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір. Натисніть будь-яку клавішу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // 1. Одиничні лямбда-вирази: F(x)
        // F(x) = sin(2x),  x > 0
        // F(x) = 1 - 2*sin(2x),  x <= 0
        static void Task1_Fx()
        {
            Console.Clear();
            Console.WriteLine("Задача 1. Одиничні лямбда-вирази: F(x)");
            Console.WriteLine("F(x) = sin(2x), якщо x > 0");
            Console.WriteLine("F(x) = 1 - 2*sin(2x), якщо x <= 0");
            Console.WriteLine();

            Console.Write("Введіть x: ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Потрібно було ввести число.");
                Pause();
                return;
            }

            if (!double.TryParse(input, out double x))
            {
                Console.WriteLine("Помилка: введене значення не є числом.");
                Pause();
                return;
            }

            // Дві одиничні лямбди
            Func<double, double> positiveF = t => Math.Sin(2 * t);
            Func<double, double> nonPosF = t => 1 - 2 * Math.Sin(2 * t);

            double result = (x > 0) ? positiveF(x) : nonPosF(x);

            Console.WriteLine($"F({x}) = {result}");
            Pause();
        }

        // 2. Одиничний лямбда-вираз у Func: сума трьох чисел
        static void Task2_SumThree()
        {
            Console.Clear();
            Console.WriteLine("Задача 2. Func-лямбда: сума трьох чисел");
            Console.WriteLine();

            Console.Write("Введіть перше число: ");
            string s1 = Console.ReadLine();
            Console.Write("Введіть друге число: ");
            string s2 = Console.ReadLine();
            Console.Write("Введіть третє число: ");
            string s3 = Console.ReadLine();

            if (!double.TryParse(s1, out double a) ||
                !double.TryParse(s2, out double b) ||
                !double.TryParse(s3, out double c))
            {
                Console.WriteLine("Помилка: потрібно було ввести числа.");
                Pause();
                return;
            }

            // Func з 3 аргументами і результатом (4-й generic-параметр)
            Func<double, double, double, double> sum =
                (x, y, z) => x + y + z;

            double res = sum(a, b, c);
            Console.WriteLine($"Сума {a}, {b}, {c} = {res}");

            Pause();
        }

        // 3. Predicate: перевірка, чи ділиться число на 3
        static void Task3_DivisibleBy3()
        {
            Console.Clear();
            Console.WriteLine("Задача 3. Predicate-лямбда: чи ділиться число на 3");
            Console.WriteLine();

            Console.Write("Введіть ціле число: ");
            string s = Console.ReadLine();

            if (!int.TryParse(s, out int n))
            {
                Console.WriteLine("Помилка: потрібно було ввести ціле число.");
                Pause();
                return;
            }

            Predicate<int> isDivBy3 = x => x % 3 == 0;

            bool result = isDivBy3(n);

            if (result)
                Console.WriteLine($"{n} ділиться на 3 без остачі.");
            else
                Console.WriteLine($"{n} НЕ ділиться на 3 без остачі.");

            Pause();
        }

        // 4. Блоковий лямбда-вираз: пошук слова у тексті
        static void Task4_WordSearch()
        {
            Console.Clear();
            Console.WriteLine("Задача 4. Блоковий лямбда-вираз: пошук слова в тексті");
            Console.WriteLine();

            Console.Write("Введіть слово для пошуку: ");
            string word = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(word))
            {
                Console.WriteLine("Потрібно було ввести слово.");
                Pause();
                return;
            }

            // Блоковий лямбда-вираз: слово параметром, текст всередині
            Func<string, bool> containsWord = w =>
            {
                string text = "Це простий приклад тексту, " +
                              "у якому ми шукаємо певне слово.";

                // Нормалізуємо до нижнього регістру і розбиваємо на слова
                string lowerText = text.ToLower();
                string lowerW = w.ToLower();

                string[] words = lowerText.Split(
                    new[] { ' ', ',', '.', '!', '?', ';', ':' },
                    StringSplitOptions.RemoveEmptyEntries
                );

                foreach (var wordInText in words)
                {
                    if (wordInText == lowerW)
                        return true;
                }

                return false;
            };

            bool found = containsWord(word);

            Console.WriteLine();
            Console.WriteLine(found
                ? $"Слово \"{word}\" знайдено в тексті."
                : $"Слово \"{word}\" НЕ знайдено в тексті.");

            Pause();
        }

        // Допоміжний метод
        static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Натисніть будь-яку клавішу, щоб повернутися до меню...");
            Console.ReadKey();
        }
    }
}

