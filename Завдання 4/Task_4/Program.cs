using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LightHtmlCompositeFlyweight
{
    // --- ПАТЕРН СТРАТЕГІЯ ---

    // 1. Інтерфейс стратегії
    public interface IImageLoadingStrategy
    {
        void Load(string href);
    }

    // 2. Стратегія завантаження з мережі
    public class NetworkImageLoadingStrategy : IImageLoadingStrategy
    {
        public void Load(string href)
        {
            Console.WriteLine($"[Strategy] Завантаження зображення з мережі за адресою: {href}");
        }
    }

    // 3. Стратегія завантаження з файлової системи
    public class FileSystemImageLoadingStrategy : IImageLoadingStrategy
    {
        public void Load(string href)
        {
            Console.WriteLine($"[Strategy] Завантаження зображення з локального диска за шляхом: {href}");
        }
    }

    // --- ЕЛЕМЕНТИ LIGHTHTML ---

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

    public abstract class LightNode
    {
        public abstract string OuterHTML();
    }

    // Новий елемент Image, що використовує Стратегію
    public class LightImageNode : LightNode
    {
        private readonly string _href;
        private readonly IImageLoadingStrategy _loader;

        public LightImageNode(string href)
        {
            _href = href;

            // Вибір стратегії в залежності від href
            if (href.StartsWith("http://") || href.StartsWith("https://"))
            {
                _loader = new NetworkImageLoadingStrategy();
            }
            else
            {
                _loader = new FileSystemImageLoadingStrategy();
            }

            // Викликаємо "завантаження" при створенні
            _loader.Load(_href);
        }

        public override string OuterHTML()
        {
            return $"<img src=\"{_href}\" />";
        }
    }

    // Попередні класи (спрощено для прикладу)
    public class LightElementNode : LightNode
    {
        private readonly ElementType _type;
        private readonly List<LightNode> _children = new List<LightNode>();

        public LightElementNode(ElementType type) => _type = type;

        public void AddChild(LightNode node) => _children.Add(node);

        public override string OuterHTML()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"<{_type.TagName}>");
            foreach (var child in _children) sb.Append(child.OuterHTML());
            sb.Append($"</{_type.TagName}>");
            return sb.ToString();
        }
    }

    // --- ГОЛОВНИЙ МЕТОД ---

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== ТЕСТУВАННЯ ПАТЕРНУ СТРАТЕГІЯ (Image Loader) ===\n");

           
            Console.WriteLine("Створення мережевого зображення:");
            var googleLogo = new LightImageNode("https://upload.wikimedia.org/wikipedia/commons/thumb/2/2f/Google_2015_logo.svg/1200px-Google_2015_logo.svg.png");

            Console.WriteLine("\nСтворення локального зображення:");
            
            var localIcon = new LightImageNode("C:/Users/Администратор/Desktop/КПЗ/Лаб_4/Pictures/123.png");
          
        
            var divType = new ElementType("div", DisplayType.Block, ClosingType.Normal);
            var container = new LightElementNode(divType);

            container.AddChild(googleLogo);
            container.AddChild(localIcon);

            Console.WriteLine("\n=== ФІНАЛЬНА ВЕРСТКА ===");
            Console.WriteLine(container.OuterHTML());

            Console.ReadKey();
        }
    }
}