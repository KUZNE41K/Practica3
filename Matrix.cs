using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Practica3
{
    // Класс «Матрица» на основе двумерного массива double.
    // Реализованы: индексатор, сложение/вычитание/умножение (матрица+матрица, матрица+число и т.д.),
    // сравнение > и < (по сумме всех элементов), ToString.
    public class Matrix
    {
        private double[,] data;  // прямоугольная матрица (не зубчатая)
        private int rows;
        private int cols;

        // Конструктор: создаёт матрицу заданного размера, заполненную нулями
        public Matrix(int rows, int cols)
        {
            if (rows <= 0 || cols <= 0)
                throw new ArgumentException("Размеры матрицы должны быть положительными.");
            this.rows = rows;
            this.cols = cols;
            data = new double[rows, cols];
        }

        // Конструктор копирования (для удобства)
        public Matrix(Matrix other)
        {
            this.rows = other.rows;
            this.cols = other.cols;
            data = new double[rows, cols];
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    data[i, j] = other[i, j];
        }

        // Свойства для доступа к размерностям (только чтение)
        public int Rows => rows;
        public int Cols => cols;

        // Индексатор – позволяет обращаться к элементам как m[i, j]
        public double this[int i, int j]
        {
            get
            {
                if (i < 0 || i >= rows || j < 0 || j >= cols)
                    throw new IndexOutOfRangeException("Индекс вне границ матрицы.");
                return data[i, j];
            }
            set
            {
                if (i < 0 || i >= rows || j < 0 || j >= cols)
                    throw new IndexOutOfRangeException("Индекс вне границ матрицы.");
                data[i, j] = value;
            }
        }

        // Метод для ввода матрицы с клавиатуры (статический)
        public static Matrix InputMatrix(string name)
        {
            Console.Write($"Введите количество строк матрицы {name}: ");
            int r = int.Parse(Console.ReadLine());
            Console.Write($"Введите количество столбцов матрицы {name}: ");
            int c = int.Parse(Console.ReadLine());
            Matrix m = new Matrix(r, c);
            Console.WriteLine($"Введите элементы матрицы {name} построчно (через пробел):");
            for (int i = 0; i < r; i++)
            {
                string[] parts = Console.ReadLine().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != c)
                    throw new Exception($"Некорректное количество элементов в строке {i + 1}. Ожидалось {c}.");
                for (int j = 0; j < c; j++)
                {
                    m[i, j] = double.Parse(parts[j]);
                }
            }
            return m;
        }

        // Вспомогательный метод: сумма всех элементов матрицы (используется для сравнения)
        private double SumOfElements()
        {
            double sum = 0;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    sum += data[i, j];
            return sum;
        }

        // ----- ПЕРЕГРУЗКИ ОПЕРАТОРОВ -----

        // 1. Сложение матриц (A + B)
        public static Matrix operator +(Matrix a, Matrix b)
        {
            if (a.rows != b.rows || a.cols != b.cols)
                throw new ArgumentException("Для сложения размеры матриц должны совпадать.");
            Matrix result = new Matrix(a.rows, a.cols);
            for (int i = 0; i < a.rows; i++)
                for (int j = 0; j < a.cols; j++)
                    result[i, j] = a[i, j] + b[i, j];
            return result;
        }

        // 2. Сложение матрицы с числом (A + scalar)
        public static Matrix operator +(Matrix a, double scalar)
        {
            Matrix result = new Matrix(a.rows, a.cols);
            for (int i = 0; i < a.rows; i++)
                for (int j = 0; j < a.cols; j++)
                    result[i, j] = a[i, j] + scalar;
            return result;
        }

        // 3. Сложение числа с матрицей (scalar + A) – через перегрузку с другим порядком
        public static Matrix operator +(double scalar, Matrix a)
        {
            return a + scalar; // используем уже определённый оператор
        }

        // 4. Вычитание матриц (A - B)
        public static Matrix operator -(Matrix a, Matrix b)
        {
            if (a.rows != b.rows || a.cols != b.cols)
                throw new ArgumentException("Для вычитания размеры матриц должны совпадать.");
            Matrix result = new Matrix(a.rows, a.cols);
            for (int i = 0; i < a.rows; i++)
                for (int j = 0; j < a.cols; j++)
                    result[i, j] = a[i, j] - b[i, j];
            return result;
        }

        // 5. Вычитание числа из матрицы (A - scalar)
        public static Matrix operator -(Matrix a, double scalar)
        {
            Matrix result = new Matrix(a.rows, a.cols);
            for (int i = 0; i < a.rows; i++)
                for (int j = 0; j < a.cols; j++)
                    result[i, j] = a[i, j] - scalar;
            return result;
        }

        // 6. Вычитание матрицы из числа (scalar - A) – дополнительно для полноты
        public static Matrix operator -(double scalar, Matrix a)
        {
            Matrix result = new Matrix(a.rows, a.cols);
            for (int i = 0; i < a.rows; i++)
                for (int j = 0; j < a.cols; j++)
                    result[i, j] = scalar - a[i, j];
            return result;
        }

        // 7. Умножение матриц (A * B)
        public static Matrix operator *(Matrix a, Matrix b)
        {
            if (a.cols != b.rows)
                throw new ArgumentException("Число столбцов первой матрицы должно равняться числу строк второй.");
            Matrix result = new Matrix(a.rows, b.cols);
            for (int i = 0; i < a.rows; i++)
                for (int j = 0; j < b.cols; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < a.cols; k++)
                        sum += a[i, k] * b[k, j];
                    result[i, j] = sum;
                }
            return result;
        }

        // 8. Умножение матрицы на число (A * scalar)
        public static Matrix operator *(Matrix a, double scalar)
        {
            Matrix result = new Matrix(a.rows, a.cols);
            for (int i = 0; i < a.rows; i++)
                for (int j = 0; j < a.cols; j++)
                    result[i, j] = a[i, j] * scalar;
            return result;
        }

        // 9. Умножение числа на матрицу (scalar * A)
        public static Matrix operator *(double scalar, Matrix a)
        {
            return a * scalar;
        }

        // 10. Сравнение > (по сумме элементов)
        public static bool operator >(Matrix a, Matrix b)
        {
            return a.SumOfElements() > b.SumOfElements();
        }

        // 11. Сравнение <
        public static bool operator <(Matrix a, Matrix b)
        {
            return a.SumOfElements() < b.SumOfElements();
        }

        // Для удобства переопределим Equals (рекомендуется при перегрузке > и <)
        public override bool Equals(object obj)
        {
            if (obj is Matrix other)
                return this.SumOfElements() == other.SumOfElements();
            return false;
        }

        public override int GetHashCode()
        {
            return SumOfElements().GetHashCode();
        }

        // Красивый вывод матрицы
        public override string ToString()
        {
            string result = "";
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    result += $"{data[i, j],8:F2} ";
                result += Environment.NewLine;
            }
            return result;
        }
    }
}
