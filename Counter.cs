using System;

namespace Counter_Library
{
    public class Counter
    {
        // СВОЙСТВА
        public double Min { get; set; }
        public double Max { get; set; }

        private double current;
        public double Current
        {
            get => current;
            set
            {
                if (value < Min) current = Min;
                else if (value > Max) current = Max;
                else current = value;
            }
        }

        public double Step { get; set; }

        // КОНСТРУКТОРЫ 
        public Counter()
        {
            Min = 0;
            Max = 100;
            Step = 1;
            Current = Min;
        }

        public Counter(double min, double max)
        {
            Min = min;
            Max = max;
            Step = 1;
            Current = min;
        }

        public Counter(double min, double max, double current, double step)
        {
            Min = min;
            Max = max;
            Step = step;
            Current = current;
        }

        // ФУНКЦИЯ ВВОДА 
        public void Input()
        {
            Console.Write("Min: "); Min = double.Parse(Console.ReadLine());
            Console.Write("Max: "); Max = double.Parse(Console.ReadLine());
            Console.Write("Current: "); Current = double.Parse(Console.ReadLine());
            Console.Write("Step: "); Step = double.Parse(Console.ReadLine());
        }

        // ToString 
        public override string ToString()
            => $"[{Current}]  (Min={Min}, Max={Max}, Step={Step})";

        // ПЕРЕГРУЗКА ОПЕРАЦИЙ 

        // сложение и вычитание действительного числа 
        public static Counter operator +(Counter c, double x)
        {
            return new Counter(c.Min, c.Max, c.Current + x, c.Step);
        }

        public static Counter operator -(Counter c, double x)
        {
            return new Counter(c.Min, c.Max, c.Current - x, c.Step);
        }

        // --- ++ и -- ---
        public static Counter operator ++(Counter c)
        {
            return new Counter(c.Min, c.Max, c.Current + c.Step, c.Step);
        }

        public static Counter operator --(Counter c)
        {
            return new Counter(c.Min, c.Max, c.Current - c.Step, c.Step);
        }

        // TRUE / FALSE 
        // true → если Current в пределах диапазона
        public static bool operator true(Counter c) => c.Current >= c.Min && c.Current <= c.Max;
        public static bool operator false(Counter c) => !(c.Current >= c.Min && c.Current <= c.Max);

        // ЯВНОЕ И НЕЯВНОЕ ПРИВЕДЕНИЕ 
        // НЕЯВНОЕ → double (значення Current)
        public static implicit operator double(Counter c) => c.Current;

        // ЯВНОЕ → Counter (с одново числа)
        public static explicit operator Counter(double x)
        {
            return new Counter(0, 100, x, 1);
        }

        // СРАВНЕНИЕ
        public static bool operator ==(Counter a, Counter b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Current == b.Current;
        }

        public static bool operator !=(Counter a, Counter b) => !(a == b);

        public static bool operator <(Counter a, Counter b) => a.Current < b.Current;
        public static bool operator >(Counter a, Counter b) => a.Current > b.Current;

        public override bool Equals(object obj)
        {
            if (obj is Counter c) return this == c;
            return false;
        }

        public override int GetHashCode() => Current.GetHashCode();
    }
}
