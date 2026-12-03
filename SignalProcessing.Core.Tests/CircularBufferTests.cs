using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
    public class CircularBufferTests
    {
        [Fact]
        public void Constructor_EmptyState()
        {
            var b = new CircularBuffer<int>(4);
            Assert.Equal(4, b.Capacity);
            Assert.Equal(0, b.Count);
            Assert.False(b.IsFull);
            Assert.Empty(b.ToArray());
        }
        [Fact]
        public void Add_PartialBuffer_PreservesOrder()
        {
            var b = new CircularBuffer<int>(4);
            b.Add(10);
            b.Add(20);
            Assert.Equal(2, b.Count);
            Assert.False(b.IsFull);
            Assert.Equal(new[] { 10, 20 }, b.ToArray());
        }
        [Fact]
        public void Add_ExactlyCapacity_IsFull()
        {
            var b = new CircularBuffer<int>(2);
            b.Add(1);
            b.Add(2);
            Assert.True(b.IsFull);
        }
        [Fact]
        public void Add_BeyondCapacity_OldestElementsAreDropped()
        {
            var b = new CircularBuffer<int>(3);
            for (int i = 1; i <= 5; i++)
                b.Add(i);
            Assert.Equal(3, b.Count);
            Assert.Equal(new[] { 3, 4, 5 }, b.ToArray());
            Assert.Equal(3, b[0]);
            Assert.Equal(5, b[2]);
        }
        [Theory]
        [InlineData(-1)]
        [InlineData(2)]
        public void Indexer_OutOfRange_Throws(int i)
        {
            var b = new CircularBuffer<int>(5);
            b.Add(10);
            b.Add(20);
            Assert.Throws<ArgumentOutOfRangeException>(() => b[i]);
        }
        [Fact]
        public void Add_CapacityOne_KeepsLast()
        {
            var b = new CircularBuffer<int>(1);
            b.Add(1);
            b.Add(2);
            b.Add(3);
            Assert.Equal(new[] { 3 }, b.ToArray());
        }
        [Fact]
        public void Add_ManyWraps_KeepsLastSeven()
        {
            var b = new CircularBuffer<int>(7);
            for (int i = 1; i <= 1000; i++)
                b.Add(i);
            Assert.Equal(Enumerable.Range(994, 7), b.ToArray());
        }
        [Fact]
        public void Clear_AfterOverflow_ResetsState()
        {
            var b = new CircularBuffer<int>(2);
            b.Add(1);
            b.Add(2);
            b.Add(3);
            b.Clear();
            Assert.Equal(0, b.Count);
            Assert.False(b.IsFull);
            b.Add(9);
            Assert.Equal(1, b.Count);
            Assert.Equal(9, b[0]);
            Assert.Equal(2, b.Capacity);
        }
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_InvalidCapacity_Throws(int n)
        {
            Assert.Throws<ArgumentOutOfRangeException>("capacity", () => new CircularBuffer<int>(n));
        }
        [Fact]
        public void ToArray_IsIndependent()
        {
            var b = new CircularBuffer<int>(2);
            b.Add(7);
            var x = b.ToArray();
            x[0] = 42;
            Assert.Equal(7, b[0]);
        }
    }
}
