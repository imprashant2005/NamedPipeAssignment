using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Pipes;
using System.Threading.Tasks;

namespace Master
{
    class Program
    {
        static async Task Main(string[] args)
        {
            int agentCount = 2;

            if (args.Length > 0)
            {
                int.TryParse(args[0], out agentCount);
            }

            Random random = new Random();

            int secretNumber = random.Next(1, 1001);

            Console.WriteLine($"Secret Number: {secretNumber}");

            List<AgentInfo> agents = new List<AgentInfo>();

            string agentPath =
                @"C:\Users\hp\Desktop\NamedPipeAssignment\Agent\bin\Debug\net10.0\Agent.exe";

            for (int i = 1; i <= agentCount; i++)
            {
                string pipeName = $"AgentPipe_{i}";

                NamedPipeServerStream pipeServer =
                    new NamedPipeServerStream(
                        pipeName,
                        PipeDirection.InOut,
                        agentCount,
                        PipeTransmissionMode.Byte,
                        PipeOptions.Asynchronous);

                Process process = Process.Start(
                    agentPath,
                    $"{i} {pipeName}");

                try
                {
                    process.ProcessorAffinity =
                        (IntPtr)(1 << ((i - 1) % Environment.ProcessorCount));
                }
                catch
                {
                    Console.WriteLine($"Could not assign CPU core to Agent {i}");
                }

                agents.Add(new AgentInfo
                {
                    Name = $"Agent {i}",
                    PipeName = pipeName,
                    PipeServer = pipeServer,
                    Stopwatch = Stopwatch.StartNew(),
                    Process = process
                });
            }

            Console.WriteLine("Waiting for agents to connect...\n");

            foreach (var agent in agents)
            {
                await agent.PipeServer.WaitForConnectionAsync();

                Console.WriteLine($"{agent.Name} Connected");

                await PipeHandler.SendSecretNumberAsync(
                    agent.PipeServer,
                    secretNumber);
            }

            Console.WriteLine("\nSecret number sent to all agents.\n");

            bool winnerFound = false;

            List<Task> tasks = new List<Task>();

            foreach (var agent in agents)
            {
                tasks.Add(Task.Run(async () =>
                {
                    string message =
                        await PipeHandler.ReceiveMessageAsync(
                            agent.PipeServer);

                    agent.Stopwatch.Stop();

                    lock (Console.Out)
                    {
                        Console.WriteLine(message);

                        Console.WriteLine(
                            $"{agent.Name} Time: " +
                            $"{agent.Stopwatch.ElapsedMilliseconds} ms\n");

                        if (!winnerFound)
                        {
                            winnerFound = true;

                            Console.WriteLine(
                                $"WINNER: {agent.Name}\n");
                        }
                    }
                }));
            }

            await Task.WhenAll(tasks);

            Console.WriteLine("Game Finished");

            Console.ReadKey();
        }
    }
}
