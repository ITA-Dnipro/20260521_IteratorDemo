using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260521_IteratorDemo
{
    public class C: I1, I2
    {
        //public void Func()
        //{
        //    Console.WriteLine("C.Func");
        //}

        void I1.Func()
        {
            Console.WriteLine("I1.Func");
        }

        void I2.Func()
        {
            Console.WriteLine("I2.Func");
        }
    }
}
