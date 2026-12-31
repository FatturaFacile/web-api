// <copyright file="NotifyOaiPaymentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="NotifyOaiPaymentCommand"/>.</summary>
public sealed class NotifyOaiPaymentCommandValidator : AbstractValidator<NotifyOaiPaymentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="NotifyOaiPaymentCommandValidator"/> class.</summary>
    public NotifyOaiPaymentCommandValidator()
    {
        _ = RuleFor(c => c.InvoiceId).NotEmpty().When(c => string.IsNullOrWhiteSpace(c.DocumentNumber), ApplyConditionTo.CurrentValidator)
            .MaximumLength(80).OverridePropertyName("invoice_id");
        _ = RuleFor(c => c.DocumentNumber).NotEmpty().When(c => string.IsNullOrWhiteSpace(c.InvoiceId), ApplyConditionTo.CurrentValidator)
            .MaximumLength(60).OverridePropertyName("document_number");
    }
}
