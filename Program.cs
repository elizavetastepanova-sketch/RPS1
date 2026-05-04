using System;
using System.Collections.Generic;

namespace Project1
{
    class Program
    {
        static void Main(string[] args)
        {
            Menu menu = new Menu(0, 0);

            Rectangle rect = new Rectangle();
            Segment seg = new Segment();
            List<Point> pts = new List<Point>();

            while (true)
            {
                Console.WriteLine("ЛР №1. Пересечение отрезка с прямоугольником\n");

                switch (menu.PrintAndGetChoice())
                {
                    case MenuItem.InputFromConsole:
                        rect = IOHandler.GetRectangle();
                        seg = IOHandler.GetSegment();
                        pts = IntersectionSolver.FindIntersections(rect, seg);
                        IOHandler.PrintResult(pts);
                        break;

                    case MenuItem.InputFromFile:
                        string path = IOHandler.GetFileNameForInput();
                        (rect, seg) = IOHandler.ReadData(path);
                        pts = IntersectionSolver.FindIntersections(rect, seg);
                        IOHandler.PrintResult(pts);
                        break;

                    case MenuItem.SaveInputToFile:
                        IOHandler.WriteInput(
                            IOHandler.GetFileNameForOutput(),
                            rect, seg);
                        break;

                    case MenuItem.SaveResultToFile:
                        IOHandler.WriteResult(
                            IOHandler.GetFileNameForOutput(),
                            pts);
                        break;

                    case MenuItem.Exit:
                        return;
                }

                Console.WriteLine("\nEnter...");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }
}