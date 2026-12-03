using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Параметры генератора Triangle.</summary>
    public sealed class TriangleParameters : GeneratorParameters
    {
        /// <summary>Период, с.</summary>
        public float Period
        {
            get; set;
        }
        /// <summary>Сдвиг, с.</summary>
        public float Phase
        {
            get; set;
        }
        /// <summary>Амплитуда, единицы сигнала.</summary>
        public float Amplitude
        {
            get; set;
        }
    }
}
