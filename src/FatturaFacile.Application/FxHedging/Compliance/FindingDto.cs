// <copyright file="FindingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.FxHedging.Compliance;

/// <summary>An entry of the safe harbour audit trail.</summary>
public sealed record FindingDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the type of the subject that was checked.</summary>
    public string SubjectType { get; init; } = string.Empty;

    /// <summary>Gets the subject.</summary>
    public Guid SubjectId { get; init; }

    /// <summary>Gets the rule that was checked.</summary>
    public string Rule { get; init; } = string.Empty;

    /// <summary>Gets the verdict: breach or missing_rate.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the rate that was applied, in percent.</summary>
    public decimal? AppliedRate { get; init; }

    /// <summary>Gets the safe harbour rate, in percent.</summary>
    public decimal? ReferenceRate { get; init; }

    /// <summary>Gets the distance from the safe harbour rate, in percentage points.</summary>
    public decimal? Delta { get; init; }

    /// <summary>Gets the base of the hidden distribution.</summary>
    public decimal HiddenDistributionBase { get; init; }

    /// <summary>Gets the withholding tax at risk.</summary>
    public decimal WithholdingTaxAmount { get; init; }

    /// <summary>Gets a value indicating whether the operation was blocked.</summary>
    public bool Blocked { get; init; }

    /// <summary>Gets the details of the check.</summary>
    public JsonElement? Detail { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
