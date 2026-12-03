using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
    public class NoiseGeneratorTests
    {
        [Fact]
        public void Generate_FixedSeed_IsRepeatableAndBounded()
        {
            var g = new NoiseGenerator(3, () => new Random(42));
            var p = new SamplingParameters(100, 10);
            var a = g.Generate(p);
            var b = g.Generate(p);
            AssertSignal.Equal(a.Data, b.Data, 0);
            Assert.All(a.Data, x => Assert.InRange(x, -3f, 3f));
        }
        [Fact]
        public void Create_NegativeRange_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>("range", () => SignalGeneratorFactory.Create(new NoiseParameters { Range = -1 }));
        }
        [Fact]
        public void Generate_DefaultSource_Works()
        {
            var y = SignalGeneratorFactory.Create(new NoiseParameters { Range = 0 }).Generate(new SamplingParameters(10, 1));
            Assert.All(y.Data, x => Assert.Equal(0f, x));
        }
    }
}
