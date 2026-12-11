using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
public sealed class TriangleGenerator : ISignalGenerator
{
 private readonly float period;
 private readonly float phase;
 private readonly float amplitude;

 public TriangleGenerator(float period,float phase,float amplitude){GeneratorGuard.Positive(period,nameof(period));GeneratorGuard.Finite(phase,nameof(phase));GeneratorGuard.Finite(amplitude,nameof(amplitude));this.period=period;this.phase=phase;this.amplitude=amplitude;}
 public SingleChannelSignal Generate(SamplingParameters sampling)
 {
  if(sampling==null)throw new ArgumentNullException(nameof(sampling));
  
  var data=new float[sampling.SampleCount];
  for(int i=0;i<data.Length;i++){double t=sampling.TimeAt(i);data[i]=(float)(amplitude*(1-4*Math.Abs(((t-phase)/period-Math.Floor((t-phase)/period))-0.5)));}
  return new SingleChannelSignal(data,sampling.SamplingRate);
 }
}
}
