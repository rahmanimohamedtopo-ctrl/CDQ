using System.Linq;
using Cdq.Core.Parsing;
using Xunit;

namespace Cdq.Core.Tests
{
    public class TxtPointParserTests
    {
        [Fact]
        public void ParsesNameXyzAndPreservesOriginalTokens()
        {
            var result = TxtPointParser.ParseLines(new[]
            {
                "UT1 100.000 200.500 12.345",
                "BT.2 101,25 201,75 11,5",
                "SA3\t102 202 10"
            });

            Assert.Equal(3, result.Points.Count);
            Assert.Equal("UT1", result.Points[0].Name);
            Assert.Equal(100.0, result.Points[0].X);
            Assert.Equal("100.000", result.Points[0].RawX);
            Assert.Equal("BT.2", result.Points[1].Name);
            Assert.Equal(101.25, result.Points[1].X, 6);
            Assert.Equal("101,25", result.Points[1].RawX);
            Assert.Equal("SA3", result.Points[2].Name);
        }

        [Fact]
        public void KeepsDuplicateNamesInsteadOfMerging()
        {
            var result = TxtPointParser.ParseLines(new[]
            {
                "UT1 1 2 3",
                "UT1 4 5 6"
            });

            Assert.Equal(2, result.Points.Count);
            Assert.Contains(result.Messages, m => m.Severity == ParseSeverity.Warning);
        }

        [Fact]
        public void ReportsInvalidLineButKeepsValidOnes()
        {
            var result = TxtPointParser.ParseLines(new[]
            {
                "UT1 1 2 3",
                "bad line",
                "BT1 1 2 X",
                "SA1 4 5 6"
            });

            Assert.Equal(2, result.Points.Count);
            Assert.Equal(2, result.ErrorCount);
            Assert.Equal(1, result.Points[0].SourceLine);
            Assert.Equal(4, result.Points[1].SourceLine);
        }

        [Fact]
        public void IgnoresCommentsAndBlankLines()
        {
            var result = TxtPointParser.ParseLines(new[]
            {
                "# comment",
                "",
                "// other",
                "UT1 1 2 3"
            });

            Assert.Single(result.Points);
            Assert.Equal(4, result.Points[0].SourceLine);
        }

        [Fact]
        public void EmptyInputIsAnError()
        {
            var result = TxtPointParser.ParseLines(new string[0]);
            Assert.True(result.HasErrors);
        }

        [Fact]
        public void RejectsNonFiniteCoordinates()
        {
            var result = TxtPointParser.ParseLines(new[] { "UT1 NaN 2 3" });
            Assert.Empty(result.Points);
            Assert.True(result.HasErrors);
        }
    }
}
