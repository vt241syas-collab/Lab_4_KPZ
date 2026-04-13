using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LightHtmlCompositeFlyweight
{
    public enum DisplayType { Block, Inline }
    public enum ClosingType { Normal, SelfClosing }

    public class ElementType
    {
        public string TagName { get; }
        public DisplayType Display { get; }
        public ClosingType Closing { get; }

        public ElementType(string tagName, DisplayType display, ClosingType closing)
        {
            TagName = tagName;
            Display = display;
            Closing = closing;
        }
    }

    public class FlyweightFactory
    {
        private readonly Dictionary<string, ElementType> _types = new Dictionary<string, ElementType>();

        public ElementType GetElementType(string tagName, DisplayType display, ClosingType closing)
        {
            string key = $"{tagName}_{display}_{closing}";
            if (!_types.ContainsKey(key))
            {
                _types[key] = new ElementType(tagName, display, closing);
            }
            return _types[key];
        }
    }

    public abstract class LightNode
    {
        public abstract string OuterHTML();
        public abstract string InnerHTML();
    }

    public class LightTextNode : LightNode
    {
        private readonly string _text;
        public LightTextNode(string text) => _text = text;

        public override string OuterHTML() => _text;
        public override string InnerHTML() => _text;
    }

    public class LightElementNode : LightNode
    {
        private readonly ElementType _type;
        private readonly List<LightNode> _children = new List<LightNode>();
        public List<string> CssClasses { get; } = new List<string>();

        // --- ДОДАНО ДЛЯ ПАТЕРНУ СПОСТЕРІГАЧ (OBSERVER) ---
        private readonly Dictionary<string, List<Action>> _eventListeners = new Dictionary<string, List<Action>>();

        public void AddEventListener(string eventType, Action listener)
        {
            if (!_eventListeners.ContainsKey(eventType))
            {
                _eventListeners[eventType] = new List<Action>();
            }
            _eventListeners[eventType].Add(listener);
        }

        public void RemoveEventListener(string eventType, Action listener)
        {
            if (_eventListeners.ContainsKey(eventType))
            {
                _eventListeners[eventType].Remove(listener);
            }
        }

        public void DispatchEvent(string eventType)
        {
            if (_eventListeners.ContainsKey(eventType))
            {
                Console.WriteLine($"\n[Event] Спрацювала подія '{eventType}' на елементі <{_type.TagName}>");
                // Створюємо копію списку слухачів для безпечного виконання
                var listeners = new List<Action>(_eventListeners[eventType]);
                foreach (var listener in listeners)
                {
                    listener.Invoke();
                }
            }
        }
        // --------------------------------------------------

        public LightElementNode(ElementType type) => _type = type;

        public void AddChild(LightNode node) => _children.Add(node);

        public override string InnerHTML()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var child in _children)
                sb.Append(child.OuterHTML());
            return sb.ToString();
        }

        public override string OuterHTML()
        {
            StringBuilder sb = new StringBuilder();
            string classes = CssClasses.Count > 0 ? $" class=\"{string.Join(" ", CssClasses)}\"" : "";

            sb.Append($"<{_type.TagName}{classes}");

            if (_type.Closing == ClosingType.SelfClosing)
            {
                sb.Append(" />");
            }
            else
            {
                sb.Append(">");
                sb.Append(InnerHTML());
                sb.Append($"</{_type.TagName}>");
            }

            return _type.Display == DisplayType.Block ? sb.ToString() + Environment.NewLine : sb.ToString();
        }

        public int ChildrenCount => _children.Count;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            FlyweightFactory factory = new FlyweightFactory();

            // (Завдання 6)
            string bookText = "ACT V\n" +
                              "Scene I. Mantua.\n" +
                              "Scene II. Friar Lawrence.\n" +
                              "Scene III. A churchyard; in it a Monument belonging to the Capulets." +
                              " Dramatis Personæ" +
                              "ESCALUS, Prince of Verona.\r\nMERCUTIO, kinsman to the Prince, and friend to Romeo.\r\nPARIS, a young Nobleman, kinsman to the Prince.\r\nPage to Paris.";

            string[] lines = bookText.Split('\n');

            // (Завдання 5)
            var bodyType = factory.GetElementType("body", DisplayType.Block, ClosingType.Normal);
            var body = new LightElementNode(bodyType);

            long memStart = GC.GetTotalMemory(true);

            // Зберігаємо посилання на перший заголовок, щоб потім додати до нього події
            LightElementNode firstHeading = null;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (string.IsNullOrWhiteSpace(line)) continue;

                ElementType type;
                if (i == 0)
                    type = factory.GetElementType("h1", DisplayType.Block, ClosingType.Normal);
                else if (line.Trim().Length < 20)
                    type = factory.GetElementType("h2", DisplayType.Block, ClosingType.Normal);
                else if (char.IsWhiteSpace(line[0]))
                    type = factory.GetElementType("blockquote", DisplayType.Block, ClosingType.Normal);
                else
                    type = factory.GetElementType("p", DisplayType.Block, ClosingType.Normal);

                var element = new LightElementNode(type);
                element.AddChild(new LightTextNode(line.Trim()));
                body.AddChild(element);

                
                if (i == 0) firstHeading = element;
            }

            long memEnd = GC.GetTotalMemory(true);

            Console.WriteLine("=== ВЕРСТКА СТОРІНКИ (Composite + Flyweight) ===\n");
            Console.WriteLine(body.OuterHTML());

            Console.WriteLine("\n=== СТАТИСТИКА ===");
            Console.WriteLine($"Кількість елементів у body: {body.ChildrenCount}");
            Console.WriteLine($"Використано пам'яті: {memEnd - memStart} байт");

     
            Console.WriteLine("\n=== ТЕСТУВАННЯ ПАТЕРНУ СПОСТЕРІГАЧ ===");

          
            Action onBodyClick = () => Console.WriteLine("-> Клікнули по всьому тілу (body) документа!");
            Action onHeadingClick = () => Console.WriteLine("-> Клікнули по головному заголовку (h1)!");
            Action onHeadingHover = () => Console.WriteLine("-> Курсор наведено на головний заголовок (h1)!");
            
            body.AddEventListener("click", onBodyClick);

            if (firstHeading != null)
            {
                firstHeading.AddEventListener("click", onHeadingClick);
                firstHeading.AddEventListener("mouseover", onHeadingHover);

                
                Console.WriteLine("\nСимуляція: Користувач наводить курсор на h1...");
                firstHeading.DispatchEvent("mouseover");

                Console.WriteLine("\nСимуляція: Користувач клікає на h1...");
                firstHeading.DispatchEvent("click");
            }

            Console.WriteLine("\nСимуляція: Користувач клікає на порожнє місце сторінки (body)...");
            body.DispatchEvent("click");

        
            Console.WriteLine("\nСимуляція: Відписуємо h1 від події 'click' та клікаємо знову...");
            if (firstHeading != null)
            {
                firstHeading.RemoveEventListener("click", onHeadingClick);
                firstHeading.DispatchEvent("click"); 
            }

            Console.ReadKey();
        }
    }
}