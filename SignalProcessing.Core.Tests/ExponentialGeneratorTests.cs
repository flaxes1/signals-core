using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
    public class ExponentialGeneratorTests
    {
        [Fact]
        public void Generate_TimeConstant_DecaysByE()
        {
            var y = SignalGeneratorFactory.Create(new ExponentialParameters { InitialValue = 2, TimeConstant = 1 }).Generate(new SamplingParameters(1, 3));
            AssertSignal.Equal(new float[] { 2, (float)(2 / Math.E), (float)(2 / (Math.E * Math.E)) }, y.Data, 1e-6f);
        }
        [Fact]
        public void Create_ZeroTimeConstant_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>("timeConstant", () => SignalGeneratorFactory.Create(new ExponentialParameters { TimeConstant = 0 }));
        }
    }
}
