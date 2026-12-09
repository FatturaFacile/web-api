// <copyright file="SuggestionOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// What the approval of a suggestion created: a record, or nothing for an alert that was only acknowledged.
/// </summary>
/// <param name="EntityType">The type of the record ("quotes", "purchase_orders", "contacts"), or <see langword="null"/>.</param>
/// <param name="EntityId">The record, or <see langword="null"/>.</param>
public sealed record SuggestionOutcome(string? EntityType, Guid? EntityId)
{
    /// <summary>Gets the outcome of a suggestion that only records the decision.</summary>
    public static SuggestionOutcome Acknowledged { get; } = new(EntityType: null, EntityId: null);
}
