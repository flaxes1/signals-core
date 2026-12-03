using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Операции над сигналами одинаковой частоты.</summary>
    public static class SignalOperations
    {
        private static float Validate(IReadOnlyList<SingleChannelSignal> signals)
        {
            if (signals == null)
                throw new ArgumentNullException(nameof(signals));
            if (signals.Count == 0)
                throw new ArgumentException("Список сигналов пуст.", nameof(signals));
            foreach (var s in signals)
                if (s == null)
                    throw new ArgumentNullException(nameof(signals));
            float f = signals[0].Frequency;
            foreach (var s in signals)
                if (Math.Abs((double)s.Frequency - f) > 1e-5)
                    throw new ArgumentException($"Частоты {f} и {s.Frequency} Гц различаются.", nameof(signals));
            return f;
        }
        /// <summary>Поэлементная сумма с дополнением коротких сигналов нулями.</summary>
        /// <param name="signals">Сигналы, частоты в Гц.</param>
        /// <exception cref="ArgumentNullException">Список или элемент равен null.</exception>
        /// <exception cref="ArgumentException">Список пуст или частоты различаются.</exception>
        public static SingleChannelSignal Sum(IReadOnlyList<SingleChannelSignal> signals)
        {
            float f = Validate(signals);
            int n = 0;
            foreach (var s in signals)
                n = Math.Max(n, s.Data.Length);
            var result = new float[n];
            for (int i = 0; i < n; i++)
            {
                double sum = 0;
                foreach (var s in signals)
                    if (i < s.Data.Length)
                        sum += s.Data[i];
                result[i] = (float)sum;
            }
            return new SingleChannelSignal(result, f);
        }
        /// <summary>Последовательная склейка в порядке списка.</summary>
        /// <param name="signals">Сигналы, частоты в Гц.</param>
        /// <exception cref="ArgumentNullException">Список или элемент равен null.</exception>
        /// <exception cref="ArgumentException">Список пуст или частоты различаются.</exception>
        /// <exception cref="OverflowException">Суммарная длина не помещается в Int32.</exception>
        public static SingleChannelSignal Concat(IReadOnlyList<SingleChannelSignal> signals)
        {
            float f = Validate(signals);
            int n = 0;
            foreach (var s in signals)
                n = checked(n + s.Data.Length);
            var result = new float[n];
            int pos = 0;
            foreach (var s in signals)
            {
                Array.Copy(s.Data, 0, result, pos, s.Data.Length);
                pos += s.Data.Length;
            }
            return new SingleChannelSignal(result, f);
        }
    }
}
