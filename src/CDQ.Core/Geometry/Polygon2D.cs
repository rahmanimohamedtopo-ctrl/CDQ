using System;
using System.Collections.Generic;

namespace Cdq.Core.Geometry
{
    /// <summary>
    /// Simple closed polygon used to validate the calculation boundary.
    /// The polygon is always implicitly closed (last vertex joins first).
    /// </summary>
    public sealed class Polygon2D
    {
        public const double Eps = 1e-9;

        public Polygon2D(IEnumerable<Point2D> vertices)
        {
            Vertices = new List<Point2D>();
            if (vertices != null)
            {
                foreach (Point2D point in vertices)
                    Vertices.Add(point);
            }

            RemoveClosingDuplicate();
        }

        public List<Point2D> Vertices { get; private set; }

        public int Count
        {
            get { return Vertices.Count; }
        }

        public bool IsValid
        {
            get { return Vertices.Count >= 3 && Math.Abs(SignedArea()) > Eps; }
        }

        public double Area
        {
            get { return Math.Abs(SignedArea()); }
        }

        public double SignedArea()
        {
            if (Vertices.Count < 3)
                return 0;

            double sum = 0;
            for (int i = 0; i < Vertices.Count; i++)
            {
                Point2D a = Vertices[i];
                Point2D b = Vertices[(i + 1) % Vertices.Count];
                sum += a.X * b.Y - b.X * a.Y;
            }
            return sum / 2.0;
        }

        public bool Contains(double x, double y)
        {
            if (Vertices.Count < 3)
                return false;

            bool inside = false;
            for (int i = 0, j = Vertices.Count - 1; i < Vertices.Count; j = i++)
            {
                Point2D pi = Vertices[i];
                Point2D pj = Vertices[j];

                if (IsOnSegment(pj, pi, x, y))
                    return true;

                bool intersects = ((pi.Y > y) != (pj.Y > y)) &&
                                  (x < (pj.X - pi.X) * (y - pi.Y) /
                                       (pj.Y - pi.Y) + pi.X);
                if (intersects)
                    inside = !inside;
            }
            return inside;
        }

        public void GetBounds(out double minX, out double minY, out double maxX, out double maxY)
        {
            minX = double.MaxValue;
            minY = double.MaxValue;
            maxX = double.MinValue;
            maxY = double.MinValue;

            foreach (Point2D point in Vertices)
            {
                if (point.X < minX) minX = point.X;
                if (point.Y < minY) minY = point.Y;
                if (point.X > maxX) maxX = point.X;
                if (point.Y > maxY) maxY = point.Y;
            }
        }

        private void RemoveClosingDuplicate()
        {
            if (Vertices.Count < 2)
                return;

            Point2D first = Vertices[0];
            Point2D last = Vertices[Vertices.Count - 1];
            if (first.DistanceTo(last) <= Eps)
                Vertices.RemoveAt(Vertices.Count - 1);
        }

        private static bool IsOnSegment(Point2D a, Point2D b, double x, double y)
        {
            double cross = (b.X - a.X) * (y - a.Y) - (b.Y - a.Y) * (x - a.X);
            if (Math.Abs(cross) > 1e-7)
                return false;

            return x >= Math.Min(a.X, b.X) - Eps &&
                   x <= Math.Max(a.X, b.X) + Eps &&
                   y >= Math.Min(a.Y, b.Y) - Eps &&
                   y <= Math.Max(a.Y, b.Y) + Eps;
        }
    }
}
