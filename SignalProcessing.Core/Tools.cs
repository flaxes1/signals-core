using SignalProcessing.Core;
using System;
using System.Collections.Generic;

namespace SignalProcessing.Core
{
    /// <summary>Исходные формулы генерации; заменяются стратегиями в задаче 3.3.</summary>
    public static class Tools
    {
        /// <summary>Создаёт сигнал по исходной формуле.</summary>
        /// <param name="len">Длительность, с.</param>
        /// <param name="freq">Частота, Гц.</param>
        /// <param name="k">Наклон, амплитуда/с.</param>
        /// <param name="b">Смещение, амплитуда.</param>
        public static SingleChannelSignal Line(float len, float freq, float k, float b)
        {
            int count = (int)(len * freq + 0.5);
            float[] y = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / freq;
                y[i] = k * t + b;
            }
            return new SingleChannelSignal(y, freq);
        }

        /// <summary>Создаёт сигнал по исходной формуле.</summary>
        /// <param name="len">Длительность, с.</param>
        /// <param name="freq">Частота, Гц.</param>
        /// <param name="period">Период, с.</param>
        /// <param name="phase">Сдвиг, с.</param>
        /// <param name="scale">Амплитуда.</param>
        public static SingleChannelSignal Sin(float len, float freq, float period, float phase, float scale)
        {
            int count = (int)(len * freq + 0.5);
            float[] y = new float[count];
            float diff = 1 / freq;
            for (int i = 0; i < count; i++)
            {
                float t = i * diff;
                y[i] = scale * (float)Math.Sin((t - phase) * 2 * Math.PI / period);
            }
            return new SingleChannelSignal(y, freq);
        }

        /// <summary>Создаёт сигнал по исходной формуле.</summary>
        /// <param name="len">Длительность, с.</param>
        /// <param name="freq">Частота, Гц.</param>
        /// <param name="R">Размах, амплитуда.</param>
        public static SingleChannelSignal Noise(float len, float freq, float R)
        {
            Random random = new Random();
            int count = (int)(len * freq + 0.5);
            float[] y = new float[count];
            for (int i = 0; i < count; i++)
            {
                y[i] = (float)(random.NextDouble() * 2 * R - R);
            }
            return new SingleChannelSignal(y, freq);
        }

    }
}
