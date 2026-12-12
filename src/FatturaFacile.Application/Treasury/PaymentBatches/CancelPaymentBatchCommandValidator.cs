// <copyright file="CancelPaymentBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Validates <see cref="CancelPaymentBatchCommand"/>: the reason, when sent, is a text of at most 1000 characters.
/// </summary>
public sealed class CancelPaymentBatchCommandValidator : AbstractValidator<CancelPaymentBatchCommand>
{
    /// <summary>The longest reason.</summary>
    public const int ReasonMaxLength = 1000;

    /// <summary>
    /// Initializes a new instance of the <see cref="CancelPaymentBatchCommandValidator"/> class.
    /// </summary>
    public CancelPaymentBatchCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, ReasonMaxLength));
    }
}
