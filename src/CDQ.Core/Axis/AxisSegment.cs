using System;
using Cdq.Core.Geometry;

namespace Cdq.Core.Axis
{
    public sealed class AxisSegment
    {
        public AxisSegment(Point2D start, Point2D end, double startStation, int index)
        {
            Start = start;
            End = end;
            StartStation = startStation;
            Index = index;

            double dx = end.X - start.X;
            double dy = end.Y - start.Y;
            Length = Math.Sqrt(dx * dx + dy * dy);
            EndStation = startStation + Length;
        }

        public Point2D Start { get; private set; }
        public Point2D End { get; private set; }
        public double StartStation { get; private set; }
        public double EndStation { get; private set; }
        public double Length { get; private set; }
        public int Index { get; private set; }

        public Point2D PointAt(double t)
        {
            return new Point2D(
                Start.X + (End.X - Start.X) * t,
                Start.Y + (End.Y - Start.Y) * t);
        }
    }
}
