using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
public sealed class SquareParameters : GeneratorParameters
{
 public float Period {get;set;}
 public float Phase {get;set;}
 public float Amplitude {get;set;}
 public float DutyCycle {get;set;}
}
}
