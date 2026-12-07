// <copyright file="CreateBezugsteuerEntryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.SwissVat;
using FluentValidation;

namespace FatturaFacile.Application.SwissVat.Bezugsteuer;

/// <summary>
/// Validates <see cref="CreateBezugsteuerEntryCommand"/> with the rules of Laravel "StoreBezugsteuerRequest": the supplier name,
/// country (two letters), invoice date, description and net amount (greater than zero) are required; a supplier of Switzerland or
/// Liechtenstein is refused because the reverse charge only applies to foreign suppliers.
/// </summary>
public sealed class CreateBezugsteuerEntryCommandValidator : AbstractValidator<CreateBezugsteuerEntryCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateBezugsteuerEntryCommandValidator"/> class.
    /// </summary>
    public CreateBezugsteuerEntryCommandValidator()
    {
        _ = RuleFor(c => c.SupplierName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The supplier name field is required.")
            .AtMost(SwissVatBezugsteuerEntry.SupplierNameMaxLength, "supplier name")
            .OverridePropertyName("supplier_name");
        _ = RuleFor(c => c.SupplierCountry)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The supplier country field is required.")
            .Must(country => country!.Trim().Length == SwissVatBezugsteuerEntry.CountryLength)
            .WithMessage("The supplier country field must be 2 characters.")
            .Must(country => !SwissVatVocabulary.IsDomesticCountry(country))
            .WithMessage("The reverse charge only applies to foreign suppliers.")
            .OverridePropertyName("supplier_country");
        _ = RuleFor(c => c.SupplierVatNumber).AtMost(SwissVatBezugsteuerEntry.VatNumberMaxLength, "supplier vat number").OverridePropertyName("supplier_vat_number");
        _ = RuleFor(c => c.InvoiceNumber).AtMost(SwissVatBezugsteuerEntry.InvoiceNumberMaxLength, "invoice number").OverridePropertyName("invoice_number");
        _ = RuleFor(c => c.InvoiceDate)
            .NotNull()
            .WithMessage("The invoice date field is required.")
            .OverridePropertyName("invoice_date");
        _ = When(c => c.ServiceCategory is not null, () =>
            RuleFor(c => c.ServiceCategory)
                .Must(SwissVatVocabulary.IsServiceCategory)
                .WithMessage("The selected service category is invalid.")
                .OverridePropertyName("service_category"));
        _ = RuleFor(c => c.Description)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The description field is required.")
            .AtMost(SwissVatBezugsteuerEntry.TextMaxLength, "description")
            .OverridePropertyName("description");
        _ = When(c => c.Currency is not null, () =>
            RuleFor(c => c.Currency)
                .Must(currency => currency!.Trim().Length == SwissVatBezugsteuerEntry.CurrencyLength)
                .WithMessage("The currency field must be 3 characters.")
                .OverridePropertyName("currency"));
        _ = RuleFor(c => c.OriginalNetAmount)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The original net amount field is required.")
            .GreaterThan(0m)
            .WithMessage("The original net amount field must be greater than 0.")
            .OverridePropertyName("original_net_amount");
        _ = When(c => c.ExchangeRate is not null, () =>
            RuleFor(c => c.ExchangeRate)
                .GreaterThan(0m)
                .WithMessage("The exchange rate field must be greater than 0.")
                .OverridePropertyName("exchange_rate"));
        _ = When(c => c.VatRatePercent is not null, () =>
            RuleFor(c => c.VatRatePercent)
                .Cascade(CascadeMode.Stop)
                .GreaterThanOrEqualTo(0m)
                .WithMessage("The vat rate percent field must be at least 0.")
                .LessThanOrEqualTo(100m)
                .WithMessage("The vat rate percent field must not be greater than 100.")
                .OverridePropertyName("vat_rate_percent"));
    }
}
