using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
public sealed class CircularBuffer<T>
{
 private readonly T[] items; private int start; private int count;
 public CircularBuffer(int capacity){if(capacity<=0)throw new ArgumentOutOfRangeException(nameof(capacity));items=new T[capacity];}
 public int Capacity {get {return items.Length;}}
 public int Count {get {return count;}}
 public bool IsFull {get {return count==Capacity;}}
 public void Add(T item){items[(int)(((long)start+count)%Capacity)]=item;if(IsFull)start=(start+1)%Capacity;else count++;}
 public T this[int index] {get {if(index<0||index>=count)throw new ArgumentOutOfRangeException(nameof(index));return items[(int)(((long)start+index)%Capacity)];}}
 public T[] ToArray(){var result=new T[count];for(int i=0;i<count;i++)result[i]=this[i];return result;}
 public void Clear(){Array.Clear(items,0,items.Length);start=0;count=0;}
}
}
