using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
public static class SingleChannelSignalWriter
{
 public static void Write(SingleChannelSignal signal,string filePath)
 {
  if(signal==null)throw new ArgumentNullException(nameof(signal));
  foreach(float v in signal.Data)if(float.IsNaN(v)||float.IsInfinity(v))throw new ArgumentException("Отсчёты должны быть конечными.",nameof(signal));
  using(var writer=new StreamWriter(filePath)){writer.WriteLine(signal.Frequency.ToString("R",CultureInfo.InvariantCulture));foreach(float v in signal.Data)writer.WriteLine(v.ToString("R",CultureInfo.InvariantCulture));}
 }
}
}
