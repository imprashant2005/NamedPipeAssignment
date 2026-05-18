using System;

namespace Agent
{
    public class GuessingEngine
    {
        public static void StartGuessing(
            string agentName,
            int secretNumber,
            Action<string> onSuccess)
        {
            Random random = new Random();

            while (true)
            {
                int guess = random.Next(1, 1001);

                if (guess == secretNumber)
                {
                    string message =
                        $"Agent {agentName} guessed the number {secretNumber}";

                    onSuccess(message);

                    break;
                }
            }
        }
    }
}
