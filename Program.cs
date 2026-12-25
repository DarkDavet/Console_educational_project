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
            numbers["Ваня"] = "444-44-44";
            numbers["Ваня"] = "444-44-99";

            foreach(KeyValuePair<string, string> pair in numbers)
            {

            }

            string name = "Ваня";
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
            if(words.TryGetValue(word, out string value))
            {
                Console.WriteLine($"{word} - {value}");
            }
            else
            {
                Console.WriteLine($"Error");
            }

            //--------------Example____________________
            string[] food_votes = { "пицца", "бургеры", "суши", "суп", "пицца", "суши", "пицца" };

            Dictionary<string, int> result = new Dictionary<string, int>();

            foreach (string food_vote in food_votes)
            {
                if (result.ContainsKey(food_vote))
                {
                    result[food_vote] = result[food_vote] + 1;
                }
                else
                {
                    result[food_vote] = 1;
                }
            }

            //----------------------------------------------------------------

            // Задача 2: Вот оценки класса за контрольную: int[] marks = { 6, 8, 6, 9, 6, 7, 7, 9};
            // Посчитай, сколько было каждой оценки, и напечатай в виде шт.

            //------------------------------------------------------------------
            Dictionary<string, int> goods = new Dictionary<string, int>();
            goods.Add("Хлеб", 2);
            goods.Add("Молоко", 5);
            goods.Add("Сыр", 8);

            string[] cart = { "Хлеб", "Сыр", "Хлеб", "Торт" };

            int total = 0;

            foreach (string item in cart)
            {
                if (goods.ContainsKey(item))
                {
                    total += goods[item];
                }
                else
                {
                    Console.WriteLine($"{item} нет в продаже");
                }
            }
            Console.WriteLine($"Итого: {total} BYN");

            Dictionary<string,int> menu = new Dictionary<string,int>();
            menu.Add("Котлета",80);
            menu.Add("Компот",30);
            menu.Add("Булочка",25);
            menu.Add("Суп",60);
            menu["Компот"] = 35;
            menu.Remove("Компот");
            string[] order = { "Суп", "Котлета", "Компот", "Пицца" };
            int count = 0;
            int totalprice = 0;
            foreach (string item in order)
            {
                if (menu.ContainsKey(item))
                {
                    count++;
                    totalprice += menu[item];
                }
                else { Console.WriteLine($"{item} нет в меню"); }
            }
            Console.WriteLine($"Итого: {totalprice} BYN Товаров в корзине {count}");
        }
    }
}
