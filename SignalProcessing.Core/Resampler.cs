using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Ресамплинг линейной интерполяцией.</summary>
    public static class Resampler
    {
        /// <summary>Пересчитывает отсчёты в пределах исходного временного интервала.</summary>
        /// <param name="signal">Исходный сигнал.</param>
        /// <param name="newFrequency">Новая частота, Гц.</param>
        /// <exception cref="ArgumentNullException">Сигнал отсутствует.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Частота некорректна либо результат слишком велик.</exception>
        public static SingleChannelSignal Resample(SingleChannelSignal signal, float newFrequency)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));
            if (!(newFrequency > 0) || float.IsInfinity(newFrequency))
                throw new ArgumentOutOfRangeException(nameof(newFrequency));
            int n = signal.Data.Length;
            if (n == 0)
                return new SingleChannelSignal(new float[0], newFrequency);
            double count = Math.Floor((n - 1) * (double)newFrequency / signal.Frequency + 1e-6) + 1;
            if (count > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(newFrequency), "Слишком много отсчётов.");
            var result = new float[(int)count];
            for (int j = 0; j < result.Length; j++)
            {
                double p = j * (double)signal.Frequency / newFrequency;
                int k = (int)Math.Floor(p);
                result[j] = k >= n - 1 ? signal.Data[n - 1] : (float)(signal.Data[k] + (p - k) * ((double)signal.Data[k + 1] - signal.Data[k]));
            }
            return new SingleChannelSignal(result, newFrequency);
        }
    }
}
