using System;
using System.Collections.Generic;

namespace Project1
{
    public enum MenuItem
    {
        Exit,
        InputFromConsole,
        InputFromFile,
        SaveInputToFile,
        SaveResultToFile
    }

    public class Menu
    {
        private List<string> menuLines = new List<string>()
        {
            "Выход",
            "Ввод с консоли",
            "Загрузка из файла",
            "Сохранить входные данные",
            "Сохранить результат"
        };

        public Menu(int l, int t) { }

        public MenuItem PrintAndGetChoice()
        {
            int index = 0;
            ConsoleKeyInfo key;

            do
            {
                DisplayMenu(index);
                Console.WriteLine("\n↑ ↓ Enter");

                key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.DownArrow)
                    index = Math.Min(index + 1, menuLines.Count - 1);

                if (key.Key == ConsoleKey.UpArrow)
                    index = Math.Max(index - 1, 0);

                ClearMenuArea();
            }
            while (key.Key != ConsoleKey.Enter);

            return (MenuItem)index;
        }

        private void DisplayMenu(int selected)
        {
            for (int i = 0; i < menuLines.Count; i++)
            {
                if (i == selected)
                    Console.WriteLine("> " + menuLines[i]);
                else
                    Console.WriteLine(menuLines[i]);
            }
        }

        private void ClearMenuArea()
        {
            Console.Clear();
        }
    }
}