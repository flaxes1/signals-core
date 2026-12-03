using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Чтение текстового сигнала в независимом от культуры формате.</summary>
    public static class SingleChannelSignalReader
    {
        /// <summary>Первая строка — частота, остальные — отсчёты.</summary>
        /// <param name="filePath">Путь к текстовому файлу.</param>
        /// <exception cref="InvalidDataException">Неверная частота или строка; сообщение содержит номер строки.</exception>
        /// <exception cref="IOException">Ошибка чтения файла.</exception>
        /// <exception cref="ArgumentException">Некорректный путь.</exception>
        /// <exception cref="UnauthorizedAccessException">Нет доступа к файлу.</exception>
        public static SingleChannelSignal Read(string filePath)
        {
            using (var reader = new StreamReader(filePath))
            {
                float f;
                string line = reader.ReadLine();
                if (!float.TryParse(line, NumberStyles.Float, CultureInfo.InvariantCulture, out f) || !(f > 0) || float.IsInfinity(f))
                    throw new InvalidDataException("Строка 1: ожидается положительная конечная частота, Гц.");
                var values = new List<float>();
                int n = 1;
                while ((line = reader.ReadLine()) != null)
                {
                    n++;
                    float v;
                    if (!float.TryParse(line, NumberStyles.Float, CultureInfo.InvariantCulture, out v) || float.IsNaN(v) || float.IsInfinity(v))
                        throw new InvalidDataException($"Строка {n}: ожидается конечное число.");
                    values.Add(v);
                }
                return new SingleChannelSignal(values.ToArray(), f);
            }
        }
    }
}
