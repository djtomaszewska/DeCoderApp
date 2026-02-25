using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeCoderApp.Services
{
    public class MenuService
    {
        public string GetAction(char input)
        {
            switch (input)
            {
                case '1':
                    return "Caesar";
                case '2':
                    return "Vigenere";
                default:
                    return "Invalid choice.";
            }
        }
    }
}
