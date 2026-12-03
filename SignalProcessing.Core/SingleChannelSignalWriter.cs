using SignalProcessing.Core;
using System.IO;

namespace SignalProcessing.Core
{
    /// <summary>Запись текстового файла сигнала.</summary>
    public class SingleChannelSignalWriter
    {
        /// <summary>Записывает частоту и отсчёты в файл.</summary>
        /// <param name="obj">Записываемый сигнал.</param>
        /// <param name="filepath">Путь к файлу.</param>
        static public void SignalWriter(SingleChannelSignal obj, string filepath)
        {
            using (StreamWriter writer = new StreamWriter(filepath))
            {
                writer.WriteLine(obj.Freq);
                foreach (float el in obj.Value)
                {
                    writer.WriteLine(el);
                }
            }
        }
    }
}
