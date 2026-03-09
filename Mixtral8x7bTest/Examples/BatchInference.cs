//using LLama.Batched;
//using LLama.Common;
//using LLama;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using Spectre.Console;
//using LLama.Native;
//using LLama.Sampling;
//using Microsoft.VisualBasic;
//using System.Diagnostics;
//using System.Reflection;

//namespace Mixtral8x7bTest.Examples
//{
//    //add clip models so make this multimodal
//    //add embeddings api also:)
//    //create a variant for both api and singelton, both are needed 
//    //make it stream out also:)

//    public class BatchInference
//    {
//        private BatchedExecutor executor;
//        private List<BatchRequest> BatchRequests = new List<BatchRequest>();
//        private string endToken;
//        private object lockObj = new object();

//        public BatchInference()
//        {
//            string modelPath = "F:\\repos\\Mixtral8x7bTest\\Mixtral8x7bTest\\Models\\Meta-Llama-3-8B.Q4_K_S.gguf";

//            var parameters = new ModelParams(modelPath)
//            {
//                //ContextSize = 16384,
//                ContextSize = 8196,
//                GpuLayerCount = 33,
//                //SplitMode = GPUSplitMode.Layer,
//                MainGpu = 0,
//                //BatchSize = 16,
//            };
//            using var model = LLamaWeights.LoadFromFile(parameters);
//            endToken = model.EndOfSentenceToken.ToString();
//            executor = new BatchedExecutor(model, parameters);

//        }
//        public async Task<string> Request(string prompt)
//        {
//                        Conversation start = executor.Prompt(prompt);
//            BatchRequest _request = null;
//            Action removeRequestAction = () => RemoveRequest(_request);

//            _request = new BatchRequest(start, removeRequestAction, endToken);

//            lock (lockObj)
//            {
//                BatchRequests.Add(_request);
//            }

//            if (BatchRequests.Count == 1)
//            {
//                _ = InferenceExecutor();
//            }

//            return await _request.WaitForCompletion(); 
//        }


//        private void RemoveRequest(BatchRequest request)
//        {
//            lock (lockObj)
//            {
//                BatchRequests.Remove(request);
//            }
//        }

//        public async Task InferenceExecutor()
//        {
//            int totalTokensGenerated = 0;

//            while (BatchRequests.Count > 0)
//            {
//                var startTime = DateTime.UtcNow;
//                List<BatchRequest> currentBatch;
//                lock (lockObj)
//                {
//                    currentBatch = new List<BatchRequest>(BatchRequests);
//                }

//                foreach (var batchRequest in currentBatch)
//                {
//                    batchRequest.Sample();
//                }

//                await executor.Infer();
//                totalTokensGenerated = currentBatch.Count;

//                var currentTime = DateTime.UtcNow;
//                var elapsedTimeInSeconds = (currentTime - startTime).TotalSeconds;
//                var tokensPerSecond =  totalTokensGenerated / elapsedTimeInSeconds;

//                Console.WriteLine($"Tokens per second: {tokensPerSecond}");

//                //await Task.Delay(1);
//            }
//        }
//    }

//    public class BatchRequest
//    {
//        private readonly StreamingTokenDecoder _decoder;
//        private readonly DefaultSamplingPipeline _sampler;
//        private Conversation? _conversation;
//        private TaskCompletionSource<string> _tcs = new TaskCompletionSource<string>();
//        private Action _onComplete;
//        string _endToken;

//        public BatchRequest(Conversation conversation, Action onComplete, string endToken)
//        {
//            _sampler = new DefaultSamplingPipeline();
//            _conversation = conversation;
//            _decoder = new StreamingTokenDecoder(conversation.Executor.Context);
//            _onComplete = onComplete;
//            _endToken = endToken;
//        }

//        bool HasGenerated = false;
//        public void Sample()
//        {
//            if (_conversation.RequiresInference)
//            {
//                if (HasGenerated)
//                {
//                    var output = _decoder.Read();
//                    _tcs.TrySetResult(output);
//                    _onComplete(); 
//                }
//                return;
//            }

//            HasGenerated = true;
//            var ctx = _conversation.Executor.Context.NativeHandle;

//            var readOnlyData = _conversation.Sample();
//            var writableData = new float[readOnlyData.Length];
//            readOnlyData.CopyTo(writableData);

//            var token = _sampler.Sample(ctx, writableData, Array.Empty<LLamaToken>());
//            if(token.ToString() == _endToken)
//            {
//                var output = _decoder.Read();
//                _tcs.TrySetResult(output);
//                _onComplete();
//            }

//            _sampler.Accept(ctx, token);
//            _decoder.Add(token);
//            _conversation.Prompt(token);
//        }

//        public async Task<string> WaitForCompletion()
//        {
//            return await _tcs.Task;
//        }
//    }
//}
