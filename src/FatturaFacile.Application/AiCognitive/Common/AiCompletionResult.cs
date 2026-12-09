// <copyright file="AiCompletionResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// The answer of a model call with its telemetry.
/// </summary>
/// <param name="Content">The answer.</param>
/// <param name="Provider">The provider that answered.</param>
/// <param name="Model">The model that answered.</param>
/// <param name="PromptTokens">The tokens of the prompt.</param>
/// <param name="CompletionTokens">The tokens of the answer.</param>
/// <param name="LatencyMs">The duration of the call in milliseconds.</param>
/// <param name="CacheHit">True when the answer came from the cache.</param>
/// <param name="PiiMasked">True when personal data was masked.</param>
/// <param name="CostUsd">The cost in US dollars.</param>
public sealed record AiCompletionResult(
    string Content,
    string Provider,
    string Model,
    int PromptTokens = 0,
    int CompletionTokens = 0,
    int LatencyMs = 0,
    bool CacheHit = false,
    bool PiiMasked = false,
    decimal CostUsd = 0m)
{
    /// <summary>Gets all the tokens of the call.</summary>
    public int TotalTokens => PromptTokens + CompletionTokens;

    /// <summary>Reads the answer as a JSON object, tolerating a Markdown code fence around it.</summary>
    /// <returns>The object, or <see langword="null"/> when the answer is not a JSON object.</returns>
    public JsonObject? Json() => AiAnswerReader.ReadObject(Content);
}
