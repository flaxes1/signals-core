using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
    public class SamplingParametersTests
    {
        [Fact]
        public void SampleCount_TwoSecondsAt100Hz_Is200()
        {
            var p = new SamplingParameters(100, 2);
            Assert.Equal(200, p.SampleCount);
            Assert.Equal(0.25f, p.TimeAt(25));
        }
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(float.NaN)]
        [InlineData(float.PositiveInfinity)]
        public void Constructor_InvalidRate_Throws(float f)
        {
            Assert.Throws<ArgumentOutOfRangeException>("samplingRate", () => new SamplingParameters(f, 2));
        }
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_InvalidDuration_Throws(float d)
        {
            Assert.Throws<ArgumentOutOfRangeException>("duration", () => new SamplingParameters(100, d));
        }
        [Theory]
        [InlineData(-1)]
        [InlineData(200)]
        public void TimeAt_InvalidIndex_Throws(int i)
        {
            Assert.Throws<ArgumentOutOfRangeException>("index", () => new SamplingParameters(100, 2).TimeAt(i));
        }
    }
}
