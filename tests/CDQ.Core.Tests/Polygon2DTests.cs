using Cdq.Core.Geometry;
using Xunit;

namespace Cdq.Core.Tests
{
    public class Polygon2DTests
    {
        private static Polygon2D Square()
        {
            return new Polygon2D(new[]
            {
                new Point2D(0, 0),
                new Point2D(10, 0),
                new Point2D(10, 10),
                new Point2D(0, 10),
                new Point2D(0, 0)
            });
        }

        [Fact]
        public void ComputesAreaAndRemovesClosingDuplicate()
        {
            Polygon2D polygon = Square();
            Assert.Equal(4, polygon.Count);
            Assert.Equal(100, polygon.Area, 6);
            Assert.True(polygon.IsValid);
        }

        [Fact]
        public void ContainsInsideAndBoundaryPoints()
        {
            Polygon2D polygon = Square();
            Assert.True(polygon.Contains(5, 5));
            Assert.True(polygon.Contains(0, 5));
            Assert.False(polygon.Contains(15, 5));
        }

        [Fact]
        public void DegeneratePolygonIsInvalid()
        {
            var polygon = new Polygon2D(new[]
            {
                new Point2D(0, 0),
                new Point2D(1, 1)
            });
            Assert.False(polygon.IsValid);
        }
    }
}
