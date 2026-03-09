# Mixtral 8x7B Test

> **Archived** — This project is no longer actively maintained. It served as an early experiment with Mixture of Experts (MoE) model inference in March 2024.

## Description

A C#/.NET 8 console application for experimenting with local LLM inference using [LLamaSharp](https://github.com/SciSharp/LLamaSharp). Originally created to test Mixtral 8x7B and other GGUF-quantized models (Hermes-2-Pro-Mistral-7B, Wizard-Vicuna-13B, Meta-Llama-3-8B).

### Examples included

- **Bob** — Interactive story generation with token/sec benchmarking (Llama 3 8B, flash attention, Q4 KV cache)
- **BatchInference** — Concurrent batched inference using `BatchedExecutor` for parallel request handling
- **BatchedExecutorFork** — Shared-cache generation with tree-branching conversations (fork/split)
- **BatchedExecutorRewind** — Generate-then-rewind loop for exploring alternative continuations
- **TalkToYourself** — Two-agent dialog (Alice & Bob) sharing the same model weights across separate contexts
- **MoralEngine** — Selenium-driven automation of MIT's Moral Machine, using LLM inference to make ethical trolley-problem decisions
- **GetEmbeddings** — Extract and display text embeddings from GGUF models
- **TreeOfThought** — Placeholder for tree-of-thought reasoning (stub)

## Tech Stack

- .NET 8 / C#
- [LLamaSharp](https://github.com/SciSharp/LLamaSharp) 0.21.0 (with CUDA 12 backend)
- [Spectre.Console](https://spectreconsole.net/) 0.49.1
- [Selenium WebDriver](https://www.selenium.dev/) 4.27.0
- Visual Studio 2022 (v17.9)

## Usage

1. Download a GGUF model and place it in a `Models/` directory
2. Update the model path in the example you want to run
3. `dotnet run`

## License

MIT
