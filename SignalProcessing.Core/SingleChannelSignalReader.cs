using SignalProcessing.Core;
using System.Collections.Generic;
using System.IO;

namespace SignalProcessing.Core
{
    public static class SingleChannelSignalReader
    {
        static public SingleChannelSignal Read(string filePath)
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                float freq = float.Parse(reader.ReadLine());
                List<float> Signal = new List<float>();
                while (true)
                {
                    string line = reader.ReadLine();
                    if (line == null)
                        break;
                    Signal.Add(float.Parse(line));
                }
                float[] arrSignal = Signal.ToArray();
                SingleChannelSignal data = new SingleChannelSignal(arrSignal, freq);
                return data;
            }
        }
    }
}
