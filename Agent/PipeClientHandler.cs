using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;

namespace Agent
{
    public class PipeClientHandler
    {
        public static async Task<int> ReceiveSecretNumberAsync(
            NamedPipeClientStream client)
        {
            StreamReader reader = new StreamReader(client);

            string value = await reader.ReadLineAsync();

            return int.Parse(value);
        }

        public static async Task SendMessageAsync(
            NamedPipeClientStream client,
            string message)
        {
            StreamWriter writer = new StreamWriter(client)
            {
                AutoFlush = true
            };

            await writer.WriteLineAsync(message);
        }
    }
}
