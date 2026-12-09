// <copyright file="KnowledgePassage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// A passage of the knowledge index found for a question.
/// </summary>
/// <param name="Score">The cosine similarity to the question, rounded to four decimals.</param>
/// <param name="SourceType">The kind of source.</param>
/// <param name="SourceId">The identifier of the source.</param>
/// <param name="Content">The text of the passage.</param>
/// <param name="Route">The route of the source record, when it has one.</param>
public sealed record KnowledgePassage(double Score, string SourceType, string SourceId, string Content, string? Route);
