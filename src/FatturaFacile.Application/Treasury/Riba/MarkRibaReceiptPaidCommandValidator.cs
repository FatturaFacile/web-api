// <copyright file="MarkRibaReceiptPaidCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Validates <see cref="MarkRibaReceiptPaidCommand"/>, worded like the Laravel rules of "RibaController::paid".
/// </summary>
public sealed class MarkRibaReceiptPaidCommandValidator : AbstractValidator<MarkRibaReceiptPaidCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MarkRibaReceiptPaidCommandValidator"/> class.
    /// </summary>
    public MarkRibaReceiptPaidCommandValidator()
    {
        this.Check((command, failures) => _ = ContractRules.Filled(failures, "paid_at", command.PaidAt, Presence.Required));
    }
}
