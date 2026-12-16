// <copyright file="CreateCaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>
/// Opens a collection case on the overdue invoices of a customer: all of them, or the ones given. The default dunning strategy
/// applies unless one is given. An invoice is in one open case at a time.
/// </summary>
public sealed record CreateCaseCommand : ICommand<CollectionCaseDto>, ITransactionalRequest
{
    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the invoices to collect, as sent; every overdue invoice of the customer when left out.</summary>
    public Optional<IReadOnlyList<string>?> InvoiceIds { get; init; }

    /// <summary>Gets the dunning strategy; the default strategy when left out.</summary>
    public Optional<Guid?> StrategyId { get; init; }

    /// <summary>Gets the collector who works the case.</summary>
    public Optional<Guid?> CollectorId { get; init; }

    /// <summary>Gets the priority: low, normal or high.</summary>
    public Optional<string?> Priority { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
