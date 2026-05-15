using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Practica3
{
    // Класс «Вклад» – хранит ФИО вкладчика, сумму, а также статическую процентную ставку.
    // Перегружен оператор ++ – начисляет проценты на сумму вклада.
    public class Deposit
    {
        private string depositorName;
        private decimal amount;           // сумма вклада

        // Статическое поле – процентная ставка (например, 10% = 0.10)
        private static decimal interestRate = 0.10m;

        // Конструктор
        public Deposit(string depositorName, decimal amount)
        {
            this.depositorName = depositorName;
            this.amount = amount;
        }

        // Свойство для доступа к сумме (только чтение)
        public decimal Amount => amount;

        // Статический метод для получения процентной ставки
        public static decimal GetInterestRate() => interestRate * 100; // возвращаем в процентах для отображения

        // Перегрузка оператора ++ (унарный)
        public static Deposit operator ++(Deposit d)
        {
            // Начисляем проценты: новая сумма = старая + старая * ставка
            d.amount += d.amount * interestRate;
            return d;
        }

        // Для вывода информации
        public override string ToString()
        {
            return $"Вкладчик: {depositorName}, сумма: {amount:F2} руб.";
        }
    }
}
