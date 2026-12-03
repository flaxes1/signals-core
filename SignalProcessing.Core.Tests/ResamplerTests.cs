using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
    public class ResamplerTests
    {
        private static SingleChannelSignal R(float[] x, float f, float next)
        {
            return Resampler.Resample(new SingleChannelSignal(x, f), next);
        }
        [Fact]
        public void Resample_SameFrequency_ReturnsCopy()
        {
            var x = new float[] { 1, 2, 3 };
            var y = R(x, 100, 100);
            AssertSignal.Equal(x, y.Data);
            Assert.NotSame(x, y.Data);
        }
        [Fact]
        public void Resample_Upsample_Interpolates()
        {
            var y = R(new float[] { 0, 2, 4, 8 }, 1, 2);
            AssertSignal.Equal(new float[] { 0, 1, 2, 3, 4, 6, 8 }, y.Data);
            Assert.Equal(2f, y.Frequency);
        }
        [Fact]
        public void Resample_Downsample_SelectsPoints()
        {
            AssertSignal.Equal(new float[] { 0, 2, 4 }, R(new float[] { 0, 1, 2, 3, 4 }, 2, 1).Data);
        }
        [Fact]
        public void Resample_FractionalRatio_Interpolates()
        {
            AssertSignal.Equal(new float[] { 0, 4.5f, 9 }, R(new float[] { 0, 3, 6, 9 }, 3, 2).Data);
        }
        [Fact]
        public void Resample_Line_RemainsLine()
        {
            var x = Enumerable.Range(0, 100).Select(i => 2 * (i / 100f) + 1).ToArray();
            var y = R(x, 100, 37);
            for (int j = 0; j < y.Data.Length; j++)
                Assert.True(Math.Abs(y.Data[j] - (2 * j / 37.0 + 1)) < 1e-4);
        }
        [Fact]
        public void Resample_SingleSample_RemainsSingle()
        {
            AssertSignal.Equal(new float[] { 7 }, R(new float[] { 7 }, 100, 37).Data);
        }
        [Fact]
        public void Resample_Empty_RemainsEmpty()
        {
            var y = R(new float[0], 100, 37);
            Assert.Empty(y.Data);
            Assert.Equal(37f, y.Frequency);
        }
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(float.NaN)]
        [InlineData(float.PositiveInfinity)]
        public void Resample_InvalidFrequency_Throws(float f)
        {
            Assert.Throws<ArgumentOutOfRangeException>("newFrequency", () => R(new float[] { 1 }, 100, f));
        }
        [Fact]
        public void Resample_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>("signal", () => Resampler.Resample(null, 100));
        }
    }
}
