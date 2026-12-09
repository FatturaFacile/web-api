// <copyright file="CopilotAnswerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// The answer of the ERP copilot.
/// </summary>
/// <param name="Mode">"analytics" for a governed query, "knowledge" for an answer from the company index.</param>
/// <param name="Answer">The answer to a knowledge question; <see langword="null"/> when the index holds nothing relevant.</param>
/// <param name="Explanation">What the query does (analytics) or why there is no answer (knowledge).</param>
/// <param name="Query">The structured query that was run (analytics).</param>
/// <param name="Data">The data of the query (analytics).</param>
/// <param name="Visualization">The suggested chart (analytics).</param>
/// <param name="Citations">The sources of the answer: records for an analytics answer, passages for a knowledge answer.</param>
public sealed record CopilotAnswerDto(
    string Mode,
    string? Answer,
    string? Explanation,
    JsonElement? Query,
    JsonElement? Data,
    JsonElement? Visualization,
    IReadOnlyList<JsonElement> Citations);
