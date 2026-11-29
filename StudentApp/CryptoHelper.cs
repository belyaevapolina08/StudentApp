using System;
using System.Text;

namespace StudentApp
{
    public static class CryptoHelper
    {
        // Шифрование строки (сдвиг символов)
        public static string Encrypt(string text, int shift)
        {
            if (string.IsNullOrEmpty(text)) return text;

            StringBuilder result = new StringBuilder();
            foreach (char c in text)
            {
                if (char.IsLetter(c))
                {
                    char d = char.IsUpper(c) ? 'A' : 'a';
                    result.Append((char)((((c + shift) - d) % 26) + d));
                }
                else
                {
                    result.Append(c); // Цифры и символы не трогаем
                }
            }
            return result.ToString();
        }

        // Дешифрование строки (обратный сдвиг)
        public static string Decrypt(string text, int shift)
        {
            // Дешифрование — это шифрование с отрицательным сдвигом
            return Encrypt(text, 26 - (shift % 26));
        }
    }
}