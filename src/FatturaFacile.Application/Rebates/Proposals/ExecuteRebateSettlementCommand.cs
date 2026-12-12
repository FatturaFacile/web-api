// <copyright file="ExecuteRebateSettlementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Executes an approved settlement proposal ("POST /api/v1/rebates/settlement-proposals/{id}/execute"): the supplier is asked for a credit
/// note, an active charge invoice is issued, or the amount is set off against an open payable of the supplier.
/// </summary>
/// <param name="SettlementId">The proposal.</param>
public sealed record ExecuteRebateSettlementCommand(Guid SettlementId) : ICommand<RebateSettlementDto>, ITransactionalRequest, IRebateSettlementStep
{
    /// <inheritdoc/>
    public Optional<int?> Version { get; init; }

    /// <summary>Gets the day of the execution; today when not sent.</summary>
    public Optional<DateOnly?> ExecutedOn { get; init; }

    /// <summary>Gets the payables account a set-off debits; without it the set-off is not posted in the ledger.</summary>
    public Optional<Guid?> PayablesAccountId { get; init; }

    /// <summary>Gets the VAT account a set-off with VAT credits.</summary>
    public Optional<Guid?> VatAccountId { get; init; }
}
