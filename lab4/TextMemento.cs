using System;

namespace lab4 {
  public class TextMemento {
    public string SavedContent { get; private set; }

    public TextMemento(string content) {
      SavedContent = content;
    }
  }
}
