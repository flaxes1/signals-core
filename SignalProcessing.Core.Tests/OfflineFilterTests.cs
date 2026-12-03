using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
public class OfflineFilterTests
{
 [Fact] public void Filter_ConstantSignal_ReturnsSameConstant() { AssertSignal.Equal(new float[]{5,5,5,5,5},OfflineFilter.Filter(new float[]{5,5,5,5,5},3)); }
}
}
