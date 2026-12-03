using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
    internal static class AssertSignal
    {
        public static void Equal(float[] expected, float[] actual, float tolerance = 1e-5f)
        {
            Assert.NotNull(actual);
            Assert.Equal(expected.Length, actual.Length);
            for (int i = 0; i < expected.Length; i++)
                Assert.True(Math.Abs((double)expected[i] - actual[i]) <= tolerance, $"Индекс {i}: ожидалось {expected[i]:R}, получено {actual[i]:R}, допуск {tolerance:R}");
        }
    }
}
