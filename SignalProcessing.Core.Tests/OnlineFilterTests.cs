using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
    public class OnlineFilterTests
    {
        internal static float[] RandomSignal(int count)
        {
            var r = new Random(42);
            return Enumerable.Range(0, count).Select(_ => (float)r.NextDouble()).ToArray();
        }
        [Fact]
        public void Filter_Ramp_PadsWithFirstSample()
        {
            AssertSignal.Equal(new float[] { 1, 4f / 3, 2, 3, 4 }, new OnlineFilter(3).Filter(new float[] { 1, 2, 3, 4, 5 }));
        }
        [Fact]
        public void Filter_TwoChunks_PreservesState()
        {
            var f = new OnlineFilter(3);
            AssertSignal.Equal(new float[] { 1, 4f / 3, 2, 3, 4 }, f.Filter(new float[] { 1, 2 }).Concat(f.Filter(new float[] { 3, 4, 5 })).ToArray());
        }
        [Theory]
        [InlineData(1)]
        [InlineData(7)]
        [InlineData(100)]
        public void Filter_ChunkingDoesNotChangeResult(int size)
        {
            var x = RandomSignal(1000);
            var f = new OnlineFilter(7);
            var y = new List<float>();
            for (int i = 0; i < x.Length; i += size)
                y.AddRange(f.Filter(x.Skip(i).Take(size).ToArray()));
            AssertSignal.Equal(new OnlineFilter(7).Filter(x), y.ToArray());
        }
        [Fact]
        public void Filter_MatchesDelayedOffline()
        {
            var x = RandomSignal(1000);
            var a = new OnlineFilter(7).Filter(x);
            var b = OfflineFilter.Filter(x, 7);
            for (int i = 3; i < x.Length; i++)
                Assert.True(Math.Abs(a[i] - b[i - 3]) < 1e-5);
        }
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_InvalidWindow_Throws(int size)
        {
            Assert.Throws<ArgumentOutOfRangeException>("windowSize", () => new OnlineFilter(size));
        }
        [Fact]
        public void Reset_StartsIndependentSignal()
        {
            var f = new OnlineFilter(3);
            f.Filter(new float[] { 100, 100, 100 });
            f.Reset();
            AssertSignal.Equal(new float[] { 1, 4f / 3, 2, 3, 4 }, f.Filter(new float[] { 1, 2, 3, 4, 5 }));
        }
        [Fact]
        public void Filter_WindowOne_ReturnsInputCopy()
        {
            var x = new float[] { 1, 2, 3, 4, 5 };
            var y = new OnlineFilter(1).Filter(x);
            AssertSignal.Equal(x, y);
            Assert.NotSame(x, y);
        }
        [Fact]
        public void Filter_LongSignal_DoesNotAccumulateError()
        {
            var r = new Random(42);
            var x = Enumerable.Range(0, 200000).Select(_ => (float)(900 + 200 * r.NextDouble())).ToArray();
            var y = new OnlineFilter(7).Filter(x);
            for (int i = 0; i < x.Length; i++)
            {
                double sum = 0;
                for (int j = i - 6; j <= i; j++)
                    sum += x[Math.Max(0, j)];
                Assert.True(Math.Abs(y[i] - sum / 7) <= 1e-3, $"Индекс {i}: ошибка {y[i] - sum / 7}");
            }
        }
        [Fact]
        public void Filter_Empty_DoesNotStartSignal()
        {
            var f = new OnlineFilter(3);
            Assert.Empty(f.Filter(new float[0]));
            AssertSignal.Equal(new float[] { 2 }, f.Filter(new float[] { 2 }));
        }
        [Fact]
        public void Filter_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>("data", () => new OnlineFilter(3).Filter(null));
        }

    }
}
