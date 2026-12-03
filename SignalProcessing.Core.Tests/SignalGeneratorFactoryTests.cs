using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
    public class SignalGeneratorFactoryTests
    {
        private sealed class FakeParameters : GeneratorParameters
        {
        }
        [Fact]
        public void Create_Sine_ReturnsSine()
        {
            Assert.IsType<SineGenerator>(SignalGeneratorFactory.Create(new SineParameters { Period = 1 }));
        }
        [Fact]
        public void Create_Line_ReturnsLine()
        {
            Assert.IsType<LineGenerator>(SignalGeneratorFactory.Create(new LineParameters()));
        }
        [Fact]
        public void Create_Noise_ReturnsNoise()
        {
            Assert.IsType<NoiseGenerator>(SignalGeneratorFactory.Create(new NoiseParameters()));
        }
        [Fact]
        public void Create_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>("parameters", () => SignalGeneratorFactory.Create(null));
        }
        [Fact]
        public void Create_Unknown_ReportsActualType()
        {
            Assert.Contains("FakeParameters", Assert.Throws<NotSupportedException>(() => SignalGeneratorFactory.Create(new FakeParameters())).Message);
        }
    }
}
