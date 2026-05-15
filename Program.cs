using System;

namespace Practica3
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== ПРАКТИЧЕСКАЯ РАБОТА а3: ОПЕРАЦИИ В КЛАССЕ ===\n");
                Console.WriteLine("1. Вариант 1 – Абитуриент (сравнение, проходной балл)");
                Console.WriteLine("2. Вариант 2 – Вклад + Кредит (проценты и вычитание)");
                Console.WriteLine("3. Дополнительно – Матрица (все операции)");
                Console.WriteLine("4. Выход");
                Console.Write("\nВыберите пункт: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": RunVariant1(); break;
                    case "2": RunVariant2(); break;
                    case "3": RunMatrixDemo(); break;
                    case "4": exit = true; break;
                    default:
                        Console.WriteLine("Неверный ввод. Нажмите любую клавишу...");
                        Console.ReadKey(); break;
                }
            }
        }

        // Демонстрация варианта 1
        static void RunVariant1()
        {
            Console.Clear();
            Console.WriteLine("--- ВАРИАНТ 1: АБИТУРИЕНТЫ ---\n");

            try
            {
                // Создаём трёх абитуриентов
                Applicant a1 = CreateApplicant(1);
                Applicant a2 = CreateApplicant(2);
                Applicant a3 = CreateApplicant(3);

                // Вывод информации
                Console.WriteLine("\nИнформация об абитуриентах:");
                Console.WriteLine(a1);
                Console.WriteLine(a2);
                Console.WriteLine(a3);

                // Сравнение через перегруженные операторы
                Console.WriteLine("\nСравнение абитуриентов (>, <):");
                Console.WriteLine($"{a1.FullName} > {a2.FullName} : {a1 > a2}");
                Console.WriteLine($"{a1.FullName} < {a2.FullName} : {a1 < a2}");
                Console.WriteLine($"{a2.FullName} > {a3.FullName} : {a2 > a3}");

                // Проверка проходного балла через статический класс Admission
                Console.WriteLine("\nПроверка соответствия проходному баллу (4.5):");
                Console.WriteLine($"{a1.FullName}: {Admission.IsPassing(a1)}");
                Console.WriteLine($"{a2.FullName}: {Admission.IsPassing(a2)}");
                Console.WriteLine($"{a3.FullName}: {Admission.IsPassing(a3)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата...");
            Console.ReadKey();
        }

        // Вспомогательный метод для ввода данных абитуриента
        static Applicant CreateApplicant(int num)
        {
            Console.WriteLine($"Введите данные абитуриента №{num}:");
            Console.Write("ФИО: ");
            string fio = Console.ReadLine();
            Console.Write("Средний балл аттестата: ");
            double avg = double.Parse(Console.ReadLine());
            Console.Write("Баллы за личные достижения: ");
            int achievements = int.Parse(Console.ReadLine());
            Console.Write("Дата подачи документов (дд.мм.гггг): ");
            DateTime date = DateTime.Parse(Console.ReadLine());
            return new Applicant(fio, avg, achievements, date);
        }

        // Демонстрация варианта 2
        static void RunVariant2()
        {
            Console.Clear();
            Console.WriteLine("--- ВАРИАНТ 2: ВКЛАД И КРЕДИТ ---\n");

            try
            {
                // Вклад
                Console.WriteLine("=== ВКЛАД ===");
                Console.Write("ФИО вкладчика: ");
                string nameDep = Console.ReadLine();
                Console.Write("Сумма вклада (руб): ");
                decimal amount = decimal.Parse(Console.ReadLine());
                Deposit deposit = new Deposit(nameDep, amount);

                // Начисляем проценты через оператор ++
                Console.WriteLine($"\nИсходный вклад: {deposit}");
                deposit++;
                Console.WriteLine($"После начисления процентов (++): {deposit}");
                deposit++;
                Console.WriteLine($"Ещё раз (++): {deposit}");

                // Статический метод получения процентной ставки
                Console.WriteLine($"\nТекущая процентная ставка по вкладам: {Deposit.GetInterestRate():F2}%");

                // Кредит
                Console.WriteLine("\n=== КРЕДИТ ===");
                Console.Write("ФИО заёмщика: ");
                string nameCredit = Console.ReadLine();
                Console.Write("Сумма кредита (руб): ");
                decimal creditAmount = decimal.Parse(Console.ReadLine());
                Credit credit = new Credit(nameCredit, creditAmount);

                Console.Write("Введите сумму платежа для вычитания: ");
                decimal payment = decimal.Parse(Console.ReadLine());

                // Вычитание через оператор -
                credit = credit - payment;
                Console.WriteLine($"После платежа: {credit}");

                Console.WriteLine($"\nПроцентная ставка по кредитам: {Credit.GetInterestRate():F2}%");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата...");
            Console.ReadKey();
        }

        // Демонстрация работы с матрицей
        static void RunMatrixDemo()
        {
            Console.Clear();
            Console.WriteLine("--- ДОПОЛНИТЕЛЬНО: МАТРИЦА (ВСЕ ОПЕРАЦИИ) ---\n");

            try
            {
                // Создаём матрицы
                Console.WriteLine("Создание матрицы A (2x2):");
                Matrix A = Matrix.InputMatrix("A");
                Console.WriteLine("\nСоздание матрицы B (2x2):");
                Matrix B = Matrix.InputMatrix("B");

                Console.WriteLine("\n--- ВЫВОД МАТРИЦ ---");
                Console.WriteLine("A:\n" + A);
                Console.WriteLine("B:\n" + B);

                // Сложение матриц
                Matrix sumAB = A + B;
                Console.WriteLine("A + B =\n" + sumAB);

                // Вычитание матриц
                Matrix diffAB = A - B;
                Console.WriteLine("A - B =\n" + diffAB);

                // Умножение матриц
                if (A.Cols == B.Rows)
                {
                    Matrix mulAB = A * B;
                    Console.WriteLine("A * B =\n" + mulAB);
                }
                else
                {
                    Console.WriteLine("Умножение A * B невозможно: число столбцов A не равно числу строк B.");
                }

                // Операции с числом
                Console.Write("\nВведите число для операций с матрицей A: ");
                double scalar = double.Parse(Console.ReadLine());

                Matrix sumA = A + scalar;
                Console.WriteLine($"A + {scalar} =\n{sumA}");

                Matrix diffA = A - scalar;
                Console.WriteLine($"A - {scalar} =\n{diffA}");

                Matrix mulA = A * scalar;
                Console.WriteLine($"A * {scalar} =\n{mulA}");

                // Сравнение матриц (по сумме элементов)
                Console.WriteLine($"\nСравнение A > B : {A > B} (по сумме элементов)");
                Console.WriteLine($"Сравнение A < B : {A < B}");

                // Демонстрация индексатора
                Console.WriteLine("\nЭлемент A[0,0] = " + A[0, 0]);
                A[0, 0] = 999;
                Console.WriteLine("После изменения A[0,0] = 999:\n" + A);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата...");
            Console.ReadKey();
        }
    }
}
