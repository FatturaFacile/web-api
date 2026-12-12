// <copyright file="MarkRibaReceiptUnpaidCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Validates <see cref="MarkRibaReceiptUnpaidCommand"/>, worded like the Laravel rules of "RibaController::unpaid".
/// </summary>
public sealed class MarkRibaReceiptUnpaidCommandValidator : AbstractValidator<MarkRibaReceiptUnpaidCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MarkRibaReceiptUnpaidCommandValidator"/> class.
    /// </summary>
    public MarkRibaReceiptUnpaidCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, RibaReceipt.UnpaidReasonMaxLength);
            _ = ContractRules.Filled(failures, "unpaid_at", command.UnpaidAt, Presence.Required);
            ContractRules.Amount(failures, "fee", command.Fee, Presence.Optional, 0m, CreateRibaBatchCommandValidator.MaxAmount);
        });
    }
}
