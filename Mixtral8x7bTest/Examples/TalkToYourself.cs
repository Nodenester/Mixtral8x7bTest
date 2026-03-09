//using LLama.Abstractions;
//using LLama.Common;
//using LLama;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Mixtral8x7bTest.Examples
//{
//    public class TalkToYourself
//    {
//        public async Task Run()
//        {
//            string modelPath = @"F:\repos\Mixtral8x7bTest\Mixtral8x7bTest\Models\Meta-Llama-3-8B.Q4_K_S.gguf";
//            // Load weights into memory
//            var parameters = new ModelParams(modelPath)
//            {
//                ContextSize = 8192,
//                GpuLayerCount = 33,
//                //SplitMode = GPUSplitMode.Layer,
//                MainGpu = 0,
//            };
            
//            using var weights = LLamaWeights.LoadFromFile(parameters);

//            // Create 2 contexts sharing the same weights
//            using var aliceCtx = weights.CreateContext(parameters);
//            var alice = new InteractiveExecutor(aliceCtx);
//            using var bobCtx = weights.CreateContext(parameters);
//            var bob = new InteractiveExecutor(bobCtx);

//            // Initial alice prompt
//            var alicePrompt = "Transcript of a dialog, where the Alice interacts for ever with a Assistant named Bob. Alice is friendly and always asks question, kind, honest and good at writing and always whant to now more.\nAlice: Hello";
//            var aliceResponse = await Prompt(alice, ConsoleColor.Green, alicePrompt, false, false);

//            // Initial bob prompt
//            var bobPrompt = $"Transcript of a dialog, where the Alice interacts with an Assistant named Bob. Bob is helpful, kind, honest, good at writing, and never fails to answer the Alice's requests immediately and with precision.\nAlice: Hello{aliceResponse}";
//            var bobResponse = await Prompt(bob, ConsoleColor.Red, bobPrompt, true, true);

//            // swap back and forth from Alice to Bob
//            while (true)
//            {
//                aliceResponse = await Prompt(alice, ConsoleColor.Green, bobResponse, false, true);
//                bobResponse = await Prompt(bob, ConsoleColor.Red, aliceResponse, false, true);

//                if (Console.KeyAvailable)
//                    break;
//            }
//        }

//        private static async Task<string> Prompt(ILLamaExecutor executor, ConsoleColor color, string prompt, bool showPrompt, bool showResponse)
//        {
//            var inferenceParams = new InferenceParams
//            {
//                Temperature = 0.9f,
//                AntiPrompts = new List<string> { "Alice:", "Bob:", "User:" },
//                MaxTokens = 1024,
//                Mirostat = MirostatType.Mirostat2,
//                MirostatTau = 10,
//            };

//            Console.ForegroundColor = ConsoleColor.White;
//            if (showPrompt)
//                Console.Write(prompt);

//            Console.ForegroundColor = color;
//            var builder = new StringBuilder();
//            await foreach (var text in executor.InferAsync(prompt, inferenceParams))
//            {
//                builder.Append(text);
//                if (showResponse)
//                    Console.Write(text);
//            }

//            return builder.ToString();
//        }
//    }
//}
