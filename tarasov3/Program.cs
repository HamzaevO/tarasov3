using System;
using System.Diagnostics;

namespace LabWork3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("=== ГЛАВНОЕ МЕНЮ ===");
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Выход");
                Console.Write("\nВыберите пункт меню: ");

                int choice = ReadInt();

                switch (choice)
                {
                    case 1:
                        PlayGuessGameMenu();
                        break;
                    case 2:
                        ShowAuthorInfo();
                        break;
                    case 3:
                        SortArrayMenu();
                        break;
                    case 4:
                        exit = ConfirmExit();
                        break;
                    default:
                        Console.WriteLine("Неверный пункт меню! Нажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void PlayGuessGameMenu()
        {
            double a, b, f1, f2, f3;

            Console.WriteLine("Введите два числа");

            Console.WriteLine("Введите первое число");
            while (double.TryParse(Console.ReadLine(), out a) == false)
            {
                Console.WriteLine("Ошибка! Вы ввели буквы. Пожалуйста, введите число:");
            }

            Console.WriteLine("Введите второе число");
            while (double.TryParse(Console.ReadLine(), out b) == false)
            {
                Console.WriteLine("Ошибка! Вы ввели буквы. Пожалуйста, введите число:");
            }

            f1 = Math.Sin((Math.Pow(a, 3) + Math.Pow(b, 5)) / (2 * Math.PI));

            double cosValue = Math.Cos(a + b);

            f2 = Math.Sign(cosValue) * Math.Pow(Math.Abs(cosValue), 1.0 / 3.0);
            f3 = f1 + f2;

            bool miniGameLogic = true;
            int popitki = 3;
            while (miniGameLogic)
            {
                Console.Write("Попробуйте угадать ответ (до 2-х знаков после запятой): ");
                bool check;
                double answer;
                check = double.TryParse(Console.ReadLine(), out answer);

                if (check && popitki > 0)
                {
                    if (Math.Round(answer, 2) == Math.Round(f3, 2))
                    {
                        Console.WriteLine("Вы угадали!!!!!!!!!!!!!!!!!");
                        miniGameLogic = false;
                    }
                    else
                    {
                        Console.WriteLine("Попробуйте ещё раз :( ");
                        --popitki;
                        Console.WriteLine($"У вас осталось {popitki}");
                    }
                }
                else if (check && popitki <= 0)
                {
                    Console.WriteLine("Попытки кончились, сорянчик");
                    miniGameLogic = false;
                }
                else
                {
                    Console.WriteLine("Введённый ответ не число :(");
                }
            }

            Console.WriteLine($"Правильный ответ: {Math.Round(f3, 2)}");
        }

        static void ShowAuthorInfo()
        {
            Console.WriteLine("--- Об авторе ---");
            Console.WriteLine("ФИО: Хамзаев Озодбек Хабибжонович");
            Console.WriteLine("Группа: ИВТ 6101-090301D");
            Console.WriteLine(@"
      /\___ /\
     (  = ^-^= ) < (Ня!)
     /        \

    |          |
   (___) - _ - (___)
");
            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        static void SortArrayMenu()
        {
            Console.WriteLine("--- Сортировка массивов (Гномья vs Шелла) ---");

            int size = ReadArrayLength();

            int[] originalArray = CreateAndFillArray(size);
            int[] arrayForGnome = CloneArray(originalArray);
            int[] arrayForShell = CloneArray(originalArray);

            Console.WriteLine("\nИсходный массив:");
            PrintArray(originalArray);

            Stopwatch swGnome = Stopwatch.StartNew();
            int[] sortedGnome = GnomeSort(arrayForGnome);
            swGnome.Stop();

            Stopwatch swShell = Stopwatch.StartNew();
            int[] sortedShell = ShellSort(arrayForShell);
            swShell.Stop();

            Console.WriteLine("\n--- Массив после Гномьей сортировки ---");
            PrintArray(sortedGnome);
            Console.WriteLine($"Время работы Гномьей сортировки: {swGnome.Elapsed.TotalMilliseconds:F4} мс ({swGnome.ElapsedTicks} тиков)");

            Console.WriteLine("\n--- Массив после Сортировки Шелла ---");
            PrintArray(sortedShell);
            Console.WriteLine($"Время работы Сортировки Шелла: {swShell.Elapsed.TotalMilliseconds:F4} мс ({swShell.ElapsedTicks} тиков)");

            Console.WriteLine("\n--- Сравнение времени ---");
            if (swGnome.ElapsedTicks < swShell.ElapsedTicks)
            {
                Console.WriteLine("Гномья сортировка оказалась быстрее.");
            }
            else if (swShell.ElapsedTicks < swGnome.ElapsedTicks)
            {
                Console.WriteLine("Сортировка Шелла оказалась быстрее.");
            }
            else
            {
                Console.WriteLine("Обе сортировки отработали за равное время.");
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        static bool ConfirmExit()
        {
            Console.Write("\nВы действительно хотите выйти из программы? (да/нет): ");
            string answer = Console.ReadLine()?.Trim().ToLower();
            return answer == "y" || answer == "yes" || answer == "да" || answer == "д";
        }

        static int ReadInt()
        {
            int number;
            while (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Ошибка ввода! Введите корректное целое число: ");
                Console.ResetColor();
            }
            return number;
        }

        static int ReadArrayLength()
        {
            int length;
            do
            {
                Console.Write("Введите размер массива (целое положительное число): ");
                length = ReadInt();

                if (length <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ошибка! Длина массива должна быть строго больше нуля.");
                    Console.ResetColor();
                }
            } while (length <= 0);

            return length;
        }

        static int[] CreateAndFillArray(int length)
        {
            int[] array = new int[length];
            Random rnd = new Random();

            for (int i = 0; i < length; i++)
            {
                array[i] = rnd.Next(-100, 101);
            }

            return array;
        }

        static int[] CloneArray(int[] source)
        {
            int[] clone = new int[source.Length];
            Array.Copy(source, clone, source.Length);
            return clone;
        }

        static void PrintArray(int[] array)
        {
            if (array.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10.");
            }
            else
            {
                Console.WriteLine(string.Join(" ", array));
            }
        }

        static int[] GnomeSort(int[] array)
        {
            int index = 0;

            while (index < array.Length)
            {
                if (index == 0 || array[index] >= array[index - 1])
                {
                    index++;
                }
                else
                {
                    int temp = array[index];
                    array[index] = array[index - 1];
                    array[index - 1] = temp;
                    index--;
                }
            }

            return array;
        }

        static int[] ShellSort(int[] array)
        {
            int n = array.Length;

            for (int step = n / 2; step > 0; step /= 2)
            {
                for (int i = step; i < n; i++)
                {
                    int temp = array[i];
                    int j;

                    for (j = i; j >= step && array[j - step] > temp; j -= step)
                    {
                        array[j] = array[j - step];
                    }

                    array[j] = temp;
                }
            }

            return array;
        }
    }
}