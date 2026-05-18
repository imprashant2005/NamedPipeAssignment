using System.Diagnostics;
using System.IO.Pipes;

namespace Master
{
    public class AgentInfo
    {
        public string Name { get; set; }

        public string PipeName { get; set; }

        public NamedPipeServerStream PipeServer { get; set; }

        public Stopwatch Stopwatch { get; set; }

        public Process Process { get; set; }
    }
}