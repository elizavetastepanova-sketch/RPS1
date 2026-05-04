using System;
using System.Collections.Generic;

namespace Project1
{
    public static class IntersectionSolver
    {
        public static bool CheckIntersection(Rectangle r, Segment s)
        {
            return FindIntersections(r, s).Count > 0;
        }

        public static List<Point> FindIntersections(Rectangle r, Segment s)
        {
            List<Point> res = new List<Point>();

            foreach (var side in r.GetSides())
            {
                if (IntersectSegments(s, side, out Point p))
                    res.Add(p);
            }

            return res;
        }

        public static bool IntersectSegments(Segment a, Segment b, out Point p)
        {
            return GetIntersectionPoint(a, b, out p);
        }

        public static bool GetIntersectionPoint(Segment a, Segment b, out Point p)
        {
            p = new Point();

            double x1 = a.Start.X, y1 = a.Start.Y;
            double x2 = a.End.X, y2 = a.End.Y;
            double x3 = b.Start.X, y3 = b.Start.Y;
            double x4 = b.End.X, y4 = b.End.Y;

            double d = (x1 - x2) * (y3 - y4) - (y1 - y2) * (x3 - x4);

            if (Math.Abs(d) < 1e-6) return false;

            double t = ((x1 - x3) * (y3 - y4) - (y1 - y3) * (x3 - x4)) / d;
            double u = ((x1 - x3) * (y1 - y2) - (y1 - y3) * (x1 - x2)) / d;

            if (t >= 0 && t <= 1 && u >= 0 && u <= 1)
            {
                p = new Point(
                    x1 + t * (x2 - x1),
                    y1 + t * (y2 - y1)
                );
                return true;
            }

            return false;
        }
    }
}