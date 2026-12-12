// <copyright file="ConfirmPaymentBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Validates <see cref="ConfirmPaymentBatchCommand"/>, worded like the Laravel rules of the confirmation.
/// </summary>
public sealed class ConfirmPaymentBatchCommandValidator : AbstractValidator<ConfirmPaymentBatchCommand>
{
    /// <summary>The longest bank reference.</summary>
    public const int BankReferenceMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfirmPaymentBatchCommandValidator"/> class.
    /// </summary>
    public ConfirmPaymentBatchCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "bank_reference", command.BankReference, Presence.Required, BankReferenceMaxLength);
            _ = ContractRules.Filled(failures, "value_date", command.ValueDate, Presence.Optional);
        });
    }
}
