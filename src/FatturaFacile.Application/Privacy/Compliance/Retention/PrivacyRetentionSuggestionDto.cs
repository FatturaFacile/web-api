// <copyright file="PrivacyRetentionSuggestionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Compliance.Retention;

/// <summary>
/// A suggested retention period of a table, to be confirmed by the company.
/// </summary>
/// <param name="EntryKey">The key of the registered table.</param>
/// <param name="Label">The display name.</param>
/// <param name="PersonalColumns">The columns that are anonymised.</param>
/// <param name="AgeColumn">The timestamp column the rows age out by.</param>
/// <param name="SuggestedRetentionDays">The suggested days.</param>
/// <param name="Rationale">The reason of the suggestion.</param>
/// <param name="RequiresConfirmation">Always <see langword="true"/>.</param>
/// <param name="AppliedAutomatically">Always <see langword="false"/>.</param>
/// <param name="Basis">The legal standing of the suggestion.</param>
/// <param name="CurrentPolicy">The policy the company already has, if any.</param>
public sealed record PrivacyRetentionSuggestionDto(
    string EntryKey,
    string Label,
    IReadOnlyList<string> PersonalColumns,
    string? AgeColumn,
    int SuggestedRetentionDays,
    string Rationale,
    bool RequiresConfirmation,
    bool AppliedAutomatically,
    string Basis,
    PrivacySuggestionPolicyDto? CurrentPolicy);
