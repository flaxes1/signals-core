using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
public sealed class SamplingParameters
{
 public SamplingParameters(float samplingRate,float duration)
 {
  if(!(samplingRate>0)||float.IsInfinity(samplingRate))throw new ArgumentOutOfRangeException(nameof(samplingRate));
  if(!(duration>0)||float.IsInfinity(duration))throw new ArgumentOutOfRangeException(nameof(duration));
  double count=Math.Floor((double)samplingRate*duration+0.5);
  if(count>int.MaxValue)throw new ArgumentOutOfRangeException(nameof(duration),"Слишком много отсчётов.");
  SamplingRate=samplingRate;Duration=duration;SampleCount=(int)count;
 }
 public float SamplingRate {get;}
 public float Duration {get;}
 public int SampleCount {get;}
 public float TimeAt(int index){if(index<0||index>=SampleCount)throw new ArgumentOutOfRangeException(nameof(index));return index/SamplingRate;}
}
}
