using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gulkhan2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            void PrintInfo(string name, int age)
            {
                Console.WriteLine($"{name}: возраст {age}");
            }
            PrintInfo("Gulkhan", 20);
            PrintInfo("Aidos", 21);


        }
    }
}
