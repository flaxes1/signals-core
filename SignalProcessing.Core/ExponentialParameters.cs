using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Параметры генератора Exponential.</summary>
    public sealed class ExponentialParameters : GeneratorParameters
    {
        /// <summary>Начальное значение, единицы амплитуды.</summary>
        public float InitialValue
        {
            get; set;
        }
        /// <summary>Постоянная времени, с.</summary>
        public float TimeConstant
        {
            get; set;
        }
    }
}
