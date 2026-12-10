// <copyright file="ClmContractFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// The filters of the contract list; every filter that is null is not applied.
/// </summary>
public sealed record ClmContractFilter
{
    /// <summary>Gets the state to keep.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the category to keep.</summary>
    public string? Category { get; init; }

    /// <summary>Gets the kind of counterparty to keep.</summary>
    public string? CounterpartyType { get; init; }

    /// <summary>Gets the counterparty to keep.</summary>
    public Guid? CounterpartyId { get; init; }

    /// <summary>Gets the legal entity to keep.</summary>
    public Guid? LegalEntityId { get; init; }

    /// <summary>Gets the currency to keep.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the indexation rule to keep.</summary>
    public string? IndexationRule { get; init; }

    /// <summary>Gets the governing law to keep.</summary>
    public string? GoverningLaw { get; init; }

    /// <summary>Gets the radar bucket to keep.</summary>
    public string? RadarBucket { get; init; }

    /// <summary>Gets the number of days within which the notice deadline must fall.</summary>
    public int? DeadlineWithinDays { get; init; }

    /// <summary>Gets whether to keep the contracts that need (true) or do not need (false) the second signature.</summary>
    public bool? RequiresDoubleSignatureArt1341 { get; init; }

    /// <summary>Gets the text to look for in the number, the title and the counterparty name.</summary>
    public string? Search { get; init; }
}
