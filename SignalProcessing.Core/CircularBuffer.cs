using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Кольцевой буфер фиксированной ёмкости.</summary>
    public sealed class CircularBuffer<T>
    {
        private readonly T[] items; private int start; private int count;
        /// <summary>Создаёт буфер.</summary><param name="capacity">Ёмкость, элементы.</param>
        /// <exception cref="ArgumentOutOfRangeException">Ёмкость не положительна.</exception>
        public CircularBuffer(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));
            items = new T[capacity];
        }
        /// <summary>Ёмкость, элементы.</summary>
        public int Capacity
        {
            get
            {
                return items.Length;
            }
        }
        /// <summary>Количество сохранённых элементов.</summary>
        public int Count
        {
            get
            {
                return count;
            }
        }
        /// <summary>Следующее добавление вытеснит самый старый элемент.</summary>
        public bool IsFull
        {
            get
            {
                return count == Capacity;
            }
        }
        /// <summary>Добавляет элемент.</summary><param name="item">Новый элемент.</param>
        public void Add(T item)
        {
            items[(int)(((long)start + count) % Capacity)] = item;
            if (IsFull)
                start = (start + 1) % Capacity;
            else
                count++;
        }
        /// <summary>Элемент от старого к новому.</summary><param name="index">Индекс от нуля.</param>
        /// <exception cref="ArgumentOutOfRangeException">Индекс вне сохранённых элементов.</exception>
        public T this[int index] { get { if (index < 0 || index >= count) throw new ArgumentOutOfRangeException(nameof(index)); return items[(int)(((long)start + index) % Capacity)]; } }
        /// <summary>Независимая копия от старого к новому.</summary>
        public T[] ToArray()
        {
            var result = new T[count];
            for (int i = 0; i < count; i++)
                result[i] = this[i];
            return result;
        }
        /// <summary>Удаляет элементы, сохраняя ёмкость.</summary>
        public void Clear()
        {
            Array.Clear(items, 0, items.Length);
            start = 0;
            count = 0;
        }
    }
}
