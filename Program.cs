using Spectre.Console;

namespace MedicalCenter
{
    internal class Program
    {
        // Головне меню програми
        static string[] mainMenuItems = { "Наші послуги", "Кошик", "Про нас", "Налаштування", "Вихід" };

        // Список доступних медичних послуг та їх вартості
        static Dictionary<string, double> servicesMenuItems = new Dictionary<string, double>
        {
            { "Первинна консультація терапевта", 600 },
            { "УЗД органів черевної порожнини", 850 },
            { "Кардіологічне обстеження (ЕКГ + консультація)", 1200 },
            { "Педіатричний огляд дитини", 700 },
            { "Лабораторні аналізи (комплексний пакет)", 1500 },
            { "Офтальмологічна діагностика зору", 650 },
            { "Фізіотерапевтичні процедури", 500 },
            { "Вакцинація дорослих та дітей", 450 },
            { "Неврологічна консультація", 750 },
            { "Профілактичний медогляд", 1800 }
        };

        // Кошик користувача — обрані послуги
        static Dictionary<string, double> cartItems = new();

        static void Main(string[] args)
        {
            // Дозволяємо коректне відображення української мови в консолі
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Запускаємо головне меню
            ShowMainMenu();
        }

        // Відображення списку послуг
        static void ShowServices()
        {
            AnsiConsole.Clear();

            // Відбираємо тільки ті послуги, які ще не додані до кошика
            var servicesToShow = servicesMenuItems
                .Where(kvp => !cartItems.ContainsKey(kvp.Key))
                .ToList();

            // Якщо всі послуги вже в кошику
            if (servicesToShow.Count == 0)
            {
                AnsiConsole.MarkupLine($"[red]Тут нічого немає![/]");

                WaitForAnyKey();
                ShowMainMenu();
                return;
            }

            // Вибір послуг
            List<KeyValuePair<string, double>> selectedServices = AnsiConsole.Prompt(
            new MultiSelectionPrompt<KeyValuePair<string, double>>()
                .Title("[magenta]=== Наші послуги ===[/]")
                .PageSize(10)
                .InstructionsText(
                    "[grey](Натисніть [blue]<space>[/] щоб обрати послугу, [green]<enter>[/] для підтвердження)[/]")
                .AddChoices(servicesToShow)
                .UseConverter(kvp => $"{kvp.Key} ({kvp.Value} Грн)")
                .NotRequired()
                );

            // Якщо користувач щось вибрав
            if (selectedServices.Count > 0)
            {
                AnsiConsole.MarkupLine($"[magenta]Ви обрали:[/]");

                foreach (KeyValuePair<string, double> option in selectedServices)
                {
                    // Виводимо вибрані послуги та додаємо їх до кошика
                    AnsiConsole.MarkupLine($"[yellow]- {option.Key}[/] [green]({option.Value})[/]");
                    cartItems.Add(option.Key, option.Value);
                }

                WaitForAnyKey();

                ShowMainMenu();
            }
            else
            {
                // Повернення до меню якщо нічого не вибрано
                ShowMainMenu();
            }
        }

        // Відображення кошика
        static void ShowCart()
        {
            AnsiConsole.Clear();

            AnsiConsole.MarkupLine($"[magenta]=== Кошик ===[/]");

            // Якщо кошик порожній
            if (cartItems.Count == 0)
            {
                AnsiConsole.MarkupLine($"[red]Тут нічого немає![/]");

                WaitForAnyKey();
                ShowMainMenu();
                return;
            }

            double sum = 0; // Загальна вартість послуг

            // Виводимо всі позиції кошика
            foreach (KeyValuePair<string, double> cartItem in cartItems)
            {
                AnsiConsole.MarkupLine($"[yellow]- {cartItem.Key}[/] [green]({cartItem.Value})[/]");
                sum += cartItem.Value;
            }

            // Отримуємо відсоток знижки
            double discountPercent = CalcDiscount(sum);

            // Обчислюємо суму знижки
            double discount = Math.Round(sum * discountPercent / 100.0, 2);

            // Підсумкова сума до оплати
            double finalSum = sum - discount;

            AnsiConsole.WriteLine();

            AnsiConsole.MarkupLine($"[blue]Загальна сума: {sum} грн.[/]");
            AnsiConsole.MarkupLine($"[green]Ваша знижка: {discountPercent}% (-{discount} грн)[/]");
            AnsiConsole.MarkupLine($"[magenta]Усього до сплати: {finalSum} грн.[/]");

            WaitForAnyKey();
            ShowMainMenu();
        }

        // Головне меню програми
        static void ShowMainMenu()
        {
            AnsiConsole.Clear();

            // Створення меню вибору
            string choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[magenta]=== МЕДИЧНИЙ ЦЕНТР «ЗДОРОВ'Я+» ===[/]")
                .PageSize(10)
                .AddChoices(mainMenuItems)
                );

            // Обробка вибору
            switch (choice)
            {
                case "Наші послуги":
                    ShowServices();
                    break;

                case "Кошик":
                    ShowCart();
                    break;

                case "Налаштування":
                case "Про нас":
                    // Тимчасове повідомлення, бо функціонал не реалізовано
                    AnsiConsole.MarkupLine("[red]Функція в розробці.[/]");

                    WaitForAnyKey();
                    ShowMainMenu();
                    break;

                case "Вихід":
                    // Завершення роботи програми
                    AnsiConsole.Clear();
                    AnsiConsole.MarkupLine("[magenta]Заходьте ще![/]");
                    Environment.Exit(0);
                    break;
            }
        }

        // Очікування натискання клавіші
        static void WaitForAnyKey()
        {
            AnsiConsole.WriteLine();

            AnsiConsole.Write(new Rule($"[blue]Натисніть будь-яку клавішу для поверненя в головне меню[/]").RuleStyle(Style.Parse("silver")).Centered());
            AnsiConsole.WriteLine();

            Console.ReadKey(true); // Затримка до натискання
        }

        // Розрахунок знижки залежно від суми
        static double CalcDiscount(double sum)
        {
            // Формула: √(сума / 100), максимум — 10%
            double percent = Math.Sqrt(sum / 100);
            return Math.Round(Math.Min(percent, 10));
        }
    }
}
