using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
public class OnlineFilter
{
 private readonly CircularBuffer<float> buffer;
 private double sum;
 public OnlineFilter(int windowSize){if(windowSize<=0)throw new ArgumentOutOfRangeException(nameof(windowSize));buffer=new CircularBuffer<float>(windowSize);}
 public float[] Filter(float[] data)
 {
  if(data==null)throw new ArgumentNullException(nameof(data));var result=new float[data.Length];
  for(int i=0;i<data.Length;i++)
  {
   if(buffer.Count==0){for(int j=0;j<buffer.Capacity-1;j++)buffer.Add(data[i]);sum=(double)(buffer.Capacity-1)*data[i];}
   if(buffer.IsFull)sum-=buffer[0];
   buffer.Add(data[i]);sum+=data[i];result[i]=(float)(sum/buffer.Capacity);
  }
  return result;
 }
 public void Reset(){buffer.Clear();sum=0;}
}
}
