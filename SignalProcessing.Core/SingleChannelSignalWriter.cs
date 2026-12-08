using SignalProcessing.Core;
using System.IO;

namespace SignalProcessing.Core
{
    public static class SingleChannelSignalWriter
    {
        static public void Write(SingleChannelSignal obj, string filepath)
        {
            using (StreamWriter writer = new StreamWriter(filepath))
            {
                writer.WriteLine(obj.Frequency);
                foreach (float el in obj.Data)
                {
                    writer.WriteLine(el);
                }
            }
        }
    }
}
