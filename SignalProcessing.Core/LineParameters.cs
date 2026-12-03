using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    /// <summary>Параметры генератора Line.</summary>
    public sealed class LineParameters : GeneratorParameters
    {
        /// <summary>Наклон, единицы амплитуды/с.</summary>
        public float K
        {
            get; set;
        }
        /// <summary>Начальное значение, единицы амплитуды.</summary>
        public float B
        {
            get; set;
        }
    }
}
