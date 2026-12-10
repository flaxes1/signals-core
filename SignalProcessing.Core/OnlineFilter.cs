using SignalProcessing.Core;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    public class OnlineFilter
    {
        private int windowSize;
        // Буфер хранит предыдущие отсчёты между вызовами Filter
        private Queue<float> buffer;

        public OnlineFilter(int windowSize)
        {
            if (windowSize <= 0) throw new System.ArgumentOutOfRangeException(nameof(windowSize));
            this.windowSize = windowSize;
            buffer = new Queue<float>();
        }

        public void Reset() { buffer.Clear(); }

        // Принимает фрагмент сигнала, возвращает отфильтрованный фрагмент
        // y[i] = (data[i - windowSize + 1] + ... + data[i]) / windowSize
        // где i — номер отсчёта от начала всего сигнала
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
