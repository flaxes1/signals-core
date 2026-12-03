using SignalProcessing.Core;
using System;

namespace SignalProcessing.Core
{
    /// <summary>Симметричное скользящее среднее с повторением крайних отсчётов.</summary>
    public static class OfflineFilter
    {
        /// <summary>Возвращает отфильтрованные отсчёты.</summary>
        /// <param name="data">Входные отсчёты.</param>
        /// <param name="windowSize">Размер окна, отсчёты.</param>
        public static float[] Filter(float[] data, int windowSize)
        {
            int M = (windowSize - 1) / 2;

            float[] extended = new float[data.Length + 2 * M];
            for (int i = 0; i < M; i++)
                extended[i] = data[0];
            Array.Copy(data, 0, extended, M, data.Length);
            for (int i = 0; i < M; i++)
                extended[M + data.Length + i] = data[data.Length - 1];

            float[] result = new float[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                float sum = 0;
                for (int j = i; j < i + windowSize; j++)
                    sum += extended[j];
                result[i] = sum / windowSize;
            }
            return result;
        }
    }
}
