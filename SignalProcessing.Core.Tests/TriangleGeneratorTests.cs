using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
    public class TriangleGeneratorTests
    {
        [Fact]
        public void Generate_QuarterPoints_FormTriangle()
        {
            var y = SignalGeneratorFactory.Create(new TriangleParameters { Period = 1, Amplitude = 1 }).Generate(new SamplingParameters(4, 1));
            AssertSignal.Equal(new float[] { -1, 0, 1, 0 }, y.Data);
        }
        [Fact]
        public void Create_InvalidPeriod_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>("period", () => SignalGeneratorFactory.Create(new TriangleParameters { Period = -1 }));
        }
    }
}
