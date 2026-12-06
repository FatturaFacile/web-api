// <copyright file="PrivacySuggestedRetention.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Privacy;

/// <summary>
/// A suggested retention period of a table, as data the company must confirm: an operational suggestion, not a legal
/// requirement, never applied automatically.
/// </summary>
/// <param name="EntryKey">The key of the registered table.</param>
/// <param name="Days">The suggested days.</param>
/// <param name="Rationale">The reason of the suggestion.</param>
public sealed record PrivacySuggestedRetention(string EntryKey, int Days, string Rationale)
{
    /// <summary>
    /// Gets the suggestions of the registered tables (only tables that can age out can appear).
    /// </summary>
    public static IReadOnlyList<PrivacySuggestedRetention> All { get; } =
    [
        new(PersonalDataRegistry.ContactPersons, 1095, "Contact persons of customers not updated for three years."),
    ];
}
