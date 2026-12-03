using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Генератор Exponential.</summary>
    public sealed class ExponentialGenerator : ISignalGenerator
    {
        private readonly float initialValue;
        private readonly float timeConstant;

        /// <summary>Создаёт генератор с собственными неизменяемыми параметрами.</summary>
        /// <param name="initialValue">Начальное значение, единицы амплитуды.</param>
        /// <param name="timeConstant">Постоянная времени, с.</param>
        /// <exception cref="ArgumentOutOfRangeException">Параметры не удовлетворяют ограничениям.</exception>
        public ExponentialGenerator(float initialValue, float timeConstant)
        {
            GeneratorGuard.Finite(initialValue, nameof(initialValue));
            GeneratorGuard.Positive(timeConstant, nameof(timeConstant));
            this.initialValue = initialValue;
            this.timeConstant = timeConstant;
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
                data[i] = (float)(initialValue * Math.Exp(-t / timeConstant));
            }
            return new SingleChannelSignal(data, sampling.SamplingRate);
        }
    }
}
