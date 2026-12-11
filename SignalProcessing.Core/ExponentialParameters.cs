using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
public sealed class ExponentialParameters : GeneratorParameters
{
 public float InitialValue {get;set;}
 public float TimeConstant {get;set;}
}
}
