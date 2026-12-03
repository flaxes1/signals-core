using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
    public class SignalOperationsTests
    {
        private static SingleChannelSignal S(float[] x, float f = 100)
        {
            return new SingleChannelSignal(x, f);
        }
        [Fact]
        public void Sum_DifferentLengths_PadsZeros()
        {
            var y = SignalOperations.Sum(new[] { S(new float[] { 1, 2, 3 }), S(new float[] { 10, 20 }) });
            AssertSignal.Equal(new float[] { 11, 22, 3 }, y.Data);
            Assert.Equal(100f, y.Frequency);
        }
        [Fact]
        public void Concat_PreservesOrder()
        {
            AssertSignal.Equal(new float[] { 1, 2, 3 }, SignalOperations.Concat(new[] { S(new float[] { 1, 2 }), S(new float[] { 3 }) }).Data);
        }
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Operations_DifferentFrequencies_Throw(bool concat)
        {
            var x = new[] { S(new float[] { 1 }, 100), S(new float[] { 2 }, 200) };
            var e = Assert.Throws<ArgumentException>(() => Apply(concat, x));
            Assert.Contains("100", e.Message);
            Assert.Contains("200", e.Message);
        }
        private static SingleChannelSignal Apply(bool concat, IReadOnlyList<SingleChannelSignal> x)
        {
            return concat ? SignalOperations.Concat(x) : SignalOperations.Sum(x);
        }
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Operations_Empty_Throw(bool c)
        {
            Assert.Throws<ArgumentException>(() => Apply(c, new SingleChannelSignal[0]));
        }
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Operations_Null_Throw(bool c)
        {
            Assert.Throws<ArgumentNullException>(() => Apply(c, null));
        }
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void Operations_NullElement_Throw(bool c)
        {
            Assert.Throws<ArgumentNullException>(() => Apply(c, new SingleChannelSignal[] { S(new float[] { 1 }), null }));
        }
        [Fact]
        public void Sum_DoesNotMutateInputs()
        {
            var a = S(new float[] { 1, 2 });
            var b = S(new float[] { 3 });
            var y = SignalOperations.Sum(new[] { a, b });
            AssertSignal.Equal(new float[] { 1, 2 }, a.Data);
            AssertSignal.Equal(new float[] { 3 }, b.Data);
            Assert.NotSame(a.Data, y.Data);
            Assert.NotSame(b.Data, y.Data);
        }
    }
}
