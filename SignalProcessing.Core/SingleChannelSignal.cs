using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
public class SingleChannelSignal
{
    public SingleChannelSignal(float[] data, float frequency)
    {
        if (data == null) throw new ArgumentNullException(nameof(data));
        if (!(frequency > 0) || float.IsInfinity(frequency)) throw new ArgumentOutOfRangeException(nameof(frequency));
        Data = data; Frequency = frequency;
    }
    public float[] Data { get; }
    public float Frequency { get; }
    public float[] TimeTick { get { var t = new float[Data.Length]; for (int i=0;i<t.Length;i++) t[i]=i/Frequency; return t; } }
}
}
