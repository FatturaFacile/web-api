// <copyright file="SettleContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Settlement;

/// <summary>Settles a share of a contract at the locked-in rate, for an allocation or directly at maturity, and computes the realised result.</summary>
public sealed record SettleContractCommand : ICommand<SettlementResultDto>, ITransactionalRequest
{
    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; init; }

    /// <summary>Gets the settlement day.</summary>
    public Optional<DateOnly?> SettlementDate { get; init; }

    /// <summary>Gets the allocation to settle; absent settles the contract directly.</summary>
    public Optional<Guid?> AllocationId { get; init; }

    /// <summary>
    /// Gets the amount to settle: in the currency of the document for an allocation, in the buy currency for a direct settlement. Absent settles
    /// what is left.
    /// </summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the spot rate of the day; absent looks it up.</summary>
    public Optional<decimal?> SpotRate { get; init; }

    /// <summary>Gets whether the entries are posted to the general ledger at once.</summary>
    public Optional<bool?> PostToLedger { get; init; }
}
