// <copyright file="ComputeMtmCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Valuations;

/// <summary>Values a contract at a date with the effective and ineffective split and the accounting entry of the change.</summary>
public sealed record ComputeMtmCommand : ICommand<MtmResultDto>, ITransactionalRequest
{
    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; init; }

    /// <summary>Gets the valuation day; today when absent.</summary>
    public Optional<DateOnly?> ValuationDate { get; init; }

    /// <summary>Gets whether the entry is posted to the general ledger at once.</summary>
    public Optional<bool?> PostToLedger { get; init; }
}
