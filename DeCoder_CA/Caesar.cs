using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DeCoder_CA
{
    internal class Caesar : CipherBase
    {
        static string _cipherName = "Caesar Cipher";

        public override void Run()
        {
            Console.WriteLine($"\n{_cipherName} Selected.");
            Console.Write("Enter text to encrypt/decrypt: ");
            InputText = Console.ReadLine();
            Console.Write("Enter shift value (1-25): ");
            Key = Console.ReadLine();
            Console.Write("Choose (E)ncrypt or (D)ecrypt: ");
            Action = Console.ReadLine().ToUpper();
            if (IsValidAction() && IsValidKey())
            {
                foreach(char character in InputText)
                {
                    if(char.IsLetter(character))
                    {
                        if(Action == "E")
                        {
                            OutputText += EncryptCharacter(character, int.Parse(Key));
                        }
                        else if(Action == "D")
                        {
                            OutputText += DecryptCharacter(character, int.Parse(Key));
                        }
                    }
                }
                Console.WriteLine($"\nOutput Text: {OutputText}\n");
            }
            else
            {
                Console.WriteLine("Invalid input. Please try again.");
                this.Run();
            }

        }
        private char EncryptCharacter(char character, int shift)
        {
            char offset = char.IsUpper(character) ? 'A' : 'a';
            return (char)(((character + shift - offset) % 26) + offset);
        }
        private char DecryptCharacter(char character, int shift)
        {
            char offset = char.IsUpper(character) ? 'A' : 'a';
            return (char)(((character - shift - offset + 26) % 26) + offset);
        }
    }
}
