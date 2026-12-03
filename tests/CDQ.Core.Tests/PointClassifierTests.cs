using Cdq.Core.Classification;
using Xunit;

namespace Cdq.Core.Tests
{
    public class PointClassifierTests
    {
        [Theory]
        [InlineData("UT1", PointFamily.Ut)]
        [InlineData("UT.2", PointFamily.Ut)]
        [InlineData("ut3", PointFamily.Ut)]
        [InlineData("UT", PointFamily.Ut)]
        [InlineData("UT_4", PointFamily.Ut)]
        [InlineData("BT1", PointFamily.Bt)]
        [InlineData("BT.2", PointFamily.Bt)]
        [InlineData("bt", PointFamily.Bt)]
        [InlineData("SA1", PointFamily.Sa)]
        [InlineData("SA.2", PointFamily.Sa)]
        [InlineData("sa-3", PointFamily.Sa)]
        [InlineData("AX1", PointFamily.Other)]
        [InlineData("UTILE", PointFamily.Other)]
        [InlineData("P1", PointFamily.Other)]
        [InlineData("", PointFamily.Other)]
        [InlineData(null, PointFamily.Other)]
        public void ClassifiesByPrefix(string name, PointFamily expected)
        {
            Assert.Equal(expected, PointClassifier.Classify(name));
        }
    }
}
