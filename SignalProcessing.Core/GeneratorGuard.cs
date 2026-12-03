using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
namespace SignalProcessing.Core
{
    internal static class GeneratorGuard
    {
        internal static void Finite(float value, string name)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
                throw new ArgumentOutOfRangeException(name, "Значение должно быть конечным.");
        }
        internal static void Positive(float value, string name)
        {
            Finite(value, name);
            if (value <= 0)
                throw new ArgumentOutOfRangeException(name, "Значение должно быть положительным.");
        }
    }
}
