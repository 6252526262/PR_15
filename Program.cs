
//**************************************************************************************************************
//*практическая работа №15 варииант 8                                                                          *
//*Выполнил Тарасов Александр группа 2ИСПд                                                                     *
//*задание составить программу для создания массива в файле и поиска произведения элементов в нем кратных 5    *
//**************************************************************************************************************
using System;
using System.IO;

namespace Prakticheskaya15
{
    class Program
    {
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Ошибка: {ex.Message}");
            Console.ResetColor();
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.White;
        }

        static bool WriteToFile(string filepath, int count)
        {
            bool writeOk = false;
            try
            {
                if (string.IsNullOrWhiteSpace(filepath))
                    throw new IOException("Путь к файлу не может быть пустым.");

                if (count <= 0)
                    throw new FormatException("Количество чисел должно быть больше 0.");

                FileStream F1 = new FileStream(filepath, FileMode.Create); // создание файлового потока
                StreamWriter writer = new StreamWriter(F1); // создание переменной потока для записи в файл

                Random rnd = new Random();
                double number;
                for (int i = 0; i < count; i++)
                {
                    number = Math.Round(rnd.NextDouble() * (10.5 - (-10.5)) + (-10.5), 1);
                    writer.Write(number + " "); // запись числа в поток
                }
                writer.Close(); // ОБЯЗАТЕЛЬНО закрываем поток
                writeOk = true;
            }
            catch (IOException ioEx) // обработка исключений типа IOException
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ошибка открытия файла для записи. Проверьте месторасположение файла.\n{ioEx.Message}");
                Console.ForegroundColor = ConsoleColor.White;
            }
            catch (FormatException fEx)
            {
                HandleError(fEx);
            }
            catch (Exception ex)
            {
                HandleError(ex);
            }
            return writeOk;
        }

        static double[] ReadFromFile(string filepath, int count)
        {
            double[] array = null; // динамический массив для считывания данных из файла
            string tempStr;
            try
            {
                Array.Resize(ref array, count); // изменение размерности
                Console.WriteLine($"\nСодержимое файла {filepath}");
                Console.WriteLine();

                FileStream F2 = new FileStream(filepath, FileMode.Open); // создание файлового потока
                StreamReader reader = new StreamReader(F2); // создание переменной потока для чтения из файла
                while ((tempStr = reader.ReadLine()) != null) // пока не достигнут конец файла
                {
                    tempStr = tempStr.Trim(); // удаление пробелов в начале и в конце строки
                                              // разбиение строки на подстроки, убирание двойных пробелов (на всякий случай!)
                    string[] text = tempStr.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    for (int i = 0; i < Math.Min(text.Length, array.Length); i++)
                        array[i] = double.Parse(text[i]);
                }
                reader.Close(); // ОБЯЗАТЕЛЬНО закрываем поток
            }
            catch (IOException ioEx) // обработка исключений типа IOException
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ошибка открытия файла для чтения. Проверьте месторасположение файла.\n{ioEx.Message}");
                Console.ForegroundColor = ConsoleColor.White;
                return null;
            }
            catch (FormatException fEx)
            {
                HandleError(fEx);
                return null;
            }
            catch (Exception ex)
            {
                HandleError(ex);
                return null;
            }
            return array;
        }

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Blue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Title = "Практическая работа № 15";
            Console.Clear();

            string repeat = "да";
            while (repeat == "да" || repeat == "д")
            {
                string filepath = string.Empty; // путь размещения файла
                int count = 0;

                Console.WriteLine("Здравствуйте.\nУкажите путь сохранения файла,\n\tнапример: D:\\Documents\\2ИСП\\PR15.txt");
                filepath = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    Console.Write("Введите количество чисел: ");
                    count = Int32.Parse(Console.ReadLine());
                }
                catch (FormatException fEx)
                {
                    HandleError(fEx);
                    Console.Write("\nПовторить выполнение программы? (да/нет): ");
                    repeat = Console.ReadLine().ToLower();
                    Console.WriteLine();
                    continue;
                }

                // 1. Запись в файл
                bool writeOk = WriteToFile(filepath, count);
                if (!writeOk) // если проблема с записью в файл, то дальше не работаем с ним
                {
                    Console.Write("\nПовторить выполнение программы? (да/нет): ");
                    repeat = Console.ReadLine().ToLower();
                    Console.WriteLine();
                    continue;
                }

                // 2. Чтение из файла
                double[] array = ReadFromFile(filepath, count);
                if (array != null)
                {
                    double product = 1;
                    bool found = false;

                    for (int i = 0; i < array.Length; i++) // вывод массива на экран
                    {
                        Console.WriteLine($"{i + 1} элемент: {array[i]}");
                        if ((i + 1) % 2 != 0 && array[i] % 5 == 0)
                        {
                            product *= array[i];
                            found = true;
                        }
                    }

                    Console.WriteLine();
                    if (found)
                        Console.WriteLine($"Произведение элементов, кратных 5, с нечетными номерами: {Math.Round(product, 3)}");
                    else
                        Console.WriteLine("Элементов, кратных 5, с нечетными номерами в файле нет.");
                }

                Console.Write("\nПовторить выполнение программы? (да/нет): ");
                repeat = Console.ReadLine().ToLower();
                Console.WriteLine();
            }

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}