// <copyright file="RematchInvoiceMatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Validates <see cref="RematchInvoiceMatchCommand"/> (Laravel "RematchInvoiceRequest").
/// </summary>
public sealed class RematchInvoiceMatchCommandValidator : AbstractValidator<RematchInvoiceMatchCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RematchInvoiceMatchCommandValidator"/> class.
    /// </summary>
    public RematchInvoiceMatchCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
            FulfilmentValidation.OptionalText(command.Reason, "reason", ProcurementLimits.CommentsMaxLength, context));
    }
}
