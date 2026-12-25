// <copyright file="MarkInlNotificationSentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates <see cref="MarkInlNotificationSentCommand"/>.</summary>
public sealed class MarkInlNotificationSentCommandValidator : AbstractValidator<MarkInlNotificationSentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="MarkInlNotificationSentCommandValidator"/> class.</summary>
    public MarkInlNotificationSentCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => TaxPaymentChecks.Text(context, "protocol_reference", command.ProtocolReference, 120));
    }
}
