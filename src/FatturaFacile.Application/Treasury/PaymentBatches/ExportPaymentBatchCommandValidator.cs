// <copyright file="ExportPaymentBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Validates <see cref="ExportPaymentBatchCommand"/>: the protocol, when sent, is a text that fits its column.
/// </summary>
public sealed class ExportPaymentBatchCommandValidator : AbstractValidator<ExportPaymentBatchCommand>
{
    /// <summary>The longest protocol.</summary>
    public const int ProtocolMaxLength = 30;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportPaymentBatchCommandValidator"/> class.
    /// </summary>
    public ExportPaymentBatchCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "protocol", command.Protocol, Presence.Optional, ProtocolMaxLength));
    }
}
