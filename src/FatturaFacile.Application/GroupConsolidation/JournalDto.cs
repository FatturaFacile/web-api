// <copyright file="JournalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A consolidation journal.</summary>
public sealed record JournalDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the phase.</summary>
    public string Phase { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the translation key.</summary>
    public string? DescriptionKey { get; init; }

    /// <summary>Gets the description parameters.</summary>
    public IReadOnlyDictionary<string, string>? DescriptionParams { get; init; }

    /// <summary>Gets a value indicating whether a run generated it.</summary>
    public bool IsAutomatic { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Rationale { get; init; }

    /// <summary>Gets the total debit.</summary>
    public string TotalDebit { get; init; } = string.Empty;

    /// <summary>Gets the total credit.</summary>
    public string TotalCredit { get; init; } = string.Empty;

    /// <summary>Gets the number of lines.</summary>
    public int LinesCount { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the lines, when a single journal is read.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<JournalLineDto>? Lines { get; init; }
}
