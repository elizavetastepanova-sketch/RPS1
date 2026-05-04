namespace Project1
{
    public struct Point
    {
        public double X, Y;

        public Point(double x, double y)
        {
            X = x; Y = y;
        }
    }

    public struct Segment
    {
        public Point Start, End;

        public Segment(Point s, Point e)
        {
            Start = s; End = e;
        }
    }

    public struct Rectangle
    {
        public double Xmin, Ymin, Xmax, Ymax;

        public Rectangle(double xmin, double ymin, double xmax, double ymax)
        {
            Xmin = xmin;
            Ymin = ymin;
            Xmax = xmax;
            Ymax = ymax;
        }

        public Segment[] GetSides()
        {
            Point p1 = new Point(Xmin, Ymin);
            Point p2 = new Point(Xmax, Ymin);
            Point p3 = new Point(Xmax, Ymax);
            Point p4 = new Point(Xmin, Ymax);

            return new Segment[]
            {
                new Segment(p1,p2),
                new Segment(p2,p3),
                new Segment(p3,p4),
                new Segment(p4,p1)
            };
        }
    }
}