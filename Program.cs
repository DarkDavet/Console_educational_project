using System.Text;

namespace Console_educational_project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                Console.OutputEncoding = Encoding.UTF8;
            }
            List<string> names = new List<string> { "Аня", "Боря", "Вика" };
            List<string> phones = new List<string> { "111-11-11", "222-22-22", "333-33-33" };

            int index = names.IndexOf("Боря");
            //Console.WriteLine(phones[index]);

            Dictionary<string, string> numbers = new Dictionary<string, string>();
            numbers.Add("Аня", "111-11-11");
            numbers.Add("Боря", "222-22-22");
            numbers.Add("Вика", "333-33-33");

            string name = "Глеб";
            if (numbers.ContainsKey(name))
            {
                Console.WriteLine($"Телефон {name}: {numbers[name]}");
            }
            else
            {
                Console.WriteLine($"{name} нет в контактах");
            }

            // Задача 1: Сделай словарь из 5 английских слов с переводом.
            // В переменную word положи слово и напечатай перевод.
            // Если слова в словаре нет — напечатай «Не знаю такого слова».
            // Проверь на словах dog и car
            Dictionary< string, string > words = new Dictionary<string, string>();
            words.Add("hello", "привет");
            words.Add("one", "один");
            words.Add("good", "хорошо");
            words.Add("bad", "плохо");
            words.Add("time", "время");
            string word = "hello";
            if (words.ContainsKey(word))
            {
                Console.WriteLine($"Перевод {word} : {words[word]}");
            }
            else
            {
                Console.WriteLine($"Перевод не найден");
            }
        }
    }
}
