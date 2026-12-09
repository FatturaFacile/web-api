// <copyright file="RagHitDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.AiOrchestrator.Rag;

/// <summary>
/// A chunk found by the similarity search.
/// </summary>
/// <param name="Id">The identifier of the chunk.</param>
/// <param name="SourceEntityType">The type of the record the chunk comes from.</param>
/// <param name="SourceEntityId">The identifier of the record.</param>
/// <param name="ChunkIndex">The position of the chunk in the record.</param>
/// <param name="ChunkText">The text.</param>
/// <param name="Metadata">The metadata of the record, or <see langword="null"/>.</param>
/// <param name="RequiredRbacPermission">The permission the chunk requires, or <see langword="null"/>.</param>
/// <param name="Score">The cosine similarity, rounded to six decimals.</param>
public sealed record RagHitDto(
    Guid Id,
    string SourceEntityType,
    string SourceEntityId,
    int ChunkIndex,
    string ChunkText,
    JsonElement? Metadata,
    string? RequiredRbacPermission,
    double Score);
