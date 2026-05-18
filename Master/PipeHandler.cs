using System.IO;
using System.IO.Pipes;

namespace Master
{
    public class PipeHandler
    {
        public static async Task SendSecretNumberAsync(
            NamedPipeServerStream pipe,
            int number)
        {
            StreamWriter writer = new StreamWriter(pipe)
            {
                AutoFlush = true
            };

            await writer.WriteLineAsync(number.ToString());
        }

        public static async Task<string> ReceiveMessageAsync(
            NamedPipeServerStream pipe)
        {
            StreamReader reader = new StreamReader(pipe);

            string message = await reader.ReadLineAsync();

            return message;
        }
    }
}