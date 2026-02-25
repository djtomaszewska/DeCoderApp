using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeCoderApp.Ciphers
{
    public class CipherBase
    {
        public static string InputText { get; set; }
        public static string Key { get; set; }
        public static string Action { get; set; }
        public static string OutputText { get; set; } = "";
        public virtual void Run()
        {

        }
        public static bool IsValidKey()
        {
            int shift;
            if (int.TryParse(Key, out shift))
            {
                if (shift >= 1 && shift <= 25)
                {
                    return true;
                }
            }
            return false;
        }
        public static bool IsValidAction()
        {
            if (Action == "E" || Action == "D")
            {
                return true;
            }
            return false;
        }
    }
}
