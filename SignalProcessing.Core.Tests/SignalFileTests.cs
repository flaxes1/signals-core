using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
    public class SignalFileTests : IDisposable
    {
        private readonly string path = Path.GetTempFileName();
        public void Dispose()
        {
            File.Delete(path);
        }
        [Fact]
        public void WriteRead_RoundTrip()
        {
            var x = new SingleChannelSignal(new float[] { 0.5f, -1.25f, 3, 0.1f }, 250);
            SingleChannelSignalWriter.Write(x, path);
            var y = SingleChannelSignalReader.Read(path);
            Assert.Equal(x.Frequency, y.Frequency);
            AssertSignal.Equal(x.Data, y.Data);
        }
        [Fact]
        public void Read_FrequencyOnly_ReturnsEmptySignal()
        {
            File.WriteAllText(path, "250");
            Assert.Empty(SingleChannelSignalReader.Read(path).Data);
        }
        [Theory]
        [InlineData("", 1)]
        [InlineData("100\n1\nabc", 3)]
        [InlineData("0", 1)]
        public void Read_InvalidFile_ReportsLine(string content, int line)
        {
            File.WriteAllText(path, content);
            var e = Assert.Throws<InvalidDataException>(() => SingleChannelSignalReader.Read(path));
            Assert.Contains(line.ToString(), e.Message);
        }
    }
}
