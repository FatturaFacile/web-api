// <copyright file="GroupDictionaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The codes and companies of the group consolidation screens.</summary>
public sealed record GroupDictionaryDto
{
    /// <summary>Gets the accounting standards.</summary>
    public IReadOnlyList<GroupOptionDto> Standards { get; init; } = [];

    /// <summary>Gets the presentation currencies.</summary>
    public IReadOnlyList<string> Currencies { get; init; } = [];

    /// <summary>Gets the functional currencies.</summary>
    public IReadOnlyList<string> NodeCurrencies { get; init; } = [];

    /// <summary>Gets the consolidation methods.</summary>
    public IReadOnlyList<GroupOptionDto> Methods { get; init; } = [];

    /// <summary>Gets the account natures.</summary>
    public IReadOnlyList<GroupOptionDto> Natures { get; init; } = [];

    /// <summary>Gets the journal phases.</summary>
    public IReadOnlyList<GroupOptionDto> Phases { get; init; } = [];

    /// <summary>Gets the perimeter statuses.</summary>
    public IReadOnlyList<GroupOptionDto> Statuses { get; init; } = [];

    /// <summary>Gets the intercompany tags.</summary>
    public IReadOnlyList<GroupOptionDto> IcTags { get; init; } = [];

    /// <summary>Gets the rate types.</summary>
    public IReadOnlyList<GroupOptionDto> RateTypes { get; init; } = [];

    /// <summary>Gets the lot kinds.</summary>
    public IReadOnlyList<GroupOptionDto> LotKinds { get; init; } = [];

    /// <summary>Gets the goodwill policies.</summary>
    public IReadOnlyList<GroupOptionDto> GoodwillPolicies { get; init; } = [];

    /// <summary>Gets the statement sections.</summary>
    public IReadOnlyList<GroupOptionDto> Sections { get; init; } = [];

    /// <summary>Gets the countries.</summary>
    public IReadOnlyList<string> Countries { get; init; } = [];

    /// <summary>Gets the companies the caller can add.</summary>
    public IReadOnlyList<GroupCompanyDto> Companies { get; init; } = [];
}
