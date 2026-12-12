// <copyright file="SettleRebateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Rebates.Common;

namespace FatturaFacile.Application.Rebates.Settlements;

/// <summary>
/// Settles the open accruals of an agreement (Laravel "AgreementController::settle"): a credit note to the customer, or a claim on the
/// supplier.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
public sealed record SettleRebateCommand(Guid AgreementId) : ICommand<RebateSettlementDto>, ITransactionalRequest
{
    /// <summary>Gets the VAT rate of the credit note, required for a customer agreement.</summary>
    public Optional<decimal?> TaxRate { get; init; }

    /// <summary>Gets the settlement date; today when not sent.</summary>
    public Optional<DateOnly?> SettledOn { get; init; }

    /// <summary>Gets the notes of the settlement and of the credit note.</summary>
    public Optional<string?> Notes { get; init; }
}
