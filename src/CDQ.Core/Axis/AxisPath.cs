using System;
using System.Collections.Generic;
using Cdq.Core.Geometry;

namespace Cdq.Core.Axis
{
    /// <summary>
    /// A project axis made of one or more straight segments.
    /// Curves are flattened into short segments by the AutoCAD layer
    /// (Curve.GetPointAtDist) before being handed to this class.
    /// Stations are cumulative distances along the axis.
    /// </summary>
    public sealed class AxisPath
    {
        public const double Eps = 1e-9;

        private AxisPath(
            List<AxisVertex> vertices,
            List<AxisSegment> segments,
            double startStation)
        {
            Vertices = vertices;
            Segments = segments;
            StartStation = startStation;
            EndStation = segments.Count == 0
                ? startStation
                : segments[segments.Count - 1].EndStation;
        }

        public List<AxisVertex> Vertices { get; private set; }
        public List<AxisSegment> Segments { get; private set; }
        public double StartStation { get; private set; }
        public double EndStation { get; private set; }

        public double Length
        {
            get { return EndStation - StartStation; }
        }

        public static AxisPath Create(
            IEnumerable<AxisVertex> vertices,
            double startStation = 0.0)
        {
            if (vertices == null)
                throw new ArgumentNullException("vertices");

            var cleaned = new List<AxisVertex>();
            foreach (AxisVertex vertex in vertices)
            {
                if (vertex == null)
                    continue;

                if (cleaned.Count > 0)
                {
                    AxisVertex last = cleaned[cleaned.Count - 1];
                    double dx = vertex.X - last.X;
                    double dy = vertex.Y - last.Y;
                    if (Math.Sqrt(dx * dx + dy * dy) <= Eps)
                        continue;
                }

                cleaned.Add(new AxisVertex(vertex.X, vertex.Y, vertex.Z));
            }

            if (cleaned.Count < 2)
            {
                throw new ArgumentException(
                    "Un axe doit contenir au moins deux sommets distincts.",
                    "vertices");
            }

            var segments = new List<AxisSegment>();
            double station = startStation;

            for (int i = 0; i < cleaned.Count - 1; i++)
            {
                var segment = new AxisSegment(
                    new Point2D(cleaned[i].X, cleaned[i].Y),
                    new Point2D(cleaned[i + 1].X, cleaned[i + 1].Y),
                    station,
                    i);

                segments.Add(segment);
                station = segment.EndStation;
            }

            return new AxisPath(cleaned, segments, startStation);
        }

        public AxisVertex FirstVertex
        {
            get { return Vertices[0]; }
        }

        public AxisVertex LastVertex
        {
            get { return Vertices[Vertices.Count - 1]; }
        }
    }
}
