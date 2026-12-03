using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Параметры генератора Noise.</summary>
    public sealed class NoiseParameters : GeneratorParameters
    {
        /// <summary>Неотрицательный размах, единицы сигнала.</summary>
        public float Range
        {
            get; set;
        }
    }
}
