using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Неизменяемые параметры дискретизации.</summary>
    public sealed class SamplingParameters
    {
        /// <summary>Создаёт параметры дискретизации.</summary>
        /// <param name="samplingRate">Положительная конечная частота, Гц.</param>
        /// <param name="duration">Положительная конечная длительность, с.</param>
        /// <exception cref="ArgumentOutOfRangeException">Параметр неверен или число отсчётов превышает Int32.</exception>
        public SamplingParameters(float samplingRate, float duration)
        {
            if (!(samplingRate > 0) || float.IsInfinity(samplingRate))
                throw new ArgumentOutOfRangeException(nameof(samplingRate));
            if (!(duration > 0) || float.IsInfinity(duration))
                throw new ArgumentOutOfRangeException(nameof(duration));
            double count = Math.Floor((double)samplingRate * duration + 0.5);
            if (count > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(duration), "Слишком много отсчётов.");
            SamplingRate = samplingRate;
            Duration = duration;
            SampleCount = (int)count;
        }
        /// <summary>Частота, Гц.</summary>
        public float SamplingRate
        {
            get;
        }
        /// <summary>Длительность, с.</summary>
        public float Duration
        {
            get;
        }
        /// <summary>Число отсчётов, округлённое до ближайшего целого.</summary>
        public int SampleCount
        {
            get;
        }
        /// <summary>Возвращает время отсчёта, с.</summary><param name="index">Индекс отсчёта от нуля.</param>
        /// <exception cref="ArgumentOutOfRangeException">Индекс вне сигнала.</exception>
        public float TimeAt(int index)
        {
            if (index < 0 || index >= SampleCount)
                throw new ArgumentOutOfRangeException(nameof(index));
            return index / SamplingRate;
        }
    }
}
