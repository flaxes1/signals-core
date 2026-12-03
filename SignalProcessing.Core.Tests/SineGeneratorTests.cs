using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
    public class SineGeneratorTests
    {
        [Fact]
        public void Generate_QuarterPeriod_HasExpectedValues()
        {
            var g = SignalGeneratorFactory.Create(new SineParameters { Period = 1, Phase = 0, Amplitude = 1 });
            var y = g.Generate(new SamplingParameters(4, 1));
            AssertSignal.Equal(new float[] { 0, 1, 0, -1 }, y.Data, 1e-6f);
        }
        [Fact]
        public void Constructor_ZeroPeriod_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>("period", () => SignalGeneratorFactory.Create(new SineParameters { Period = 0, Amplitude = 1 }));
        }
    }
}
