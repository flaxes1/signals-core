using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
public sealed class SineGenerator : ISignalGenerator
{
 private readonly float period;
 private readonly float phase;
 private readonly float amplitude;

 public SineGenerator(float period,float phase,float amplitude){GeneratorGuard.Positive(period,nameof(period));GeneratorGuard.Finite(phase,nameof(phase));GeneratorGuard.Finite(amplitude,nameof(amplitude));this.period=period;this.phase=phase;this.amplitude=amplitude;}
 public SingleChannelSignal Generate(SamplingParameters sampling)
 {
  if(sampling==null)throw new ArgumentNullException(nameof(sampling));
  
  var data=new float[sampling.SampleCount];
  for(int i=0;i<data.Length;i++){double t=sampling.TimeAt(i);data[i]=(float)(amplitude*Math.Sin(2*Math.PI/period*(t-phase)));}
  return new SingleChannelSignal(data,sampling.SamplingRate);
 }
}
}
