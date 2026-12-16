// <copyright file="ProposalFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Proposals;

/// <summary>What narrows the dunning proposal.</summary>
public sealed record ProposalFilters
{
    /// <summary>Gets the jurisdiction to keep.</summary>
    public string? Jurisdiction { get; init; }

    /// <summary>Gets the currency to keep.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the customer to keep.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the proposed level to keep.</summary>
    public int? Level { get; init; }

    /// <summary>Gets a value indicating whether the excluded items are listed too.</summary>
    public bool IncludeExcluded { get; init; }

    /// <summary>Gets the text the customer name or the document number must contain.</summary>
    public string? Search { get; init; }

    /// <summary>Gets the open items to keep.</summary>
    public IReadOnlyList<Guid>? ItemIds { get; init; }
}
