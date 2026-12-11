using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
public interface ISignalGenerator
{
 SingleChannelSignal Generate(SamplingParameters sampling);
}
}
