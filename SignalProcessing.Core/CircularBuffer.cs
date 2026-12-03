using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
/// <summary>Кольцевой буфер фиксированной ёмкости.</summary>
public sealed class CircularBuffer<T>
{
 /// <summary>Создаёт буфер.</summary><param name="capacity">Ёмкость, элементы.</param>
 /// <exception cref="ArgumentOutOfRangeException">Ёмкость не положительна.</exception>
 public CircularBuffer(int capacity){throw new NotImplementedException();}
 /// <summary>Ёмкость, элементы.</summary>
 public int Capacity {get {throw new NotImplementedException();}}
 /// <summary>Количество сохранённых элементов.</summary>
 public int Count {get {throw new NotImplementedException();}}
 /// <summary>Следующее добавление вытеснит самый старый элемент.</summary>
 public bool IsFull {get {throw new NotImplementedException();}}
 /// <summary>Добавляет элемент.</summary><param name="item">Новый элемент.</param>
 public void Add(T item){throw new NotImplementedException();}
 /// <summary>Элемент от старого к новому.</summary><param name="index">Индекс от нуля.</param>
 /// <exception cref="ArgumentOutOfRangeException">Индекс вне сохранённых элементов.</exception>
 public T this[int index] {get {throw new NotImplementedException();}}
 /// <summary>Независимая копия от старого к новому.</summary>
 public T[] ToArray(){throw new NotImplementedException();}
 /// <summary>Удаляет элементы, сохраняя ёмкость.</summary>
 public void Clear(){throw new NotImplementedException();}
}
}
