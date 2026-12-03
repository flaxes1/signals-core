using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Запись текстового сигнала с десятичной точкой.</summary>
    public static class SingleChannelSignalWriter
    {
        /// <summary>Записывает частоту в Гц и отсчёты построчно без потери точности float.</summary>
        /// <param name="signal">Записываемый сигнал.</param>
        /// <param name="filePath">Путь к файлу.</param>
        /// <exception cref="ArgumentNullException">Сигнал отсутствует.</exception>
        /// <exception cref="ArgumentException">Неверный путь или неконечные отсчёты.</exception>
        /// <exception cref="IOException">Ошибка записи.</exception>
        /// <exception cref="UnauthorizedAccessException">Нет доступа к файлу.</exception>
        public static void Write(SingleChannelSignal signal, string filePath)
        {
            if (signal == null)
                throw new ArgumentNullException(nameof(signal));
            foreach (float v in signal.Data)
                if (float.IsNaN(v) || float.IsInfinity(v))
                    throw new ArgumentException("Отсчёты должны быть конечными.", nameof(signal));
            using (var writer = new StreamWriter(filePath))
            {
                writer.WriteLine(signal.Frequency.ToString("R", CultureInfo.InvariantCulture));
                foreach (float v in signal.Data)
                    writer.WriteLine(v.ToString("R", CultureInfo.InvariantCulture));
            }
        }
    }
}
