using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
    public class SingleChannelSignalTests
    {
        [Fact]
        public void Constructor_NullData_Throws()
        {
            Assert.Throws<ArgumentNullException>("data", () => new SingleChannelSignal(null, 100));
        }
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(float.NaN)]
        [InlineData(float.PositiveInfinity)]
        public void Constructor_InvalidFrequency_Throws(float f)
        {
            Assert.Throws<ArgumentOutOfRangeException>("frequency", () => new SingleChannelSignal(new float[0], f));
        }
    }
}
