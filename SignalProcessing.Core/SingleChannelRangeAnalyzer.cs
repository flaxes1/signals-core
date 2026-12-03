using SignalProcessing.Core;
using System;

namespace SignalProcessing.Core
{
    /// <summary>Поиск непрерывных фрагментов вне заданного диапазона.</summary>
    public class SingleChannelRangeAnalyzer
    {
        private float min;
        private float max;
        // Минимальное количество отсчётов для детекции
        private int minDuration;

        // Событие — когда нашли выход за диапазон, сообщаем об этом
        /// <summary>Данные сигнала.</summary>
        public event EventHandler<OutOfRangeEventArgs> OutOfRangeDetected;

        // minDurationSamples — минимальная длительность в отсчётах
        /// <summary>Поиск непрерывных фрагментов вне заданного диапазона.</summary>
        /// <param name="min">Нижняя граница, единицы амплитуды.</param>
        /// <param name="max">Верхняя граница, единицы амплитуды.</param>
        /// <param name="minDurationSamples">Минимальная длина фрагмента, отсчёты.</param>
        public SingleChannelRangeAnalyzer(float min, float max, int minDurationSamples)
        {
            this.min = min;
            this.max = max;
            this.minDuration = minDurationSamples;
        }

        /// <summary>Уведомляет о найденных фрагментах вне диапазона.</summary>
        /// <param name="data">Входные отсчёты.</param>
        public void Analyze(float[] data)
        {
            int i = 0;
            while (i < data.Length)
            {
                // Нашли выход за диапазон
                if (data[i] < min || data[i] > max)
                {
                    int start = i;
                    // Идём пока продолжается выход
                    while (i < data.Length && (data[i] < min || data[i] > max))
                        i++;
                    int end = i - 1;

                    // Генерируем событие только если длина >= minDuration
                    if (end - start + 1 >= minDuration)
                        OutOfRangeDetected?.Invoke(this,
                            new OutOfRangeEventArgs(start, end));
                }
                else
                {
                    i++;
                }
            }
        }
    }
}
