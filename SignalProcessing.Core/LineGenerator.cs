using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Генератор Line.</summary>
    public sealed class LineGenerator : ISignalGenerator
    {
        private readonly float k;
        private readonly float b;

        /// <summary>Создаёт генератор с собственными неизменяемыми параметрами.</summary>
        /// <param name="k">Наклон, единицы амплитуды/с.</param>
        /// <param name="b">Начальное значение, единицы амплитуды.</param>
        /// <exception cref="ArgumentOutOfRangeException">Параметры не удовлетворяют ограничениям.</exception>
        public LineGenerator(float k, float b)
        {
            GeneratorGuard.Finite(k, nameof(k));
            GeneratorGuard.Finite(b, nameof(b));
            this.k = k;
            this.b = b;
        }
        /// <summary>Генерирует новый массив отсчётов.</summary><param name="sampling">Частота в Гц и длительность в с.</param>
        /// <exception cref="ArgumentNullException">Параметры дискретизации отсутствуют.</exception>
        /// <exception cref="InvalidOperationException">Источник случайных чисел вернул null.</exception>
        public SingleChannelSignal Generate(SamplingParameters sampling)
        {
            if (sampling == null)
                throw new ArgumentNullException(nameof(sampling));

            var data = new float[sampling.SampleCount];
            for (int i = 0; i < data.Length; i++)
            {
                double t = sampling.TimeAt(i);
                data[i] = (float)(k * t + b);
            }
            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
