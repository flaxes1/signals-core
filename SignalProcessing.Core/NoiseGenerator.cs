using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
public sealed class NoiseGenerator : ISignalGenerator
{
 private readonly float range;
 private readonly Func<Random> randomFactory;
 public NoiseGenerator(float range,Func<Random> randomFactory){GeneratorGuard.Finite(range,nameof(range));if(range<0)throw new ArgumentOutOfRangeException(nameof(range));this.range=range;this.randomFactory=randomFactory??(()=>new Random());}
 public SingleChannelSignal Generate(SamplingParameters sampling)
 {
  if(sampling==null)throw new ArgumentNullException(nameof(sampling));
  var random=randomFactory();if(random==null)throw new InvalidOperationException("Фабрика Random вернула null.");
  var data=new float[sampling.SampleCount];
  for(int i=0;i<data.Length;i++){double t=sampling.TimeAt(i);data[i]=(float)((random.NextDouble()*2-1)*range);}
  return new SingleChannelSignal(data,sampling.SamplingRate);
 }
}
}
