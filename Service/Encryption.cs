using System.Text;
using System.Windows;

namespace NewGraphicEditor.Service
{
    public class Encryption
    {
        private string _alphabetEnglish = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
        private string _alphabetRussian = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя";
        private string _startKeyEnglish = "POLINA";
        private string _startKeyRussian = "ПОЛИНА";

        private readonly string _expression;
        private readonly string _letters;
        

        public Encryption(string expression)
        {
            _expression = expression;
            _letters = _alphabetRussian;
        }
        private string ExtractLetters(string input)
        {
            var lettersOnly = new StringBuilder();
            foreach (char c in input)
            {
                if (_letters.IndexOf(char.ToUpper(c)) >= 0)
                {
                    lettersOnly.Append(c);
                }
            }
            return lettersOnly.ToString();
        }

        private string GenerateFullKey(string lettersOnly)
        {
            if (string.IsNullOrEmpty(_startKeyRussian))
                return "";

            var fullKey = new StringBuilder(_startKeyRussian);
            int index = 0;
            while (fullKey.Length < lettersOnly.Length)
            {
                fullKey.Append(lettersOnly[index]);
                index = (index + 1) % lettersOnly.Length;
            }

            return fullKey.ToString().ToUpper();
        }
        public string Vigener(bool encrypting)
        {
            if (string.IsNullOrEmpty(_startKeyRussian))
            {
                MessageBox.Show("Ключ не может быть пустым.");
                return "";
            }
            string lettersOnly = ExtractLetters(_expression);
            string fullKey = GenerateFullKey(lettersOnly);
            string encryptedLetters = ProcessLetters(lettersOnly, fullKey, encrypting);
            return encryptedLetters;
        }
        //ТУТ я шифрую текст
        private string ProcessLetters(string text, string key, bool encrypting)
        {
            var result = new StringBuilder();

            for (int i = 0; i < text.Length; i++)
            {
                char textChar = text[i];
                char keyChar = key[i];

                int textIndex = _letters.IndexOf(char.ToUpper(textChar));
                int keyIndex = _letters.IndexOf(char.ToUpper(keyChar));

                if (textIndex < 0 || keyIndex < 0)
                {
                    result.Append(textChar);
                }
                else
                {
                    int newIndex;
                    if (encrypting)
                        newIndex = (textIndex + keyIndex) % _letters.Length / 2;
                    else
                        newIndex = (textIndex - keyIndex + _letters.Length) % _letters.Length / 2;

                    // Сохраняем регистр
                    if (char.IsLower(textChar))
                        result.Append(char.ToLower(_letters[newIndex]));
                    else
                        result.Append(_letters[newIndex]);
                }
            }

            return result.ToString();
        }

     


    }
}
