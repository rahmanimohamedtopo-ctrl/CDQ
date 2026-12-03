using System;

namespace Cdq.Core.Geometry
{
    public struct Point2D
    {
        public Point2D(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double X { get; private set; }
        public double Y { get; private set; }

        public double DistanceTo(Point2D other)
        {
            double dx = other.X - X;
            double dy = other.Y - Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public override string ToString()
        {
            return X.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + "," +
                   Y.ToString("R", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
