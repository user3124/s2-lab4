using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;

namespace lab4 {
  // Класс Originator (объект, состояние которого хотим сохранить)
  public class TextFile {
    public string Content { get; set; }

    public TextFile() {
      Content = "";
    }

    public void LoadFromFile(string path) {
      if (File.Exists(path)) {
        Content = File.ReadAllText(path);
      } else {
        Console.WriteLine("Файл не найден.");
      }
    }

    public void SaveToFile(string path) {
      File.WriteAllText(path, Content);
    }

    // Создаем снимок текущего состояния объекта
    public TextMemento SaveState() {
      return new TextMemento(Content);
    }

    // Восстановливаем состояние из снимка
    public void RestoreState(TextMemento memento) {
      Content = memento.SavedContent;
    }

    // Сериализация в XML
    public void SaveXml(string path) {
      XmlSerializer serializer = new XmlSerializer(typeof(TextFile));
      using (FileStream stream = new FileStream(path, FileMode.Create)) {
        serializer.Serialize(stream, this);
      }
    }

    public static TextFile LoadXml(string path) {
      XmlSerializer serializer = new XmlSerializer(typeof(TextFile));

      using (FileStream stream = new FileStream(path, FileMode.Open)) {
        return (TextFile)serializer.Deserialize(stream);
      }
    }

    // Бинарная сериализация (превращает объект в байты, нечитаемый)
    public void SaveBinary(string path) {
      BinaryFormatter formatter = new BinaryFormatter();

      using (FileStream stream = new FileStream(path, FileMode.Create)) {
        formatter.Serialize(stream, this);
      }
    }

    public static TextFile LoadBinary(string path) {
      BinaryFormatter formatter = new BinaryFormatter();

      using (FileStream stream = new FileStream(path, FileMode.Open)) {
        return (TextFile)formatter.Deserialize(stream);
      }
    }
  }
}
