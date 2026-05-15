using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace Practica3
{
    // Класс «Абитуриент» – хранит ФИО, средний балл, баллы за достижения, дату подачи.
    // Перегружены операторы < и > для сравнения сначала по среднему баллу, затем по достижениям.
    public class Applicant
    {
        // Приватные поля
        private string fullName;
        private double averageGrade;     // средний балл аттестата
        private int personalAchievements; // баллы за личные достижения
        private DateTime submissionDate;

        // Конструктор
        public Applicant(string fullName, double averageGrade, int personalAchievements, DateTime submissionDate)
        {
            this.fullName = fullName;
            this.averageGrade = averageGrade;
            this.personalAchievements = personalAchievements;
            this.submissionDate = submissionDate;
        }

        // Свойства для доступа (только чтение)
        public string FullName => fullName;
        public double AverageGrade => averageGrade;
        public int PersonalAchievements => personalAchievements;
        public DateTime SubmissionDate => submissionDate;

        // Перегрузка оператора > (сравнение)
        public static bool operator >(Applicant a, Applicant b)
        {
            if (a.averageGrade != b.averageGrade)
                return a.averageGrade > b.averageGrade;
            else
                return a.personalAchievements > b.personalAchievements;
        }

        // Перегрузка оператора < (сравнение)
        public static bool operator <(Applicant a, Applicant b)
        {
            if (a.averageGrade != b.averageGrade)
                return a.averageGrade < b.averageGrade;
            else
                return a.personalAchievements < b.personalAchievements;
        }

        // Для удобного вывода информации
        public override string ToString()
        {
            return $"{fullName}: средний балл {averageGrade:F2}, достижения {personalAchievements}, дата {submissionDate:dd.MM.yyyy}";
        }
    }
}