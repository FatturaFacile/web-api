// <copyright file="ProposeRebateSettlementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Proposes the settlement of the open accruals of a supplier agreement ("POST /api/v1/rebates/agreements/{id}/settlement-proposals"): the
/// accruals are gathered in a draft proposal with its analytical breakdown, the VAT and the way it will be executed.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
public sealed record ProposeRebateSettlementCommand(Guid AgreementId) : ICommand<RebateSettlementDto>, ITransactionalRequest
{
    /// <summary>Gets the way the proposal is executed: "credit_note_request", "charge_invoice" or "ap_set_off".</summary>
    public Optional<string?> ExecutionMode { get; init; }

    /// <summary>Gets the VAT rate, required unless the proposal is a set-off.</summary>
    public Optional<decimal?> TaxRate { get; init; }

    /// <summary>Gets the supplier invoice to set the rebate off against, required for a set-off.</summary>
    public Optional<Guid?> PassiveInvoiceId { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
