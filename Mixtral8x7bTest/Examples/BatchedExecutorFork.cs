//using LLama;
//using LLama.Batched;
//using LLama.Common;
//using LLama.Native;
//using LLama.Sampling;
//using Spectre.Console;

//namespace Mixtral8x7bTest.Examples;

///// <summary>
///// This demonstrates generating multiple replies to the same prompt, with a shared cache
///// </summary>
//public class BatchedExecutorFork
//{
//    private const int n_split = 16;
//    private const int n_len = 86;

//    public async Task Run()
//    {
//        string modelPath = "F:\\repos\\Mixtral8x7bTest\\Mixtral8x7bTest\\Models\\Hermes-2-Pro-Mistral-7B.Q2_K.gguf";

//        var parameters = new ModelParams(modelPath)
//        {
//            ContextSize = 1024,
//            GpuLayerCount = 33,
//            //SplitMode = GPUSplitMode.Layer,
//            MainGpu = 0,
//        };
//        using var model = LLamaWeights.LoadFromFile(parameters);

//        var prompt = AnsiConsole.Ask("Prompt (or ENTER for default):", "Not many people know that");

//        using var executor = new BatchedExecutor(model, parameters);

//        var name = executor.Model.Metadata.GetValueOrDefault("general.name", "unknown model name");
//        Console.WriteLine($"Created executor with model: {name}");

//        using var start = executor.Prompt(prompt);
//        await executor.Infer();
//        var root = new Node(start);

//        await AnsiConsole
//            .Progress()
//            .StartAsync(async progress =>
//            {
//                var reporter = progress.AddTask("Running Inference (1)", maxValue: n_len);

//                // Run inference loop
//                for (var i = 0; i < n_len; i++)
//                {
//                    if (i != 0)
//                        await executor.Infer();

//                    if (i != 0 && i % n_split == 0)
//                        root.Split();
//                    root.Sample();

//                    reporter.Increment(1);
//                    reporter.Description($"Running Inference ({root.ActiveConversationCount})");
//                }

//                var display = new Tree(prompt);
//                root.Display(display);
//                AnsiConsole.Write(display);
//            });
//    }

//    private class Node
//    {
//        private readonly StreamingTokenDecoder _decoder;

//        private readonly DefaultSamplingPipeline _sampler;
//        private Conversation? _conversation;

//        private Node? _left;
//        private Node? _right;

//        public int ActiveConversationCount => _conversation != null ? 1 : _left!.ActiveConversationCount + _right!.ActiveConversationCount;

//        public Node(Conversation conversation)
//        {
//            _sampler = new DefaultSamplingPipeline();
//            _conversation = conversation;
//            _decoder = new StreamingTokenDecoder(conversation.Executor.Context);
//        }

//        public void Sample()
//        {
//            if (_conversation == null)
//            {
//                _left?.Sample();
//                _right?.Sample();
//                return;
//            }

//            if (_conversation.RequiresInference)
//                return;

//            var ctx = _conversation.Executor.Context.NativeHandle;

//            var readOnlyData = _conversation.Sample(); 
//            var writableData = new float[readOnlyData.Length]; 
//            readOnlyData.CopyTo(writableData); 

//            var token = _sampler.Sample(ctx, writableData, Array.Empty<LLamaToken>());
//            _sampler.Accept(ctx, token);
//            _decoder.Add(token);
//            _conversation.Prompt(token);
//        }

//        public void Split()
//        {
//            if (_conversation != null)
//            {
//                _left = new Node(_conversation.Fork());
//                _right = new Node(_conversation.Fork());

//                _conversation.Dispose();
//                _conversation = null;
//            }
//            else
//            {
//                _left?.Split();
//                _right?.Split();
//            }
//        }

//        public void Display<T>(T tree, int depth = 0)
//            where T : IHasTreeNodes
//        {
//            var colors = new[] { "red", "green", "blue", "yellow", "white" };
//            var color = colors[depth % colors.Length];

//            var message = Markup.Escape(_decoder.Read().ReplaceLineEndings(""));

//            var n = tree.AddNode($"[{color}]{message}[/]");

//            _left?.Display(n, depth + 1);
//            _right?.Display(n, depth + 1);
//        }
//    }
//}