using LAB06;
using System;

namespace CustomTimeApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("1. Проверка валидации");
            CustomTime t1 = new CustomTime(14, 35, 20);
            Console.WriteLine($"t1 = {t1}");

            try
            {
                t1.Hour = 25;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка валидации: {ex.Message}");
            }

            try
            {
                t1.Minute = 70;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка валидации: {ex.Message}");
            }

            Console.WriteLine(" 2. Проверка конструкторов");
            CustomTime t2 = new CustomTime(9, 5, 7);
            Console.WriteLine($"t2 (3 параметра) = {t2}");

            CustomTime t3 = new CustomTime(18);
            Console.WriteLine($"t3 (1 параметр) = {t3}");

            Console.WriteLine("3. Оператор + ");
            CustomTime t4 = new CustomTime(23, 50, 30);
            Console.WriteLine($"Исходное время: {t4}");
            CustomTime t4Plus = t4 + 20; 
            Console.WriteLine($"t4 + 20 минут = {t4Plus}");

            CustomTime t5 = new CustomTime(10, 30, 15);
            Console.WriteLine($"t5 = {t5}");
            Console.WriteLine($"t5 + 90 минут = {t5 + 90}");

            Console.WriteLine("4. Оператор -");
            CustomTime t6 = new CustomTime(0, 10, 45);
            Console.WriteLine($"Исходное время: {t6}");
            CustomTime t6Minus = t6 - 20;
            Console.WriteLine($"t6 - 20 минут = {t6Minus}");

            CustomTime t7 = new CustomTime(15, 0, 0);
            Console.WriteLine($"t7 = {t7}");
            Console.WriteLine($"t7 - 120 минут = {t7 - 120}");

            Console.WriteLine("5. Оператор - (для двух)");
            CustomTime ta = new CustomTime(14, 35, 20);
            CustomTime tb = new CustomTime(10, 15, 40);
            int razn = ta - tb;
            Console.WriteLine($"ta = {ta}, tb = {tb}");
            Console.WriteLine($"Разность (в минутах): {razn}");

            CustomTime tc = new CustomTime(8, 0, 0);
            CustomTime td = new CustomTime(20, 30, 0);
            Console.WriteLine($"tc = {tc}, td = {td}");
            Console.WriteLine($"Разность (в минутах): {tc - td}"); 

            Console.WriteLine("6. Полночь");
            CustomTime midnight = new CustomTime(23, 59, 59);
            Console.WriteLine($"Исходное: {midnight}");
            Console.WriteLine($"midnight + 1 минута = {midnight + 1}"); 
            Console.WriteLine($"midnight - 1 минута = {midnight - 1}");

            
        }
    }
}