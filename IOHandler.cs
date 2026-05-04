using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Project1
{
    public static class IOHandler
    {
        public static Rectangle GetRectangle()
        {
            return new Rectangle(
                GetDouble("xmin: "),
                GetDouble("ymin: "),
                GetDouble("xmax: "),
                GetDouble("ymax: ")
            );
        }

        public static Segment GetSegment()
        {
            return new Segment(
                new Point(GetDouble("x1: "), GetDouble("y1: ")),
                new Point(GetDouble("x2: "), GetDouble("y2: "))
            );
        }

        public static string GetFileNameForInput()
        {
            Console.Write("Файл: ");
            return Console.ReadLine();
        }

        public static string GetFileNameForOutput()
        {
            Console.Write("Сохранить в: ");
            return Console.ReadLine();
        }

        public static (Rectangle, Segment) ReadData(string path)
        {
            var l = File.ReadAllLines(path);

            return (
                new Rectangle(
                    double.Parse(l[0]),
                    double.Parse(l[1]),
                    double.Parse(l[2]),
                    double.Parse(l[3])
                ),
                new Segment(
                    new Point(double.Parse(l[4]), double.Parse(l[5])),
                    new Point(double.Parse(l[6]), double.Parse(l[7]))
                )
            );
        }

        public static void WriteInput(string path, Rectangle r, Segment s)
        {
            File.WriteAllText(path,
                $"{r.Xmin}\n{r.Ymin}\n{r.Xmax}\n{r.Ymax}\n" +
                $"{s.Start.X}\n{s.Start.Y}\n{s.End.X}\n{s.End.Y}");
        }

        public static void WriteResult(string path, List<Point> pts)
        {
            string text = pts.Count == 0 ? "Нет пересечений" : "";

            foreach (var p in pts)
                text += $"({p.X}; {p.Y})\n";

            File.WriteAllText(path, text);
        }

        public static void PrintResult(List<Point> pts)
        {
            if (pts.Count == 0)
                Console.WriteLine("Нет пересечений");
            else
                foreach (var p in pts)
                    Console.WriteLine($"({Math.Round(p.X, 2)}; {Math.Round(p.Y, 2)})");
        }

        public static string GetLine() => Console.ReadLine();

        public static double GetDouble(string msg)
        {
            while (true)
            {
                Console.Write(msg);
                string s = Console.ReadLine().Replace(',', '.');

                if (double.TryParse(s, NumberStyles.Any,
                    CultureInfo.InvariantCulture, out double v))
                    return v;

                Console.WriteLine("Ошибка!");
            }
        }

        public static bool YesOrNo(string msg)
        {
            Console.Write(msg + " y/n: ");
            return Console.ReadLine().ToLower() == "y";
        }

        public static bool CheckForEnterKey()
        {
            return Console.ReadKey().Key == ConsoleKey.Enter;
        }

        public static void PrintFullPath(string path)
        {
            Console.WriteLine(Path.GetFullPath(path));
        }
    }
}