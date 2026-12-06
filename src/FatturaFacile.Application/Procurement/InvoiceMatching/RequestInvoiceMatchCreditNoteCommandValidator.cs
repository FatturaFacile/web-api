// <copyright file="RequestInvoiceMatchCreditNoteCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Validates <see cref="RequestInvoiceMatchCreditNoteCommand"/> (Laravel "RequestCreditNoteRequest").
/// </summary>
public sealed class RequestInvoiceMatchCreditNoteCommandValidator : AbstractValidator<RequestInvoiceMatchCreditNoteCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RequestInvoiceMatchCreditNoteCommandValidator"/> class.
    /// </summary>
    public RequestInvoiceMatchCreditNoteCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            FulfilmentValidation.RequiredText(command.Reason, "reason", ProcurementLimits.CommentsMaxLength, context);
            FulfilmentValidation.NonNegative(command.ExpectedCreditAmount, "expected_credit_amount", decimals: 0, context);
        });
    }
}
