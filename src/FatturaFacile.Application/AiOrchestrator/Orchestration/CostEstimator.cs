// <copyright file="CostEstimator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Domain.AiOrchestrator;

namespace FatturaFacile.Application.AiOrchestrator.Orchestration;

/// <summary>
/// Estimates the cost of a call from the tokens (Laravel "CostEstimator"). The prices are indicative list prices in USD per one
/// million tokens (Laravel "config/ai_orchestrator.php") and must be checked against the contract of the vendor: they feed the
/// budget guard and the cost report, not an invoice. A local model costs nothing.
/// </summary>
public static class CostEstimator
{
    private const string Wildcard = "*";

    private static readonly Dictionary<string, (string Prefix, decimal Input, decimal Output)[]> Prices = new(StringComparer.Ordinal)
    {
        [OrchestratorProviders.GoogleGemini] = [("gemini-2.5-pro", 1.25m, 10.0m), ("gemini-2.5-flash", 0.30m, 2.50m), ("text-embedding", 0.15m, 0m), ("*", 1.25m, 10.0m)],
        [OrchestratorProviders.OpenAi] = [("gpt-4o-mini", 0.15m, 0.60m), ("gpt-4o", 2.50m, 10.0m), ("text-embedding-3-small", 0.02m, 0m), ("text-embedding-3-large", 0.13m, 0m), ("*", 2.50m, 10.0m)],
        [OrchestratorProviders.GitHubCopilotModels] = [("openai/gpt-4o-mini", 0.15m, 0.60m), ("openai/gpt-4o", 2.50m, 10.0m), ("*", 2.50m, 10.0m)],
        [OrchestratorProviders.AnthropicClaude] = [("claude-3-5-haiku", 0.80m, 4.0m), ("*", 3.0m, 15.0m)],
        [OrchestratorProviders.LocalOllama] = [("*", 0m, 0m)],
        [OrchestratorProviders.LocalVllm] = [("*", 0m, 0m)],
    };

    /// <summary>Estimates the cost of a call.</summary>
    /// <param name="provider">The provider.</param>
    /// <param name="model">The model; the first price whose prefix the model name contains applies.</param>
    /// <param name="inputTokens">The tokens sent.</param>
    /// <param name="outputTokens">The tokens received.</param>
    /// <param name="currency">The currency of the budget.</param>
    /// <returns>The cost in the currency.</returns>
    public static decimal Estimate(string provider, string model, int inputTokens, int outputTokens, string currency)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentNullException.ThrowIfNull(model);
        var (input, output) = PriceOf(provider, model);
        var usd = (inputTokens * input) + (outputTokens * output);
        return Math.Round(OrchestratorDefaults.Convert(usd / 1_000_000m, BudgetCurrencies.Usd, currency), 6, MidpointRounding.AwayFromZero);
    }

    /// <summary>Formats a cost the way the API returns it.</summary>
    /// <param name="cost">The cost.</param>
    /// <returns>The cost with six decimals.</returns>
    public static string Format(decimal cost) => cost.ToString("0.000000", CultureInfo.InvariantCulture);

    private static (decimal Input, decimal Output) PriceOf(string provider, string model)
    {
        if (!Prices.TryGetValue(provider, out var table))
        {
            return (0m, 0m);
        }

        foreach (var (prefix, input, output) in table)
        {
            if (!string.Equals(prefix, Wildcard, StringComparison.Ordinal) && model.Contains(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return (input, output);
            }
        }

        var (_, fallbackInput, fallbackOutput) = Array.Find(table, p => string.Equals(p.Prefix, Wildcard, StringComparison.Ordinal));
        return (fallbackInput, fallbackOutput);
    }
}
