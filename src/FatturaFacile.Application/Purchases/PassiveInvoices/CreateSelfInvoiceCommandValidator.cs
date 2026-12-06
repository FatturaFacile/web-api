// <copyright file="CreateSelfInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Validates <see cref="CreateSelfInvoiceCommand"/> with the rules of Laravel "StoreSelfInvoiceRequest".
/// </summary>
public sealed class CreateSelfInvoiceCommandValidator : AbstractValidator<CreateSelfInvoiceCommand>
{
    private const int DescriptionMaxLength = 1000;
    private const int NotesMaxLength = 2000;
    private const decimal MaxRate = 100m;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateSelfInvoiceCommandValidator"/> class.
    /// </summary>
    public CreateSelfInvoiceCommandValidator()
    {
        _ = RuleFor(c => c.DocumentType)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The document type field is required.")
            .Must(FiscalDocumentTypes.IsKnown)
            .WithMessage("The selected document type is invalid.")
            .OverridePropertyName("document_type");
        _ = RuleFor(c => c.Date)
            .NotNull()
            .WithMessage("The date field is required.")
            .OverridePropertyName("date");
        _ = RuleFor(c => c.TaxRate)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The tax rate field is required.")
            .GreaterThanOrEqualTo(0m)
            .WithMessage("The tax rate field must be at least 0.")
            .LessThanOrEqualTo(MaxRate)
            .WithMessage("The tax rate field must not be greater than 100.")
            .OverridePropertyName("tax_rate");
        _ = RuleFor(c => c.VatNature)
            .NotEmpty()
            .WithMessage("The vat nature field is required when tax rate is 0.")
            .When(c => c.TaxRate == 0m)
            .OverridePropertyName("vat_nature");
        _ = RuleFor(c => c.VatNature)
            .Must(VatNatures.IsIssuable)
            .WithMessage("The selected vat nature is invalid.")
            .When(c => !string.IsNullOrEmpty(c.VatNature))
            .OverridePropertyName("vat_nature");
        _ = RuleFor(c => c.Description)
            .MaximumLength(DescriptionMaxLength)
            .WithMessage("The description field must not be greater than 1000 characters.");
        _ = RuleFor(c => c.Notes)
            .MaximumLength(NotesMaxLength)
            .WithMessage("The notes field must not be greater than 2000 characters.");
    }
}
