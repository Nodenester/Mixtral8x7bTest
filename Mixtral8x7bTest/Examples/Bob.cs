using LLama.Common;
using LLama.Sampling;
using LLama;
using System.Diagnostics;

public class Bob
{
    public static async Task Run()
    {
        string modelPath = @"F:\repos\Mixtral8x7bTest\Mixtral8x7bTest\Models\Meta-Llama-3-8B.Q4_K_S.gguf";
        var parameters = new ModelParams(modelPath)
        {
            GpuLayerCount = 60,
            TypeK = LLama.Native.GGMLType.GGML_TYPE_Q4_0,
            TypeV = LLama.Native.GGMLType.GGML_TYPE_Q4_0,
            FlashAttention = true,
            ContextSize = 1200,
        };
        using var model = LLamaWeights.LoadFromFile(parameters);
        using var context = model.CreateContext(parameters);
        var executor = new InteractiveExecutor(context);

        // Create a complex story-generating prompt with an example beginning
        string storyPrompt = @"Write an epic fantasy story. Here's how it begins:

In the quiet village of Millbrook, nestled between ancient forests and mist-covered mountains, seventeen-year-old Aria discovered a peculiar crystalline artifact while tending to her grandmother's garden. The object pulsed with an inner light that seemed to respond to her touch, and strange symbols etched across its surface began to glow whenever storm clouds gathered overhead. 

Aria had heard the old legends about the Celestial Wars and the powerful relics that were scattered across the realm to prevent their power from being misused. But those were just stories told around hearth fires... weren't they?";

        var inferenceParams = new InferenceParams
        {
            SamplingPipeline = new DefaultSamplingPipeline
            {
                Temperature = 0.8f,
                TopP = 0.9f,
                RepeatPenalty = 1.2f,  // Increased repeat penalty
            },
            MaxTokens = 4000
        };

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Generating story...");
        Console.WriteLine();

        var tokenCount = 0;
        var stopwatch = new Stopwatch();
        stopwatch.Start();

        await foreach (var text in executor.InferAsync(storyPrompt, inferenceParams))
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(text);
            tokenCount++;

            if (tokenCount % 100 == 0)
            {
                var currentSpeed = tokenCount / (stopwatch.ElapsedMilliseconds / 1000.0);
                Console.Title = $"Generating: {currentSpeed:F2} tokens/sec";
            }
        }

        stopwatch.Stop();
        var elapsedSeconds = stopwatch.ElapsedMilliseconds / 1000.0;
        var tokensPerSecond = tokenCount / elapsedSeconds;

        Console.WriteLine("\n\n");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Generated {tokenCount} tokens in {elapsedSeconds:F2} seconds ({tokensPerSecond:F2} tokens/sec)");

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}