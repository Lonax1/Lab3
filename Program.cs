namespace OsnoviLaboratory
{
    using System.Diagnostics;
    internal class Program
    {
        static void Main()
        {

            bool programLife = true;

            while (programLife)
            {
                MenuOutput();
                int choice = MenuInputLogic();
                switch (choice)
                {
                    case 1:
                        double x = GameInputCorrectly();
                        double answer = Answer(x);
                        GuessTheAnswer(answer);
                        Console.WriteLine("Нажмите любую клавишу для возвращения в меню, учтите, что весь верхний текст сотрётся");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 2:
                        Information();
                        break;
                    case 3:
                        int quantity = QuantityInput();
                        int[] array = ValueGeneration(quantity);
                        Contrast(array);
                        break;
                    case 4:
                        programLife = Exit(programLife);
                        break;
                }
            }
        }

        public static int QuantityInput()
        {

            bool quantityLogic;
            bool quantityWhile = true;
            int quantity = 0;

            while (quantityWhile)
            {
                Console.Write("Введите количество элементов в массиве: ");
                quantityLogic = int.TryParse(Console.ReadLine(), out quantity);

                if (!quantityLogic)
                {
                    Console.WriteLine("Ошибка. Неверный тип данных");
                }

                else if (quantity == 0)
                {
                    Console.WriteLine("Ошибка. В массиве должен быть хотя бы один элемент");
                }

                else
                {
                    quantityWhile = false;
                }
            }
            Console.WriteLine();
            return quantity;
        }
        public static int[] ValueGeneration(int quantity)
        {
            Random rnd = new Random();
            Console.WriteLine("Значения ячеек подберутся автоматически от 1 до 100");
            Console.WriteLine();
            int[] array = new int[quantity];
            for (int i = 0; i < quantity; i++)
            {
                array[i] = rnd.Next(1, 101);
            }

            if (quantity > 10)
            {
                Console.WriteLine("Так как количество ячеек массива больше 10, то выводится он не будет");
            }

            else
            {
                Console.WriteLine("Массив заполнился следующим образом:");
                for (int i = 0; i < quantity; i++)
                {
                    Console.Write($"{array[i]} ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
            return array;
        }
        public static int[] ShellSorting(int[] array)
        {
            int[] sortArray = array;

            int n = sortArray.Length;

            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = sortArray[i];
                    int j = i;

                    while (j >= gap && sortArray[j - gap] > temp)
                    {
                        sortArray[j] = sortArray[j - gap];
                        j -= gap;
                    }
                    sortArray[j] = temp;
                }
            }
            return sortArray;
        }
        public static int[] InsertSorting(int[] array)
        {
            int n = array.Length;

            int[] insertArray = array;

            for (int i = 1; i < n; i++)
            {
                int temp = insertArray[i];
                int j = i - 1;

                while (j >= 0 && insertArray[j] > temp)
                {
                    insertArray[j + 1] = insertArray[j];
                    j--;
                }
                insertArray[j + 1] = temp;
            }
            return insertArray;
        }
        public static void Contrast(int[] array)
        {
            int[] shellArray = ArrayCopy(array);
            int[] insertArray = ArrayCopy(array);

            Stopwatch sw = Stopwatch.StartNew();
            ShellSorting(shellArray);
            sw.Stop();
            double firstTime = sw.Elapsed.TotalMilliseconds;

            sw.Restart();
            InsertSorting(insertArray);
            sw.Stop();
            double secondTime = sw.Elapsed.TotalMilliseconds;

            if (array.Length < 11)
            {
                Console.WriteLine("Метод сортировки Шелла:");
                ArrayOutput(shellArray);
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("Метод сортировки Вставками:");
                ArrayOutput(insertArray);
                Console.WriteLine();
                Console.WriteLine();
            }

            Console.WriteLine($"Время выполнения сортировки Шелла: {firstTime:F2} мс");
            Console.WriteLine($"Время выполнения сортировки вставками: {secondTime:F2} мс");
            Console.WriteLine();

            if (firstTime < secondTime)
            {
                Console.WriteLine("Метод сортировки Шелла оказался быстрее");
            }
            else if (secondTime < firstTime)
            {
                Console.WriteLine("Метод сортировки вставками оказался быстрее");
            }
            else
            {
                Console.WriteLine("Одинаковое время выполнения");
            }
            Console.WriteLine();
            Console.WriteLine("Нажмите на любую кнопку, чтобы вернуть в меню. Учтите, что весь текст выше сотрётся");
            Console.ReadKey();
            Console.Clear();
        }
        public static void Information()
        {
            Console.WriteLine();
            Console.WriteLine("ФИО - Носов Дмитрий Михайлович");
            Console.WriteLine("Направление - ИВТ");
            Console.WriteLine("Курс - 1");
            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для возвращения в меню, учтите, что весь верхний текст сотрётся");
            Console.ReadKey();
            Console.Clear();
        }
        public static double GameInputCorrectly()
        {
            double x = 0;
            bool inputLogic;
            bool check = true;
            while (check)
            {
                Console.Write("Введите значение x: ");
                inputLogic = double.TryParse(Console.ReadLine(), out x);
                if (!inputLogic)
                {
                    Console.WriteLine("Ошибка. Неверный тип данных для ввода");
                }
                else if (x == 0)
                {
                    Console.WriteLine("Ошибка. Деление на ноль!");
                }
                else
                {
                    check = false;
                }
            }
            return x;
        }
        public static double Answer(double x)
        {
            double answer = 0;
            answer = Math.Pow(x, 3) + Math.Pow(x, 2) + (4 / x);
            answer = Math.Round(answer, 2);
            return answer;
        }
        public static void GuessTheAnswer(double answer)
        {
            double guess = 0;
            int attemps = 3;
            bool guessLogic;
            bool guessWhile = true;

            Console.WriteLine();
            Console.WriteLine("А теперь попробуйте отгадать ответ");
            while (guessWhile)
            {
                if (attemps <= 0)
                {
                    Console.WriteLine();
                    Console.WriteLine($"Попытки кончились, увы. Правильным ответом было: {answer}");
                    guessWhile = false;
                }
                else
                {
                    Console.Write("Введите предполагаемый ответ: ");
                    guessLogic = double.TryParse(Console.ReadLine(), out guess);
                    if (!guessLogic)
                    {
                        Console.WriteLine("Ошибка. Неверный тип данных для ответа");
                    }

                    else if (guess != answer)
                    {
                        attemps--;
                        Console.WriteLine();
                        Console.WriteLine("Не угадали, попробуйте ещё раз");
                        Console.WriteLine($"Количество оставшихся попыток: {attemps}");
                    }

                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine($"Угадали! Ответ и правда был {answer}");
                        guessWhile = false;
                    }

                }
            }
        }
        public static void MenuOutput()
        {
            Console.WriteLine("1 - Отгадай ответ");
            Console.WriteLine("2 - Об авторе");
            Console.WriteLine("3 - Сортировка массива");
            Console.WriteLine("4 - Выход");
        }
        public static int MenuInputLogic()
        {
            int choice = 0;
            bool choiceLogic;
            bool check = true;
            while (check)
            {
                Console.Write("Введите пункт из меню: ");
                choiceLogic = int.TryParse(Console.ReadLine(), out choice);
                if (!choiceLogic)
                {
                    Console.WriteLine();
                    Console.WriteLine("Ошибка. Неверный тип данных, возможно вы ввели значение с плавающей точкой");
                }
                else if (choice > 4 || choice < 1)
                {
                    Console.WriteLine();
                    Console.WriteLine("Ошибка. Такого пункта в меню нет");
                }
                else
                {
                    check = false;
                }
            }
            return choice;
        }
        public static int[] ArrayCopy(int[] array)
        {
            int[] arraySort = new int[array.Length];
            for (int i = 0; i < array.Length; i++)
            {
                arraySort[i] = array[i];
            }
            return arraySort;
        }
        public static void ArrayOutput(int[] array)
        {
            Console.Write("Как выглядит массив: ");
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write($"{array[i]} ");
            }
        }
        public static bool Exit(bool a)
        {
            string input;
            bool inputWhile = true;

            Console.WriteLine("Вы уверены, что хотите выйти?");
            Console.WriteLine("д/н");
            while (inputWhile)
            {
                Console.Write("Выбор: ");
                input = Console.ReadLine();
                if (input.ToLower() == "д" || input.ToLower() == "да")
                {
                    return false;
                }
                else if (input.ToLower() == "н" || input.ToLower() == "нет")
                {
                    Console.Clear();
                    return true;
                }
                else
                {
                    Console.WriteLine("Ошибка. Неизвестная команда");
                }
            }
            return false;
        }
    }
}