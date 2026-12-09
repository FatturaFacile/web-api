// <copyright file="ProviderResponse.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Orchestration;

/// <summary>
/// What a provider answered.
/// </summary>
/// <param name="Content">The text of the answer; empty for an embedding call.</param>
/// <param name="InputTokens">The tokens sent.</param>
/// <param name="OutputTokens">The tokens received.</param>
/// <param name="Embeddings">The vectors of an embedding call, in the order of the texts.</param>
public sealed record ProviderResponse(string Content, int InputTokens, int OutputTokens, IReadOnlyList<IReadOnlyList<double>> Embeddings);
