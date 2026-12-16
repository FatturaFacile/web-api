// <copyright file="AllocateContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Allocations;

/// <summary>Allocates a contract, all or part of its notional, to a customer or supplier invoice or an order.</summary>
public sealed record AllocateContractCommand : ICommand<AllocationDto>, ITransactionalRequest
{
    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; init; }

    /// <summary>Gets the type of the document, one of the commercial item types.</summary>
    public Optional<string?> ItemType { get; init; }

    /// <summary>Gets the document.</summary>
    public Optional<Guid?> ItemId { get; init; }

    /// <summary>Gets the amount to allocate, in the currency of the document.</summary>
    public Optional<decimal?> AllocatedAmount { get; init; }
}
