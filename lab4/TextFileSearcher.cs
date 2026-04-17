using System;
using System.IO;

namespace lab4 {
  public class TextFileSearcher {
    public void Search(string directoryPath, string keyword) {
      if (!Directory.Exists(directoryPath)) {
        Console.WriteLine("Папка не найдена.");
        return;
      }

      string[] files = Directory.GetFiles(directoryPath, "*.txt");

      bool foundAny = false;

      for (int fileIndex = 0; fileIndex < files.Length; ++fileIndex) {
        string filePath = files[fileIndex];
        string content = File.ReadAllText(filePath);

        // Проверяет Contains (выводит, где найдено совпадение)
        if (content.Contains(keyword)) {
          Console.WriteLine("Найдено в файле: " + filePath);
          foundAny = true;
        }
      }

      if (!foundAny) {
        Console.WriteLine("Совпадений не найдено.");
      }
    }
  }
}
