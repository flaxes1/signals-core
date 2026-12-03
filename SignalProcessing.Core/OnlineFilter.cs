using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Потоковое среднее: кольцевой буфер и скользящая сумма double.</summary>
    public class OnlineFilter
    {
        private readonly CircularBuffer<float> buffer;
        private double sum;
        /// <summary>Создаёт фильтр; чётное окно допустимо.</summary>
        /// <param name="windowSize">Положительная длина окна, отсчёты.</param>
        /// <exception cref="ArgumentOutOfRangeException">Размер не положителен.</exception>
        public OnlineFilter(int windowSize)
        {
            if (windowSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize));
            buffer = new CircularBuffer<float>(windowSize);
        }
        /// <summary>Продолжает фильтрацию; до начала сигнала повторяется первый отсчёт.</summary>
        /// <param name="data">Следующий фрагмент сигнала.</param>
        /// <exception cref="ArgumentNullException">Нет массива.</exception>
        public float[] Filter(float[] data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));
            var result = new float[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                if (buffer.Count == 0)
                {
                    for (int j = 0; j < buffer.Capacity - 1; j++)
                        buffer.Add(data[i]);
                    sum = (double)(buffer.Capacity - 1) * data[i];
                }
                if (buffer.IsFull)
                    sum -= buffer[0];
                buffer.Add(data[i]);
                sum += data[i];
                result[i] = (float)(sum / buffer.Capacity);
            }
            return result;
        }
        /// <summary>Сбрасывает окно и сумму перед новым независимым сигналом.</summary>
        public void Reset()
        {
            buffer.Clear();
            sum = 0;
        }
    }
}
