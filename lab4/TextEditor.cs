using System;

namespace lab4 {
  public class TextEditor {
    private TextFile _textFile;
    private TextHistory _history;

    public TextEditor() {
      _textFile = new TextFile();
      _history = new TextHistory();
    }

    public void Load(string path) {
      _textFile.LoadFromFile(path);
    }

    public void Save(string path) {
      _textFile.SaveToFile(path);
    }

    public void Edit() {
      Console.WriteLine("Введите новый текст:");

      // TextEditor обращается к TextFile и просит сделать снимок состояния
      // TextFile создает Memento и передает в TextHistory
      _history.Save(_textFile.SaveState());

      // Изменяем состояние внутри TextFile
      string newContent = Console.ReadLine();
      _textFile.Content = newContent;
    }

    public void Show() {
      Console.WriteLine("Текущий текст:");
      Console.WriteLine(_textFile.Content);
    }

    // Получаем последний сохраненный снимок из истории
    public void Undo() {
      TextMemento memento = _history.Undo();

      if (memento != null) {
        _textFile.RestoreState(memento);
        Console.WriteLine("Откат выполнен.");
      } else {
        Console.WriteLine("Нет сохранённых состояний.");
      }
    }

    public void SaveXml(string path) {
      _textFile.SaveXml(path);
    }

    public void LoadXml(string path) {
      _textFile = TextFile.LoadXml(path);
    }

    public void SaveBinary(string path) {
      _textFile.SaveBinary(path);
    }

    public void LoadBinary(string path) {
      _textFile = TextFile.LoadBinary(path);
    }
  }
}