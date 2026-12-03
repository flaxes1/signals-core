using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Одноканальный сигнал.</summary>
    public class SingleChannelSignal
    {
        /// <summary>Создаёт сигнал; массив передаётся по ссылке.</summary>
        /// <param name="data">Отсчёты, единицы амплитуды.</param>
        /// <param name="frequency">Частота дискретизации, Гц.</param>
        /// <exception cref="ArgumentNullException">Массив отсутствует.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Частота не положительна или не конечна.</exception>
        public SingleChannelSignal(float[] data, float frequency)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));
            if (!(frequency > 0) || float.IsInfinity(frequency))
                throw new ArgumentOutOfRangeException(nameof(frequency));
            Data = data;
            Frequency = frequency;
        }
        /// <summary>Значения отсчётов.</summary>
        public float[] Data
        {
            get;
        }
        /// <summary>Частота дискретизации, Гц.</summary>
        public float Frequency
        {
            get;
        }
        /// <summary>Время каждого отсчёта, с.</summary>
        public float[] TimeTick
        {
            get
            {
                var t = new float[Data.Length];
                for (int i = 0; i < t.Length; i++)
                    t[i] = i / Frequency;
                return t;
            }
        }
    }
}
