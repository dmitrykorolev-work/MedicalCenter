namespace MedicalCenter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // Задаємо кодування тексту в консолі для коректного відображення Української мови.

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("=== МЕДИЧНИЙ ЦЕНТР «ЗДОРОВ'Я+» ===\n");

            string[] products = { "Парацетамол", "Спрей від кашлю", "Краплі від нежитю", "Таблетки для горла", "Таблетки від застуди" }; // Назви товарів
            double[] prices = { 150, 250, 100, 200, 120 }; // Ціни на відповідні товари
            string[] units = { "грн/10 таб.", "грн.", "грн.", "грн/10 таб.", "грн/10 таб." }; // Одиниці виміру відповідних товарів
            int[] quantity = new int[products.Length]; // Обрана кількість товарів

            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("Наші товари:");

            for (int i = 0; i < products.Length; i++) Console.WriteLine($"{i + 1}. {products[i]} — {prices[i]} {units[i]}"); // Виводимо список товарів із цінами та одиницями виміру

            Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine("\nВведіть кількість кожного товару:");

            Console.ForegroundColor = ConsoleColor.Green;

            for (int i = 0; i < products.Length; i++)
            {
            AskCount: // Мітка для повернення у разі введення некоректного значення
                Console.Write($"{products[i]}: "); // Виводимо назву товару

                if (!int.TryParse(Console.ReadLine(), out quantity[i]) || quantity[i] < 0) // Намагаємося спарсити натуральне число.
                {
                    Console.WriteLine("\nВведіть натуральне число! (Або 0)"); // Виводимо повідомлення
                    goto AskCount; // Повертаємося до мітки AskCount, щоб спитати користувача ще раз
                }
            }

            double sum = 0; // Тут буде сума обраних товарів

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("\n--- РЕЗУЛЬТАТИ РОЗРАХУНКУ ---");

            for (int i = 0; i < products.Length; i++)
            {
                if (quantity[i] > 0)
                {
                    sum += quantity[i] * prices[i]; // Розраховуємо загальну вартість окремого типу товару та додаємо до загальної суми
                    Console.WriteLine($"{products[i]} ({prices[i]} {units[i]}) x {quantity[i]} = {quantity[i] * prices[i]} грн."); // Виводимо назву товару, ціну за одиницю виміру, обрану кількість, та загальну вартість.
                }
            }

            // Генерація випадкової знижки (від 5% до 10%)
            Random rnd = new Random(); // Створюємо екземпляр класу Random
            int discountPercent = rnd.Next(5, 10); // Обираємо випадкову знижку від 5% до 10%
            double discount = Math.Round(sum * discountPercent / 100.0, 2); // Розраховуємо та округляємо суму знижки
            double finalSum = sum - discount; // Розраховуємо фінальну суму

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nЗагальна сума: {sum} грн."); // Виводимо загальну суму без знижки
            Console.WriteLine($"Ваша знижка: {discountPercent}% (-{discount} грн)"); // Виводимо знижку та її суму

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"Усього до сплати: {finalSum} грн.\n"); // Виводимо фінальну суму зі знижкою

            Console.ResetColor();

            Console.WriteLine("Натисніть будь-яку клавішу для виходу...");

            Console.ReadKey(); // Чекаємо натискання будь-якої клавіші
        }
    }
}
