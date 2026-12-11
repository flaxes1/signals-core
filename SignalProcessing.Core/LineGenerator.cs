using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
public sealed class LineGenerator : ISignalGenerator
{
 private readonly float k;
 private readonly float b;

 public LineGenerator(float k,float b){GeneratorGuard.Finite(k,nameof(k));GeneratorGuard.Finite(b,nameof(b));this.k=k;this.b=b;}
 public SingleChannelSignal Generate(SamplingParameters sampling)
 {
  if(sampling==null)throw new ArgumentNullException(nameof(sampling));
  
  var data=new float[sampling.SampleCount];
  for(int i=0;i<data.Length;i++){double t=sampling.TimeAt(i);data[i]=(float)(k*t+b);}
  return new SingleChannelSignal(data,sampling.SamplingRate);
 }
}
}
