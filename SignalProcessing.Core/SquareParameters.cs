using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Параметры генератора Square.</summary>
    public sealed class SquareParameters : GeneratorParameters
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
        /// <summary>Доля периода высокого уровня, от 0 до 1 невключительно.</summary>
        public float DutyCycle
        {
            get; set;
        }
    }
}
