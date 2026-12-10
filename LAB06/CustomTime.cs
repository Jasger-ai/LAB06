using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB06
{
    internal class CustomTime
    {
        
        private int hour;
        private int minute;
        private int second;

        public int Hour
        {
            get => hour;
            set
            {
                if (value < 0 || value > 23)
                    throw new ArgumentOutOfRangeException(nameof(Hour),
                        "Часы должны быть в диапазоне от 0 до 23.");
                hour = value;
            }
        }

        public int Minute
        {
            get => minute;
            set
            {
                if (value < 0 || value > 59)
                    throw new ArgumentOutOfRangeException(nameof(Minute),
                        "Минуты должны быть в диапазоне от 0 до 59.");
                minute = value;
            }
        }

        public int Second
        {
            get => second;
            set
            {
                if (value < 0 || value > 59)
                    throw new ArgumentOutOfRangeException(nameof(Second),
                        "Секунды должны быть в диапазоне от 0 до 59.");
                second = value;
            }
        }

        public CustomTime(int hour, int minute, int second)
        {
            Hour = hour;
            Minute = minute;
            Second = second;
        }

        public CustomTime(int hour) : this(hour, 0, 0)
        {
        }

        public override string ToString()
        {
            return $"[ {hour:D2} : {minute:D2} : {second:D2} ]";
        }

        public static CustomTime operator +(CustomTime t, int n)
        {
            int totalMinutes = t.hour * 60 + t.minute;
            totalMinutes = (totalMinutes + n) % 1440;
            if (totalMinutes < 0) totalMinutes += 1440;

            int newHour = totalMinutes / 60;
            int newMinute = totalMinutes % 60;

            return new CustomTime(newHour, newMinute, t.second);
        }

        public static CustomTime operator -(CustomTime t, int n)
        {
            int totalMinutes = t.hour * 60 + t.minute;
            totalMinutes = (totalMinutes - n + 1440) % 1440;

            int newHour = totalMinutes / 60;
            int newMinute = totalMinutes % 60;

            return new CustomTime(newHour, newMinute, t.second);
        }

        public static int operator -(CustomTime t1, CustomTime t2)
        {
            int minutes1 = t1.hour * 60 + t1.minute;
            int minutes2 = t2.hour * 60 + t2.minute;
            return Math.Abs(minutes1 - minutes2);
        }
    }
}