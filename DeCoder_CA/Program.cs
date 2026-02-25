using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeCoder_CA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Menu: ");
            Console.WriteLine("1. Caesar Cipher");
            Console.WriteLine("2. Vigenere Cipher");
            Console.Write("Enter your choice: ");
            var service = new MenuService();
            var result = service.GetAction(Console.ReadKey().KeyChar);
            switch (result)
            {
                case "Caesar":
                    new Caesar().Run();
                    break;
                case "Vigenere":
                    new Vigenere().Run();
                    break;
                default:
                    Console.WriteLine("\nInvalid choice.");
                    break;
            }
        }
    }
}
