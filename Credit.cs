using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Practica3
{
    // Класс «Кредит» – хранит ФИО заёмщика, сумму кредита.
    // Статическая процентная ставка (не используется в операторе, но есть по заданию).
    // Перегружен оператор - (бинарный) для вычитания платежа из суммы кредита.
    public class Credit
    {
        private string borrowerName;
        private decimal amount;

        private static decimal interestRate = 0.15m; // 15% годовых (условно)

        public Credit(string borrowerName, decimal amount)
        {
            this.borrowerName = borrowerName;
            this.amount = amount;
        }

        public decimal Amount => amount;

        public static decimal GetInterestRate() => interestRate * 100;

        // Перегрузка бинарного оператора -
        public static Credit operator -(Credit credit, decimal payment)
        {
            // Вычитаем платёж из суммы кредита (не может стать отрицательным)
            credit.amount = Math.Max(credit.amount - payment, 0);
            return credit;
        }

        public override string ToString()
        {
            return $"Заёмщик: {borrowerName}, остаток кредита: {amount:F2} руб.";
        }
    }
}