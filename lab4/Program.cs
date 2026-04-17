using System;

namespace lab4 {
  internal class Program {
    static void Main() {
      TextEditor editor = new TextEditor();
      TextFileSearcher searcher = new TextFileSearcher();

      string currentPath = "";

      while (true) {
        Console.Clear();
        Console.WriteLine("~%~ ТЕКСТОВЫЙ РЕДАКТОР ~%~");
        Console.WriteLine("[1] Открыть файл");
        Console.WriteLine("[2] Показать текст");
        Console.WriteLine("[3] Редактировать");
        Console.WriteLine("[4] Undo");
        Console.WriteLine("[5] Сохранить TXT");
        Console.WriteLine("[6] Сохранить XML");
        Console.WriteLine("[7] Загрузить XML");
        Console.WriteLine("[8] Сохранить Binary");
        Console.WriteLine("[9] Загрузить Binary");
        Console.WriteLine("[10] Индексация (поиск по ключевому слову)");
        Console.WriteLine("[0] Выход");
        Console.Write("Выбор: ");

        string choice = Console.ReadLine();

        switch (choice) {
          case "1": {
              Console.Write("Путь к файлу: ");
              currentPath = Console.ReadLine();
              editor.Load(currentPath);
              break;
            }

          case "2": {
              editor.Show();
              Console.ReadKey();
              break;
            }

          case "3": {
              editor.Edit();
              Console.ReadKey();
              break;
            }

          case "4": {
              editor.Undo();
              Console.ReadKey();
              break;
            }

          case "5": {
              if (currentPath != "") {
                editor.Save(currentPath);
                Console.WriteLine("TXT сохранён.");
              } else {
                Console.WriteLine("Файл не открыт.");
              }

              Console.ReadKey();
              break;
            }

          case "6": {
              Console.Write("XML путь (пример: C:\\temp\\file.xml): ");
              string path = Console.ReadLine();

              try {
                editor.SaveXml(path);
                Console.WriteLine("XML сохранён.");
              } catch (Exception ex) {
                Console.WriteLine("Ошибка сохранения XML: " + ex.Message);
              }

              Console.ReadKey();
              break;
            }

          case "7": {
              Console.Write("XML путь (пример: C:\\temp\\file.xml): ");
              string path = Console.ReadLine();

              try {
                editor.LoadXml(path);
                Console.WriteLine("XML загружен.");
              } catch (Exception ex) {
                Console.WriteLine("Ошибка загрузки XML: " + ex.Message);
              }

              Console.ReadKey();
              break;
            }

          case "8": {
              Console.Write("Binary путь (пример: C:\\temp\\file.bin): ");
              string path = Console.ReadLine();

              try {
                editor.SaveBinary(path);
                Console.WriteLine("Binary сохранён.");
              } catch (Exception ex) {
                Console.WriteLine("Ошибка сохранения Binary: " + ex.Message);
              }

              Console.ReadKey();
              break;
            }

          case "9": {
              Console.Write("Binary путь (пример: C:\\temp\\file.bin): ");
              string path = Console.ReadLine();

              try {
                editor.LoadBinary(path);
                Console.WriteLine("Binary загружен.");
              } catch (Exception ex) {
                Console.WriteLine("Ошибка загрузки Binary: " + ex.Message);
              }

              Console.ReadKey();
              break;
            }

          case "10": {
              Console.Write("Папка: ");
              string dir = Console.ReadLine();

              Console.Write("Ключевое слово: ");
              string keyword = Console.ReadLine();

              searcher.Search(dir, keyword);

              Console.ReadKey();
              break;
            }

          case "0": {
              return;
            }

          default: {
              Console.WriteLine("Неверный ввод.");
              Console.ReadKey();
              break;
            }
        }
      }
    }
  }
}