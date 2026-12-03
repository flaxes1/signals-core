using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Простая фабрика стратегий генерации.</summary>
    public static class SignalGeneratorFactory
    {
        /// <summary>Выбирает генератор по фактическому типу параметров.</summary><param name="parameters">Индивидуальные параметры сигнала.</param>
        /// <exception cref="ArgumentNullException">Параметры отсутствуют.</exception>
        /// <exception cref="NotSupportedException">Тип параметров неизвестен.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Значения параметров недопустимы.</exception>
        public static ISignalGenerator Create(GeneratorParameters parameters)
        {
            if (parameters == null)
                throw new ArgumentNullException(nameof(parameters));
            switch (parameters)
            {
                case SineParameters p:
                    return new SineGenerator(p.Period, p.Phase, p.Amplitude);
                case LineParameters p:
                    return new LineGenerator(p.K, p.B);
                case NoiseParameters p:
                    return new NoiseGenerator(p.Range, null);
                case SquareParameters p:
                    return new SquareGenerator(p.Period, p.Phase, p.Amplitude, p.DutyCycle);
                case TriangleParameters p:
                    return new TriangleGenerator(p.Period, p.Phase, p.Amplitude);
                case ExponentialParameters p:
                    return new ExponentialGenerator(p.InitialValue, p.TimeConstant);
                default:
                    throw new NotSupportedException("Неподдерживаемый тип: " + parameters.GetType().Name);
            }
        }
    }
}
