using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignalProcessing.Core
{
    /// <summary>Одноканальный сигнал с частотой дискретизации в герцах.</summary>
    public class SingleChannelSignal
    {
        /// <summary>Одноканальный сигнал с частотой дискретизации в герцах.</summary>
        /// <param name="freq">Частота дискретизации, Гц.</param>
        /// <param name="value">Значения отсчётов.</param>
        public SingleChannelSignal(float freq, float[] value)
        {
            Freq = freq;
            Value = value;
        }
        /// <summary>Частота дискретизации, Гц.</summary>
        public float Freq { get; }
        /// <summary>Значения отсчётов, единицы амплитуды.</summary>
        public float[] Value { get; }
        /// <summary>Моменты отсчётов, секунды.</summary>
        public float[] TimeTick
        {
            get
            {
                float[] timeTick = new float[Value.Length];
                for (int i = 0; i < Value.Length; i++)
                {
                    timeTick[i] = i / Freq;
                }
                return timeTick;
            }
        }
    }
}
