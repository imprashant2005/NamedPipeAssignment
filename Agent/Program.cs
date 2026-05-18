using System;
using System.IO.Pipes;
using System.Threading.Tasks;

namespace Agent
{
    class Program
    {
        static async Task Main(string[] args)
        {
            string agentName = args[0];

            string pipeName = args[1];

            using NamedPipeClientStream client =
                new NamedPipeClientStream(
                    ".",
                    pipeName,
                    PipeDirection.InOut,
                    PipeOptions.Asynchronous);

            Console.WriteLine($"{agentName} connecting...");

            await client.ConnectAsync();

            Console.WriteLine($"{agentName} connected");

            int secretNumber =
                await PipeClientHandler.ReceiveSecretNumberAsync(client);

            Console.WriteLine(
                $"{agentName} received secret number");

            GuessingEngine.StartGuessing(
                agentName,
                secretNumber,
                async (message) =>
                {
                    await PipeClientHandler.SendMessageAsync(
                        client,
                        message);
                });

            Console.WriteLine($"{agentName} finished");

            Console.ReadKey();
        }
    }
}
