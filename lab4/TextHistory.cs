using System;
using System.Collections.Generic;

namespace lab4 {
  // Класс Caretaker
  public class TextHistory {
    private Stack<TextMemento> _history = new Stack<TextMemento>();

    // Кладет снимок
    public void Save(TextMemento memento) {
      _history.Push(memento);
    }

    // Возвращает последний снимок
    public TextMemento Undo() {
      if (_history.Count > 0) {
        return _history.Pop();
      }

      return null;
    }
  }
}
