// <copyright file="SuggestionListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AiCognitive;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// The columns of the suggestion grid: filtering, sorting and the distinct values of a column.
/// </summary>
public static class SuggestionListing
{
    /// <summary>Gets the columns of the grid.</summary>
    public static GridColumnMap<CognitiveSuggestion> Columns { get; } = new GridColumnMap<CognitiveSuggestion>()
        .Add("id", s => s.Id)
        .Add("kind", s => s.Kind)
        .Add("workflow", s => s.Workflow)
        .Add("source_type", s => s.SourceType)
        .Add("source_reference", s => s.SourceReference)
        .Add("confidence", s => s.Confidence)
        .Add("amount", s => s.Amount)
        .Add("status", s => s.Status)
        .Add("priority", s => s.Priority)
        .Add("provider_used", s => s.ProviderUsed)
        .Add("model_used", s => s.ModelUsed)
        .Add("expires_at", s => s.ExpiresAt)
        .Add("created_at", s => s.CreatedAt);
}
