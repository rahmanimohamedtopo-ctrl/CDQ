using Cdq.Core.Geometry;

namespace Cdq.Core.Axis
{
    public sealed class ProjectionResult
    {
        public bool Success { get; set; }
        public double Station { get; set; }
        public double Offset { get; set; }
        public double Distance { get; set; }
        public int SegmentIndex { get; set; }
        public double T { get; set; }
        public bool BeyondStart { get; set; }
        public bool BeyondEnd { get; set; }
        public Point2D ProjectedPoint { get; set; }
        public string Message { get; set; }

        public bool IsBeyondAxis
        {
            get { return BeyondStart || BeyondEnd; }
        }
    }
}
