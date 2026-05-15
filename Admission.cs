using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica3
{
    // Статический класс, хранящий проходной балл и метод проверки абитуриента
    public static class Admission
    {
        // Проходной балл (статическое поле)
        private static readonly double passingScore = 4.5;

        // Метод проверяет, соответствует ли средний балл абитуриента проходному
        public static bool IsPassing(Applicant applicant)
        {
            return applicant.AverageGrade >= passingScore;
        }
    }
}