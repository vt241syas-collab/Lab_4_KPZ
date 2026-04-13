using System;

namespace SupportChainPattern
{

    public interface ISupportHandler
    {
        ISupportHandler SetNext(ISupportHandler handler);
        bool HandleRequest(string request);
    }


    public abstract class AbstractSupportHandler : ISupportHandler
    {
        private ISupportHandler _nextHandler;

        public ISupportHandler SetNext(ISupportHandler handler)
        {
            _nextHandler = handler;

            return handler;
        }

        public virtual bool HandleRequest(string request)
        {
            
            if (_nextHandler != null)
            {
                return _nextHandler.HandleRequest(request);
            }
           
            return false;
        }
    }

    
    public class BotHandler : AbstractSupportHandler
    {
        public override bool HandleRequest(string request)
        {
            if (request == "1")
            {
                Console.WriteLine("Бот [Рівень 1]: Ваш поточний баланс становить 150 грн. Дякуємо за звернення!");
                return true;
            }
            else
            {
                Console.WriteLine("Бот [Рівень 1]: Я не можу розпізнати команду. Перемикаю на оператора...");
                return base.HandleRequest(request); 
            }
        }
    }

    public class OperatorHandler : AbstractSupportHandler
    {
        public override bool HandleRequest(string request)
        {
            if (request == "2")
            {
                Console.WriteLine("Оператор [Рівень 2]: Вашу заявку на зміну тарифного плану прийнято. Чим ще можу допомогти?");
                return true;
            }
            else
            {
                Console.WriteLine("Оператор [Рівень 2]: Це питання потребує технічної експертизи. З'єдную з техпідтримкою...");
                return base.HandleRequest(request);
            }
        }
    }

    public class TechSupportHandler : AbstractSupportHandler
    {
        public override bool HandleRequest(string request)
        {
            if (request == "3")
            {
                Console.WriteLine("Техпідтримка [Рівень 3]: Ми надіслали нові налаштування Інтернету на ваш пристрій. Перезавантажте телефон.");
                return true;
            }
            else
            {
                Console.WriteLine("Техпідтримка [Рівень 3]: Це питання не стосується технічних збоїв. Передаю запит керівництву...");
                return base.HandleRequest(request);
            }
        }
    }

   
    public class ManagerHandler : AbstractSupportHandler
    {
        public override bool HandleRequest(string request)
        {
            if (request == "4")
            {
                Console.WriteLine("Менеджер [Рівень 4]: Приносимо вибачення за незручності. Ваша скарга зареєстрована і ми компенсуємо вам 50 грн.");
                return true;
            }
            else
            {
                Console.WriteLine("Менеджер [Рівень 4]: На жаль, навіть я не можу розпізнати ваш запит.");
                return base.HandleRequest(request);
            }
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var bot = new BotHandler();
            var supportOperator = new OperatorHandler();
            var techSupport = new TechSupportHandler();
            var manager = new ManagerHandler();

            bot.SetNext(supportOperator).SetNext(techSupport).SetNext(manager);

            bool isResolved = false;

            Console.WriteLine("=== Вітаємо у службі підтримки ===");

    
            while (!isResolved)
            {
                Console.WriteLine("\nОберіть тему вашого звернення:");
                Console.WriteLine("1 - Дізнатися баланс (швидке вирішення)");
                Console.WriteLine("2 - Змінити тарифний план");
                Console.WriteLine("3 - Проблеми з Інтернетом");
                Console.WriteLine("4 - Залишити скаргу");
                Console.WriteLine("5 - Інше / Не знаю (перевірка збою системи)");

                Console.Write("\nВаш вибір: ");
                string choice = Console.ReadLine();

                Console.WriteLine("\n--- Обробка запиту ---");

                isResolved = bot.HandleRequest(choice);

                Console.WriteLine("----------------------");

                if (!isResolved)
                {
                    Console.WriteLine("Система: Жоден рівень підтримки не зміг обробити ваш запит.");
                    Console.WriteLine("Повертаємо вас у головне меню...\n");
               
                }
                else
                {
                    Console.WriteLine("Система: Ваше питання успішно вирішено. До побачення!");
                   
                }
            }
        }
    }
}