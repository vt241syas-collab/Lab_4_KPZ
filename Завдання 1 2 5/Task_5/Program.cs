using System;
using System.Collections.Generic;

namespace DesignPatterns.Memento
{

    public class DocumentMemento
    {
        public string Content { get; }

        public DocumentMemento(string content)
        {
            Content = content;
        }
    }

   
    public class TextDocument
    {
        private string _content = string.Empty;

        public string Content
        {
            get => _content;
            set
            {
                _content = value;
                Console.WriteLine($"[Документ] Текст оновлено: \"{_content}\"");
            }
        }

      
        public DocumentMemento Save()
        {
            Console.WriteLine("[Документ] Створення знімка стану...");
            return new DocumentMemento(_content);
        }

 
        public void Restore(DocumentMemento memento)
        {
            _content = memento.Content;
            Console.WriteLine($"[Документ] Стан відновлено. Поточний текст: \"{_content}\"");
        }
    }

    
    public class TextEditor
    {
        private TextDocument _document;
        private Stack<DocumentMemento> _history;

        public TextEditor(TextDocument document)
        {
            _document = document;
            _history = new Stack<DocumentMemento>();
        }

      
        public void Write(string text)
        {
    
            _history.Push(_document.Save());
            _document.Content += text;
        }


        public void Undo()
        {
            if (_history.Count > 0)
            {
                Console.WriteLine("\n[Редактор] Виклик команди Undo...");
             
                var previousState = _history.Pop();
             
                _document.Restore(previousState);
            }
            else
            {
                Console.WriteLine("\n[Редактор] Немає збережених станів для скасування.");
            }
        }

        public void PrintCurrentState()
        {
            Console.WriteLine($"\n-> Поточний стан редактора: \"{_document.Content}\"\n");
        }
    }

  
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var document = new TextDocument();
            var editor = new TextEditor(document);

            Console.WriteLine("=== ТЕСТУВАННЯ ПАТЕРНУ МЕМЕНТО (Text Editor) ===\n");

           
            editor.Write("Привіт, ");
            editor.Write("світе! ");
            editor.Write("Це патерн ");
            editor.Write("Мементо.");

            editor.PrintCurrentState();

            editor.Undo(); 
            editor.Undo(); 

            editor.PrintCurrentState();

          
            Console.WriteLine("=== Додаємо новий текст після скасування ===");
            editor.Write("Стратегія.");

            editor.PrintCurrentState();

            Console.ReadKey();
        }
    }
}