// <copyright file="UpsertRagEmbeddingResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Rag;

/// <summary>
/// The outcome of the indexing of a record.
/// </summary>
/// <param name="Chunks">The number of chunks stored.</param>
/// <param name="Provider">The provider that computed the embeddings, or <see langword="null"/> for an empty text.</param>
/// <param name="Model">The model, or <see langword="null"/> for an empty text.</param>
/// <param name="InputTokens">The tokens sent.</param>
/// <param name="Cost">The estimated cost with six decimals.</param>
/// <param name="Currency">The currency of the cost, or <see langword="null"/> for an empty text.</param>
/// <param name="PiiRedactedCount">How many personal data items were hidden before the call.</param>
public sealed record UpsertRagEmbeddingResultDto(int Chunks, string? Provider, string? Model, int InputTokens, string Cost, string? Currency, int PiiRedactedCount);
