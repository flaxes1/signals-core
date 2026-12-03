using SignalProcessing.Core;
using System;

namespace SignalProcessing.Core
{
    /// <summary>Данные сигнала.</summary>
    public class OutOfRangeEventArgs : EventArgs
    {
        // Индекс начала фрагмента выхода
        /// <summary>Индекс начала фрагмента, отсчёты.</summary>
        public int StartIndex
        {
            get;
        }
        // Индекс конца фрагмента выхода
        /// <summary>Индекс конца фрагмента включительно, отсчёты.</summary>
        public int EndIndex
        {
            get;
        }

        /// <summary>Индексы границ фрагмента вне диапазона.</summary>
        /// <param name="startIndex">Начало фрагмента, отсчёты.</param>
        /// <param name="endIndex">Конец фрагмента включительно, отсчёты.</param>
        public OutOfRangeEventArgs(int startIndex, int endIndex)
        {
            StartIndex = startIndex;
            EndIndex = endIndex;
        }
    }
}
