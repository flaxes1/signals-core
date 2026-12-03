using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
    public class OfflineFilterTests
    {
        [Fact]
        public void Filter_ConstantSignal_ReturnsSameConstant()
        {
            AssertSignal.Equal(new float[] { 5, 5, 5, 5, 5 }, OfflineFilter.Filter(new float[] { 5, 5, 5, 5, 5 }, 3));
        }
        [Fact]
        public void Filter_Ramp_RepeatsEdges()
        {
            AssertSignal.Equal(new float[] { 4f / 3, 2, 3, 4, 14f / 3 }, OfflineFilter.Filter(new float[] { 1, 2, 3, 4, 5 }, 3));
        }
        [Fact]
        public void Filter_Impulse_SpreadsAcrossWindow()
        {
            AssertSignal.Equal(new float[] { 0, 0, 1f / 3, 1f / 3, 1f / 3, 0, 0 }, OfflineFilter.Filter(new float[] { 0, 0, 0, 1, 0, 0, 0 }, 3));
        }
        [Fact]
        public void Filter_WindowOne_ReturnsCopy()
        {
            var x = new float[] { 1, 2, 3 };
            var y = OfflineFilter.Filter(x, 1);
            AssertSignal.Equal(x, y);
            Assert.NotSame(x, y);
        }
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(4)]
        public void Filter_InvalidWindow_Throws(int n)
        {
            Assert.Throws<ArgumentOutOfRangeException>("windowSize", () => OfflineFilter.Filter(new float[] { 1 }, n));
        }
        [Fact]
        public void Filter_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>("data", () => OfflineFilter.Filter(null, 3));
        }
        [Fact]
        public void Filter_Empty_ReturnsEmpty()
        {
            Assert.Empty(OfflineFilter.Filter(new float[0], 3));
        }
        [Fact]
        public void Filter_DoesNotMutateInput()
        {
            var x = new float[] { 1, 2, 3 };
            var copy = (float[])x.Clone();
            OfflineFilter.Filter(x, 3);
            AssertSignal.Equal(copy, x);
        }
    }
}
