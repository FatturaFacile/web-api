// <copyright file="OverrideInvoiceMatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Validates <see cref="OverrideInvoiceMatchCommand"/> (Laravel "OverrideInvoiceMatchRequest": a reason of 5 to 2000 characters).
/// </summary>
public sealed class OverrideInvoiceMatchCommandValidator : AbstractValidator<OverrideInvoiceMatchCommand>
{
    /// <summary>
    /// The shortest reason of an override.
    /// </summary>
    public const int MinReasonLength = 5;

    /// <summary>
    /// Initializes a new instance of the <see cref="OverrideInvoiceMatchCommandValidator"/> class.
    /// </summary>
    public OverrideInvoiceMatchCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            FulfilmentValidation.RequiredText(command.Reason, "reason", ProcurementLimits.CommentsMaxLength, context);
            if (!string.IsNullOrWhiteSpace(command.Reason) && command.Reason.Length < MinReasonLength)
            {
                context.AddFailure("reason", "The reason field must be at least 5 characters.");
            }
        });
    }
}
