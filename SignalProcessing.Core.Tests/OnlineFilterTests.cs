using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Xunit;
namespace SignalProcessing.Core.Tests
{
public class OnlineFilterTests
{
 internal static float[] RandomSignal(int count){var r=new Random(42);return Enumerable.Range(0,count).Select(_=>(float)r.NextDouble()).ToArray();}
 [Fact] public void Filter_Ramp_PadsWithFirstSample(){AssertSignal.Equal(new float[]{1,4f/3,2,3,4},new OnlineFilter(3).Filter(new float[]{1,2,3,4,5}));}
 [Fact] public void Filter_TwoChunks_PreservesState(){var f=new OnlineFilter(3);AssertSignal.Equal(new float[]{1,4f/3,2,3,4},f.Filter(new float[]{1,2}).Concat(f.Filter(new float[]{3,4,5})).ToArray());}
 [Theory][InlineData(1)][InlineData(7)][InlineData(100)] public void Filter_ChunkingDoesNotChangeResult(int size){var x=RandomSignal(1000);var f=new OnlineFilter(7);var y=new List<float>();for(int i=0;i<x.Length;i+=size)y.AddRange(f.Filter(x.Skip(i).Take(size).ToArray()));AssertSignal.Equal(new OnlineFilter(7).Filter(x),y.ToArray());}
 [Fact] public void Filter_MatchesDelayedOffline(){var x=RandomSignal(1000);var a=new OnlineFilter(7).Filter(x);var b=OfflineFilter.Filter(x,7);for(int i=3;i<x.Length;i++)Assert.True(Math.Abs(a[i]-b[i-3])<1e-5);}
 [Theory][InlineData(0)][InlineData(-1)] public void Constructor_InvalidWindow_Throws(int size){Assert.Throws<ArgumentOutOfRangeException>("windowSize",()=>new OnlineFilter(size));}
}
}
