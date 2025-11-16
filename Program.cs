using Counter_Library;
using System;
using System.Diagnostics.Metrics;

namespace CounterDemo
{
    class Program
    {
        static void Main()
        {
            Counter c = new Counter(0, 10, 5, 2);
            Console.WriteLine("Початковий: " + c);

            // ++
            c = ++c;
            Console.WriteLine("Пiсля ++ : " + c);

            // --
            c = --c;
            Console.WriteLine("Пiсля -- : " + c);

            // + та -
            c = c + 3.5;
            Console.WriteLine("Пiсля +3.5 : " + c);

            c = c - 8;
            Console.WriteLine("Пiсля -8 : " + c);

            // true / false
            if (c)
                Console.WriteLine("c — у межах дiапазону");
            else
                Console.WriteLine("c — поза дiапазоном!");

            // неявное приведение → double
            double x = c;
            Console.WriteLine("Неявне перетворення у double: " + x);

            // явное приведение з double → Counter
            Counter d = (Counter)15.5;
            Console.WriteLine("Явне перетворення з double → Counter: " + d);

            // Сравнение
            Console.WriteLine("c == d ? " + (c == d));
            Console.WriteLine("c > d  ? " + (c > d));
        }
    }
}
