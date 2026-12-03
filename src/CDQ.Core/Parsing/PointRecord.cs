namespace Cdq.Core.Parsing
{
    /// <summary>
    /// One survey point read from a "Name X Y Z" text file.
    /// The original name and the original coordinate tokens are preserved
    /// so that CDQ never rewrites a point differently from the source.
    /// </summary>
    public sealed class PointRecord
    {
        public string Name { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public string RawX { get; set; }
        public string RawY { get; set; }
        public string RawZ { get; set; }
        public int SourceLine { get; set; }

        public PointRecord Clone()
        {
            return new PointRecord
            {
                Name = Name,
                X = X,
                Y = Y,
                Z = Z,
                RawX = RawX,
                RawY = RawY,
                RawZ = RawZ,
                SourceLine = SourceLine
            };
        }
    }
}
