using Mixtral8x7bTest.Examples;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LLamaConsoleApplication
{
    class Program
    {

        static async Task Main(string[] args)
        {
            Console.WriteLine("Choose an option:");
            Console.WriteLine("1: Run BatchInference");
            Console.WriteLine("2: Run Bob");
            Console.WriteLine("3: Run Bob and Alice");
            Console.WriteLine("4: Run GetEmbeddings");
            Console.WriteLine("5: Moral Engine");

            string option = Console.ReadLine();

            switch (option)
            {
                //case "1":
                //    await RunBatchInference();
                //    break;
                case "2":
                    await Bob.Run(); // Call the static method directly
                    break;
                //case "3":
                //    TalkToYourself talkToYourself = new TalkToYourself();
                //    await talkToYourself.Run();
                //    break;
                //case "4":
                //    GetEmbeddings getEmbeddings = new GetEmbeddings();
                //    await getEmbeddings.Run();
                //    break;
                //case "5":
                //    MoralEngine moralEngine = new MoralEngine();
                //    await moralEngine.Run();
                //    break;
                default:
                    Console.WriteLine("Invalid option. Exiting...");
                    break;
            }

            Console.WriteLine("End :)");
            Console.ReadLine();
        }

        //private static async Task RunBatchInference()
        //{
        //    BatchInference batchInference = new BatchInference();

        //    Console.Write("Enter the number of requests: ");
        //    if (!int.TryParse(Console.ReadLine(), out int numberOfRequests) || numberOfRequests <= 0)
        //    {
        //        Console.WriteLine("Invalid number of requests. Exiting...");
        //        return;
        //    }

        //    var tasks = new Dictionary<Task<string>, int>();

        //    for (int i = 0; i < numberOfRequests; i++)
        //    {
        //        var task = batchInference.Request($"His dick was so big");
        //        tasks[task] = i + 1;
        //        await Task.Delay(2000);
        //    }

        //    while (tasks.Any())
        //    {
        //        Task<string> completedTask = await Task.WhenAny(tasks.Keys);
        //        int requestNumber = tasks[completedTask];
        //        tasks.Remove(completedTask);

        //        string response = await completedTask;

        //        Console.WriteLine("-----------------------------------------");
        //        Console.WriteLine($"Response for request {requestNumber}:");
        //        Console.WriteLine(response);
        //        Console.WriteLine("-----------------------------------------");
        //    }
        //}
    }
}
