using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
    public class SquareGeneratorTests
    {
        [Fact]
        public void Generate_HalfDuty_HasTwoLevels()
        {
            var y = SignalGeneratorFactory.Create(new SquareParameters { Period = 1, Amplitude = 2, DutyCycle = 0.5f }).Generate(new SamplingParameters(4, 1));
            AssertSignal.Equal(new float[] { 2, 2, -2, -2 }, y.Data);
        }
        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public void Create_InvalidDuty_Throws(float d)
        {
            Assert.Throws<ArgumentOutOfRangeException>("dutyCycle", () => SignalGeneratorFactory.Create(new SquareParameters { Period = 1, DutyCycle = d }));
        }
    }
}
