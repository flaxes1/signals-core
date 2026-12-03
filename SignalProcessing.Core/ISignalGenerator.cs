using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Стратегия генерации сигнала.</summary>
    public interface ISignalGenerator
    {
        /// <summary>Генерирует новый сигнал.</summary><param name="sampling">Дискретизация: Гц и секунды.</param>
        /// <exception cref="ArgumentNullException">Параметры отсутствуют.</exception>
        SingleChannelSignal Generate(SamplingParameters sampling);
    }
}
