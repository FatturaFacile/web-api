// <copyright file="ClmContractFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Contracts;

/// <summary>
/// The fields a CLM contract is drafted or changed with. A field that was not sent keeps its value on a change.
/// </summary>
public abstract record ClmContractFields
{
    /// <summary>Gets the legal entity that signs.</summary>
    public Optional<Guid?> LegalEntityId { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the kind of counterparty.</summary>
    public Optional<string?> CounterpartyType { get; init; }

    /// <summary>Gets the counterparty record.</summary>
    public Optional<Guid?> CounterpartyId { get; init; }

    /// <summary>Gets the counterparty name.</summary>
    public Optional<string?> CounterpartyName { get; init; }

    /// <summary>Gets the category.</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> EffectiveDate { get; init; }

    /// <summary>Gets the end of the current term.</summary>
    public Optional<DateOnly?> InitialEndDate { get; init; }

    /// <summary>Gets the renewal type.</summary>
    public Optional<string?> RenewalType { get; init; }

    /// <summary>Gets the months a renewal adds.</summary>
    public Optional<int?> RenewalTermMonths { get; init; }

    /// <summary>Gets the days of notice.</summary>
    public Optional<int?> TerminationNoticeDays { get; init; }

    /// <summary>Gets the total value.</summary>
    public Optional<decimal?> TotalContractValue { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the indexation rule.</summary>
    public Optional<string?> IndexationRule { get; init; }

    /// <summary>Gets the indexation percentage.</summary>
    public Optional<decimal?> IndexationPercentage { get; init; }

    /// <summary>Gets the next indexation day.</summary>
    public Optional<DateOnly?> NextIndexationDate { get; init; }

    /// <summary>Gets the governing law.</summary>
    public Optional<string?> GoverningLaw { get; init; }

    /// <summary>Gets the owner.</summary>
    public Optional<Guid?> OwnerUserId { get; init; }

    /// <summary>Gets a value indicating whether the contract needs the second signature of Articles 1341 and 1342.</summary>
    public Optional<bool?> RequiresDoubleSignatureArt1341 { get; init; }
}
