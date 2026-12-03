using System.Collections.Generic;
using Cdq.Core.Axis;
using Cdq.Core.Parsing;
using Xunit;

namespace Cdq.Core.Tests
{
    public class AxisProjectionTests
    {
        private static AxisPath StraightAxis()
        {
            return AxisPath.Create(new[]
            {
                new AxisVertex(0, 0, 0),
                new AxisVertex(100, 0, 0)
            }, 0);
        }

        [Fact]
        public void ProjectsPointOnAxisAtCumulativeDistance()
        {
            ProjectionResult result = PkProjector.Project(StraightAxis(), 40, 5);

            Assert.True(result.Success);
            Assert.Equal(40, result.Station, 6);
            Assert.Equal(5, result.Distance, 6);
            Assert.Equal(5, result.Offset, 6);
            Assert.False(result.IsBeyondAxis);
        }

        [Fact]
        public void UsesMultiSegmentArcLengthNotStraightLine()
        {
            var axis = AxisPath.Create(new[]
            {
                new AxisVertex(0, 0, 0),
                new AxisVertex(100, 0, 0),
                new AxisVertex(100, 100, 0)
            }, 0);

            ProjectionResult result = PkProjector.Project(axis, 105, 50);

            Assert.True(result.Success);
            Assert.Equal(150, result.Station, 6);
            Assert.Equal(5, result.Distance, 6);
        }

        [Fact]
        public void StationStartsAtConfiguredPk()
        {
            var axis = AxisPath.Create(new[]
            {
                new AxisVertex(0, 0, 0),
                new AxisVertex(10, 0, 0)
            }, 1000);

            ProjectionResult result = PkProjector.Project(axis, 5, 0);
            Assert.Equal(1005, result.Station, 6);
            Assert.Equal(1000, axis.StartStation, 6);
            Assert.Equal(1010, axis.EndStation, 6);
        }

        [Fact]
        public void MarksPointBeyondAxisEnds()
        {
            var axis = StraightAxis();
            ProjectionResult before = PkProjector.Project(axis, -10, 0);
            ProjectionResult after = PkProjector.Project(axis, 110, 0);

            Assert.True(before.BeyondStart);
            Assert.Equal(0, before.Station, 6);
            Assert.True(after.BeyondEnd);
            Assert.Equal(100, after.Station, 6);
        }

        [Fact]
        public void StationRangeUsesProjectedMinAndMax()
        {
            var points = new List<PointRecord>
            {
                new PointRecord { Name = "UT1", X = 20, Y = 3, Z = 0 },
                new PointRecord { Name = "UT2", X = 80, Y = -2, Z = 0 },
                new PointRecord { Name = "UT3", X = 50, Y = 0, Z = 0 }
            };

            StationRange range = PkProjector.ComputeStationRange(
                StraightAxis(), points);

            Assert.True(range.IsValid);
            Assert.Equal(20, range.Start, 6);
            Assert.Equal(80, range.End, 6);
            Assert.Equal(3, range.Count);
        }

        [Fact]
        public void RejectsAxisWithOneVertex()
        {
            Assert.Throws<System.ArgumentException>(() =>
                AxisPath.Create(new[] { new AxisVertex(0, 0, 0) }));
        }
    }
}
