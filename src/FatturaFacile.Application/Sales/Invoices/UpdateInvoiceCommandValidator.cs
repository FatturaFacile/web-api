// <copyright file="UpdateInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Validates <see cref="UpdateInvoiceCommand"/> with the rules of Laravel "UpdateInvoiceRequest": every field is
/// "sometimes"; the locale cannot be null.
/// </summary>
public sealed class UpdateInvoiceCommandValidator : OptionalFieldValidator<UpdateInvoiceCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateInvoiceCommandValidator"/> class.
    /// </summary>
    public UpdateInvoiceCommandValidator()
    {
        Text(c => c.Notes, "notes", Invoice.NotesMaxLength);
        _ = RuleFor(c => c.Locale.Value)
            .NotNull()
            .WithMessage("The locale field must be a string.")
            .When(c => c.Locale.HasValue)
            .OverridePropertyName("locale");
        Choice(c => c.Locale, "locale", CreateInvoiceCommandValidator.Locales);
    }
}
