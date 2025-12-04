using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class ArrayChecker
    {
        public void CheckArray()
        {
            string[] array = { "aaa", "bbb", "ccc", "ddd", "abc" };

            if (array.Contains("aaa"))
            {
                Console.WriteLine("含んでいます");
            }
            else
            {
                Console.WriteLine("含みたかったです");
            }

            Console.WriteLine();
        }
    }
}
