// <copyright file="CancelRfqCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Validates <see cref="CancelRfqCommand"/> (Laravel "CancelRfqRequest").
/// </summary>
public sealed class CancelRfqCommandValidator : AbstractValidator<CancelRfqCommand>
{
    /// <summary>
    /// The longest reason.
    /// </summary>
    public const int ReasonMaxLength = 1000;

    /// <summary>
    /// Initializes a new instance of the <see cref="CancelRfqCommandValidator"/> class.
    /// </summary>
    public CancelRfqCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => RfqRules.MaxLength(context, "reason", command.Reason, ReasonMaxLength));
    }
}
