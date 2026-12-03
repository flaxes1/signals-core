using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Генератор Square.</summary>
    public sealed class SquareGenerator : ISignalGenerator
    {
        private readonly float period;
        private readonly float phase;
        private readonly float amplitude;
        private readonly float dutyCycle;

        /// <summary>Создаёт генератор с собственными неизменяемыми параметрами.</summary>
        /// <param name="period">Период, с.</param>
        /// <param name="phase">Сдвиг, с.</param>
        /// <param name="amplitude">Амплитуда, единицы сигнала.</param>
        /// <param name="dutyCycle">Доля периода высокого уровня, от 0 до 1 невключительно.</param>
        /// <exception cref="ArgumentOutOfRangeException">Параметры не удовлетворяют ограничениям.</exception>
        public SquareGenerator(float period, float phase, float amplitude, float dutyCycle)
        {
            GeneratorGuard.Positive(period, nameof(period));
            GeneratorGuard.Finite(phase, nameof(phase));
            GeneratorGuard.Finite(amplitude, nameof(amplitude));
            if (!(dutyCycle > 0 && dutyCycle < 1))
                throw new ArgumentOutOfRangeException(nameof(dutyCycle));
            this.period = period;
            this.phase = phase;
            this.amplitude = amplitude;
            this.dutyCycle = dutyCycle;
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
                data[i] = (float)((((t - phase) / period - Math.Floor((t - phase) / period)) < dutyCycle ? amplitude : -amplitude));
            }
            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
