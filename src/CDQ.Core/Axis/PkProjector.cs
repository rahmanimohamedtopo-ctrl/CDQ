using System;
using System.Collections.Generic;
using Cdq.Core.Geometry;
using Cdq.Core.Parsing;

namespace Cdq.Core.Axis
{
    /// <summary>
    /// Projects survey points on the real project axis and computes the
    /// cumulative station (PK) by arc length along that axis.
    /// It never uses the straight-line distance between points nor X alone.
    /// </summary>
    public static class PkProjector
    {
        public static ProjectionResult Project(AxisPath axis, double x, double y)
        {
            var result = new ProjectionResult { Success = false };

            if (axis == null || axis.Segments.Count == 0)
            {
                result.Message = "Axe invalide.";
                return result;
            }

            double bestDistance = double.MaxValue;

            foreach (AxisSegment segment in axis.Segments)
            {
                double dx = segment.End.X - segment.Start.X;
                double dy = segment.End.Y - segment.Start.Y;
                double lengthSquared = dx * dx + dy * dy;

                if (lengthSquared <= AxisPath.Eps)
                    continue;

                double rawT =
                    ((x - segment.Start.X) * dx +
                     (y - segment.Start.Y) * dy) / lengthSquared;

                double clampedT = rawT < 0 ? 0 : (rawT > 1 ? 1 : rawT);
                Point2D projected = segment.PointAt(clampedT);
                double distance = projected.DistanceTo(new Point2D(x, y));

                if (distance >= bestDistance)
                    continue;

                double length = Math.Sqrt(lengthSquared);
                bestDistance = distance;

                result.Success = true;
                result.Station = segment.StartStation + clampedT * segment.Length;
                result.Distance = distance;
                result.SegmentIndex = segment.Index;
                result.T = rawT;
                result.BeyondStart = rawT < 0;
                result.BeyondEnd = rawT > 1;
                result.ProjectedPoint = projected;
                result.Offset =
                    (dx * (y - segment.Start.Y) -
                     dy * (x - segment.Start.X)) / length;
            }

            if (!result.Success)
                result.Message = "Projection impossible sur l'axe.";

            return result;
        }

        public static StationRange ComputeStationRange(
            AxisPath axis,
            IEnumerable<PointRecord> points)
        {
            var range = new StationRange
            {
                Points = new List<PointProjection>(),
                IsValid = false
            };

            if (axis == null || axis.Segments.Count == 0)
            {
                range.Message = "Aucun axe valide.";
                return range;
            }

            if (points == null)
            {
                range.Message = "Aucun point à projeter.";
                return range;
            }

            double min = double.MaxValue;
            double max = double.MinValue;

            foreach (PointRecord point in points)
            {
                if (point == null)
                    continue;

                ProjectionResult projection = Project(axis, point.X, point.Y);
                if (!projection.Success)
                    continue;

                var item = new PointProjection
                {
                    Name = point.Name,
                    X = point.X,
                    Y = point.Y,
                    Z = point.Z,
                    Station = projection.Station,
                    Offset = projection.Offset,
                    BeyondStart = projection.BeyondStart,
                    BeyondEnd = projection.BeyondEnd
                };

                range.Points.Add(item);
                range.Count++;

                if (projection.Station < min) min = projection.Station;
                if (projection.Station > max) max = projection.Station;
            }

            if (range.Count == 0)
            {
                range.Message = "Aucun point projeté sur l'axe.";
                return range;
            }

            range.Start = min;
            range.End = max;
            range.IsValid = true;
            range.Message = "PK calculés sur " + range.Count + " point(s).";
            return range;
        }
    }
}
