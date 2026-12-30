// <copyright file="GoodwillDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The goodwill or badwill of one entity, year by year.</summary>
public sealed record GoodwillDto
{
    /// <summary>Gets the entity.</summary>
    public Guid NodeId { get; init; }

    /// <summary>Gets the name of the entity.</summary>
    public string NodeName { get; init; } = string.Empty;

    /// <summary>Gets the consolidation method.</summary>
    public string Method { get; init; } = string.Empty;

    /// <summary>Gets the goodwill policy.</summary>
    public string GoodwillPolicy { get; init; } = string.Empty;

    /// <summary>Gets the amortization years.</summary>
    public int? Years { get; init; }

    /// <summary>Gets the difference at acquisition.</summary>
    public string InitialDifference { get; init; } = string.Empty;

    /// <summary>Gets whether it is goodwill, badwill or none.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the fair value step-up.</summary>
    public string FairValueStepup { get; init; } = string.Empty;

    /// <summary>Gets the years.</summary>
    public IReadOnlyList<GoodwillRowDto> Rows { get; init; } = [];
}
