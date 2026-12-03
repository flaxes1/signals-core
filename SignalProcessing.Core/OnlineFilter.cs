using SignalProcessing.Core;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    /// <summary>Потоковое скользящее среднее с сохранением состояния.</summary>
    public class OnlineFilter
    {
        private int windowSize;
        // Буфер хранит предыдущие отсчёты между вызовами Filter
        private Queue<float> buffer;

        /// <summary>Потоковое скользящее среднее с сохранением состояния.</summary>
        /// <param name="windowSize">Размер окна, отсчёты.</param>
        public OnlineFilter(int windowSize)
        {
            if (windowSize <= 0) throw new System.ArgumentOutOfRangeException(nameof(windowSize));
            this.windowSize = windowSize;
            buffer = new Queue<float>();
        }

        /// <summary>Начинает новый независимый сигнал.</summary>
        public void Reset() { buffer.Clear(); }

        // Принимает фрагмент сигнала, возвращает отфильтрованный фрагмент
        // y[i] = (data[i - windowSize + 1] + ... + data[i]) / windowSize
        // где i — номер отсчёта от начала всего сигнала
        /// <summary>Возвращает отфильтрованные отсчёты.</summary>
        /// <param name="data">Входные отсчёты.</param>
        public float[] Filter(float[] data)
        {
            if (data == null) throw new System.ArgumentNullException(nameof(data));
            float[] result = new float[data.Length];
            if (buffer.Count == 0 && data.Length > 0)
                for (int j = 0; j < windowSize - 1; j++) buffer.Enqueue(data[0]);
            for (int i = 0; i < data.Length; i++)
            {
                buffer.Enqueue(data[i]);
                // В буфере держим не больше windowSize элементов
                if (buffer.Count > windowSize)
                    buffer.Dequeue();

                float sum = 0;
                foreach (float v in buffer)
                    sum += v;
                result[i] = sum / windowSize;
            }
            return result;
        }
    }
}
