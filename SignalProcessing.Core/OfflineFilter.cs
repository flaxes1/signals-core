using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Симметричное скользящее среднее.</summary>
    public static class OfflineFilter
    {
        /// <summary>Фильтрует с повторением граничных отсчётов.</summary>
        /// <param name="data">Отсчёты сигнала.</param>
        /// <param name="windowSize">Положительная нечётная длина окна, отсчёты.</param>
        /// <exception cref="ArgumentNullException">Нет массива.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Неверное окно.</exception>
        public static float[] Filter(float[] data, int windowSize)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));
            if (windowSize <= 0 || windowSize % 2 == 0)
                throw new ArgumentOutOfRangeException(nameof(windowSize));
            var result = new float[data.Length];
            int m = (windowSize - 1) / 2;
            for (int i = 0; i < data.Length; i++)
            {
                double sum = 0;
                for (int j = -m; j <= m; j++)
                    sum += data[(int)Math.Max(0, Math.Min(data.Length - 1, (long)i + j))];
                result[i] = (float)(sum / windowSize);
            }
            return result;
        }
    }
}
