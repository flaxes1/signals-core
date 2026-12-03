using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Генератор Sine.</summary>
    public sealed class SineGenerator : ISignalGenerator
    {
        private readonly float period;
        private readonly float phase;
        private readonly float amplitude;

        /// <summary>Создаёт генератор с собственными неизменяемыми параметрами.</summary>
        /// <param name="period">Период, с.</param>
        /// <param name="phase">Сдвиг, с.</param>
        /// <param name="amplitude">Амплитуда, единицы сигнала.</param>
        /// <exception cref="ArgumentOutOfRangeException">Параметры не удовлетворяют ограничениям.</exception>
        public SineGenerator(float period, float phase, float amplitude)
        {
            GeneratorGuard.Positive(period, nameof(period));
            GeneratorGuard.Finite(phase, nameof(phase));
            GeneratorGuard.Finite(amplitude, nameof(amplitude));
            this.period = period;
            this.phase = phase;
            this.amplitude = amplitude;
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
                data[i] = (float)(amplitude * Math.Sin(2 * Math.PI / period * (t - phase)));
            }
            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
