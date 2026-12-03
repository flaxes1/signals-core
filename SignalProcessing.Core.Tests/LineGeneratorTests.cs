using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
    public class LineGeneratorTests
    {
        [Fact]
        public void Generate_Line_MatchesFormula()
        {
            var y = SignalGeneratorFactory.Create(new LineParameters { K = 2, B = 1 }).Generate(new SamplingParameters(10, 2));
            for (int i = 0; i < y.Data.Length; i++)
                Assert.True(Math.Abs(y.Data[i] - (2 * i / 10.0 + 1)) < 1e-6);
        }
        [Fact]
        public void Create_NonFiniteSlope_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>("k", () => SignalGeneratorFactory.Create(new LineParameters { K = float.NaN }));
        }
    }
}
