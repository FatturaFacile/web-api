// <copyright file="LookupsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Lookups;

/// <summary>The option lists of the dunning module.</summary>
public sealed record LookupsDto
{
    /// <summary>Gets the dunning levels.</summary>
    public IReadOnlyList<int> Levels { get; init; } = [];

    /// <summary>Gets the channels.</summary>
    public IReadOnlyList<string> Channels { get; init; } = [];

    /// <summary>Gets the jurisdictions.</summary>
    public IReadOnlyList<string> Jurisdictions { get; init; } = [];

    /// <summary>Gets the exclusion types.</summary>
    public IReadOnlyList<string> ExclusionTypes { get; init; } = [];

    /// <summary>Gets the kinds of notice.</summary>
    public IReadOnlyList<string> NoticeKinds { get; init; } = [];

    /// <summary>Gets the statuses of a notice.</summary>
    public IReadOnlyList<string> NoticeStatuses { get; init; } = [];

    /// <summary>Gets the kinds of PEC receipt.</summary>
    public IReadOnlyList<string> ReceiptKinds { get; init; } = [];

    /// <summary>Gets the interest bases.</summary>
    public IReadOnlyList<string> InterestBases { get; init; } = [];

    /// <summary>Gets the kinds of interest rate.</summary>
    public IReadOnlyList<string> InterestKinds { get; init; } = [];

    /// <summary>Gets the currencies.</summary>
    public IReadOnlyList<string> Currencies { get; init; } = [];

    /// <summary>Gets the statuses of a payment plan.</summary>
    public IReadOnlyList<string> PlanStatuses { get; init; } = [];

    /// <summary>Gets the codes of the notice texts.</summary>
    public IReadOnlyList<string> TemplateCodes { get; init; } = [];
}
