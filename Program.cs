using System.Collections;

namespace _20260521_IteratorDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            int[] source = new int[] { -1, 2, -3, 4, -5 };

            int len = source.Length;

            foreach (var item in source)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();
            Console.WriteLine();


            Console.ForegroundColor = ConsoleColor.Green;
            IEnumerable container = source;
            IEnumerator iterator = container.GetEnumerator();

            while (iterator.MoveNext())
            {
                Console.Write($"{iterator.Current} ");
            }
            Console.WriteLine();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Container c1 = new Container(4, -3, -98, 100, 21);

            foreach (var item in c1)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();
            Console.WriteLine();

            //IEnumerator iterator2 = c1.GetEnumerator();

            if (c1 is IEnumerable)
            {
                IEnumerator iterator2 = ((IEnumerable)c1).GetEnumerator();
                Console.WriteLine();
                while (iterator2.MoveNext())
                {
                    Console.Write($"{iterator2.Current} ");
                }
                Console.WriteLine();
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("c1 не підтримує інтерфейс IEnumerable");
                return;
            }

           



            IEnumerable<int> positiveNumbers = c1.Where(i => i > 0);

            Console.WriteLine();
            Console.WriteLine("positiveNumbers:");
            Console.ForegroundColor = ConsoleColor.Red;
            foreach (var item in positiveNumbers)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();
            Console.WriteLine();

            #region Явна реалізація інтеріейсів

            Console.ForegroundColor = ConsoleColor.Gray;

            C c2 = new C();
            //c2.Func();

            DoTest1(c2);
            DoTest2(c2);

            #endregion

        }

        public static void DoTest1(I1 i)
        { 
            i.Func();
        }

        public static void DoTest2(I2 i)
        {
            i.Func();
        }
    }
}
