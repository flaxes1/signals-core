using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
public sealed class ExponentialGenerator : ISignalGenerator
{
 private readonly float initialValue;
 private readonly float timeConstant;

 public ExponentialGenerator(float initialValue,float timeConstant){GeneratorGuard.Finite(initialValue,nameof(initialValue));GeneratorGuard.Positive(timeConstant,nameof(timeConstant));this.initialValue=initialValue;this.timeConstant=timeConstant;}
 public SingleChannelSignal Generate(SamplingParameters sampling)
 {
  if(sampling==null)throw new ArgumentNullException(nameof(sampling));
  
  var data=new float[sampling.SampleCount];
  for(int i=0;i<data.Length;i++){double t=sampling.TimeAt(i);data[i]=(float)(initialValue*Math.Exp(-t/timeConstant));}
  return new SingleChannelSignal(data,sampling.SamplingRate);
 }
}
}
