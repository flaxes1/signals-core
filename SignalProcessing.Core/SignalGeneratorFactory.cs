using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
public static class SignalGeneratorFactory
{
 public static ISignalGenerator Create(GeneratorParameters parameters)
 {
  if(parameters==null)throw new ArgumentNullException(nameof(parameters));
  switch(parameters)
  {
   case SineParameters p: return new SineGenerator(p.Period,p.Phase,p.Amplitude);
   case LineParameters p: return new LineGenerator(p.K,p.B);
   case NoiseParameters p: return new NoiseGenerator(p.Range,null);
   case SquareParameters p: return new SquareGenerator(p.Period,p.Phase,p.Amplitude,p.DutyCycle);
   case TriangleParameters p: return new TriangleGenerator(p.Period,p.Phase,p.Amplitude);
   case ExponentialParameters p: return new ExponentialGenerator(p.InitialValue,p.TimeConstant);
   default:throw new NotSupportedException("Неподдерживаемый тип: "+parameters.GetType().Name);
  }
 }
}
}
