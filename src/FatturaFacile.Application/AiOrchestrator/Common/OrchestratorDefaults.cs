// <copyright file="OrchestratorDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiOrchestrator;

namespace FatturaFacile.Application.AiOrchestrator.Common;

/// <summary>
/// The platform defaults of the orchestrator (Laravel "config/ai_orchestrator.php"). The prices and the rates are indicative.
/// </summary>
public static class OrchestratorDefaults
{
    /// <summary>The model used when a budget overrun degrades a capability and the policy names no local model.</summary>
    private const string FallbackLocalModel = "llama3.3:70b";

    private static readonly Dictionary<string, string> LocalDefaults = new(StringComparer.Ordinal)
    {
        [TaskCapabilities.ChatCopilot] = "llama3.3:70b",
        [TaskCapabilities.DocumentVisionOcr] = "qwen2.5vl:7b",
        [TaskCapabilities.TextEmbeddingsRag] = "nomic-embed-text",
        [TaskCapabilities.CodeAndFormulaGeneration] = "qwen2.5-coder:32b",
        [TaskCapabilities.AnomalyClassification] = "llama3.3:70b",
    };

    private static readonly Dictionary<string, IReadOnlyList<string>> PresetsByProvider = new(StringComparer.Ordinal)
    {
        [OrchestratorProviders.GoogleGemini] = ["gemini-2.5-pro", "gemini-2.5-flash", "text-embedding-004"],
        [OrchestratorProviders.OpenAi] = ["gpt-4o", "gpt-4o-mini", "text-embedding-3-small", "text-embedding-3-large"],
        [OrchestratorProviders.GitHubCopilotModels] = ["openai/gpt-4o", "openai/gpt-4o-mini", "meta/llama-3.3-70b-instruct", "openai/text-embedding-3-small"],
        [OrchestratorProviders.AnthropicClaude] = ["claude-3-7-sonnet-latest", "claude-3-5-haiku-latest"],
        [OrchestratorProviders.LocalOllama] = ["llama3.3:70b", "mistral-nemo", "qwen2.5vl:7b", "qwen2.5-coder:32b", "nomic-embed-text"],
        [OrchestratorProviders.LocalVllm] = ["meta-llama/Llama-3.3-70B-Instruct", "mistralai/Mistral-Nemo-Instruct-2407", "Qwen/Qwen2.5-VL-7B-Instruct"],
    };

    private static readonly Dictionary<string, decimal> UsdRates = new(StringComparer.Ordinal)
    {
        [BudgetCurrencies.Usd] = 1.0m,
        [BudgetCurrencies.Eur] = 0.92m,
        [BudgetCurrencies.Chf] = 0.88m,
    };

    /// <summary>Gets the local model of a capability.</summary>
    /// <param name="capability">The capability.</param>
    /// <returns>The model.</returns>
    public static string LocalModel(string capability) =>
        LocalDefaults.TryGetValue(capability, out var model) ? model : FallbackLocalModel;

    /// <summary>Gets the model identifiers the console suggests for a provider.</summary>
    /// <param name="provider">The provider.</param>
    /// <returns>The identifiers.</returns>
    public static IReadOnlyList<string> ModelPresets(string provider) =>
        PresetsByProvider.TryGetValue(provider, out var presets) ? presets : [];

    /// <summary>Converts an amount between two budget currencies through the indicative rates in units of one USD.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="from">The currency of the amount.</param>
    /// <param name="to">The target currency.</param>
    /// <returns>The converted amount; the amount itself when a currency is unknown or both are the same.</returns>
    public static decimal Convert(decimal amount, string from, string to)
    {
        var fromRate = Rate(from);
        var toRate = Rate(to);
        return string.Equals(from, to, StringComparison.Ordinal) || fromRate == 0m || toRate == 0m ? amount : amount / fromRate * toRate;
    }

    private static decimal Rate(string currency) => UsdRates.TryGetValue(currency, out var rate) ? rate : 0m;
}
