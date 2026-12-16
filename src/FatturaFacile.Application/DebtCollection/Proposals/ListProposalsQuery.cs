// <copyright file="ListProposalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Proposals;

/// <summary>Builds the automatic dunning proposal. The filters arrive as query-string text and are checked by the validator.</summary>
public sealed record ListProposalsQuery : IQuery<ProposalDto>
{
    /// <summary>Gets the day the proposal is built for, "yyyy-MM-dd"; today by default.</summary>
    public Optional<string?> AsOf { get; init; }

    /// <summary>Gets the jurisdiction to keep.</summary>
    public Optional<string?> Jurisdiction { get; init; }

    /// <summary>Gets the currency to keep.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the customer to keep.</summary>
    public Optional<string?> CustomerId { get; init; }

    /// <summary>Gets the proposed level to keep.</summary>
    public Optional<string?> Level { get; init; }

    /// <summary>Gets the flag that lists the excluded items too.</summary>
    public Optional<string?> IncludeExcluded { get; init; }

    /// <summary>Gets the text the customer name or the document number must contain.</summary>
    public Optional<string?> Search { get; init; }
}
