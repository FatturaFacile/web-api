// <copyright file="StampRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>A stamp duty rule.</summary>
public sealed record StampRuleDto
{
    /// <summary>Gets the rule.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the kind of bill.</summary>
    public string EffectType { get; init; } = string.Empty;

    /// <summary>Gets the rate per mille.</summary>
    public decimal RatePerMille { get; init; }

    /// <summary>Gets the block the duty is charged on.</summary>
    public decimal RoundingUnit { get; init; }

    /// <summary>Gets the smallest duty.</summary>
    public decimal MinAmount { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ValidTo { get; init; }

    /// <summary>Gets a value indicating whether the rule is used.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the legal reference.</summary>
    public string? LegalReference { get; init; }

    /// <summary>Gets a value indicating whether the rule is a read-only global default.</summary>
    public bool IsGlobal { get; init; }
}
