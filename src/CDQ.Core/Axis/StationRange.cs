using System.Collections.Generic;

namespace Cdq.Core.Axis
{
    public sealed class StationRange
    {
        public StationRange()
        {
            Count = 0;
        }

        public bool IsValid { get; set; }
        public double Start { get; set; }
        public double End { get; set; }
        public int Count { get; set; }
        public string Message { get; set; }

        public double Length
        {
            get { return End - Start; }
        }

        public List<PointProjection> Points { get; set; }
    }

    public sealed class PointProjection
    {
        public string Name { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public double Station { get; set; }
        public double Offset { get; set; }
        public bool BeyondStart { get; set; }
        public bool BeyondEnd { get; set; }
    }
}
