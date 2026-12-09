// <copyright file="GetSuggestionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Reads one suggestion with the source text, the proposed ERP action, the field confidences and the reasoning, whatever its status,
/// so decided items stay readable.
/// </summary>
/// <param name="Id">The suggestion.</param>
public sealed record GetSuggestionQuery(Guid Id) : IQuery<SuggestionDto>;
