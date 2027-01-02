// <copyright file="SentimentAnalysis.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// The sentiment of a comment.
/// </summary>
/// <param name="Score">From -1 to 1.</param>
/// <param name="Label">"positive", "neutral" or "negative".</param>
/// <param name="Topics">The themes mentioned.</param>
public sealed record SentimentAnalysis(decimal Score, string Label, IReadOnlyList<string> Topics);
