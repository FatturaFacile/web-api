// <copyright file="SaveSelfInvoiceRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Esterometro;
using FluentValidation;

namespace FatturaFacile.Application.Esterometro;

/// <summary>The rules of <see cref="SaveSelfInvoiceRuleCommand"/> (Laravel "StoreClassificationRuleRequest").</summary>
public sealed class SaveSelfInvoiceRuleCommandValidator : AbstractValidator<SaveSelfInvoiceRuleCommand>
{
    private const int MaxPriority = 9999;
    private const decimal MaxPercent = 100m;

    /// <summary>Initializes a new instance of the <see cref="SaveSelfInvoiceRuleCommandValidator"/> class.</summary>
    public SaveSelfInvoiceRuleCommandValidator()
    {
        _ = RuleFor(c => c.Code).NotEmpty().WithMessage("The code field is required.").OverridePropertyName("code");
        _ = RuleFor(c => c.Code).MaximumLength(60).WithMessage("The code field must not be greater than 60 characters.").OverridePropertyName("code");
        _ = RuleFor(c => c.Name).NotEmpty().WithMessage("The name field is required.").OverridePropertyName("name");
        _ = RuleFor(c => c.Name).MaximumLength(160).WithMessage("The name field must not be greater than 160 characters.").OverridePropertyName("name");
        _ = RuleFor(c => c.DocumentType).NotEmpty().WithMessage("The document type field is required.").OverridePropertyName("document_type");
        _ = RuleFor(c => c.DocumentType)
            .Must(t => SelfInvoiceDocumentTypes.All.Contains(t, StringComparer.Ordinal)).When(c => !string.IsNullOrEmpty(c.DocumentType))
            .WithMessage("The selected document type is invalid.")
            .OverridePropertyName("document_type");
        _ = RuleFor(c => c.SupplierRegion).NotEmpty().WithMessage("The supplier region field is required.").OverridePropertyName("supplier_region");
        _ = RuleFor(c => c.SupplierRegion)
            .Must(r => EsterometroRegions.RuleRegions.Contains(r, StringComparer.Ordinal)).When(c => !string.IsNullOrEmpty(c.SupplierRegion))
            .WithMessage("The selected supplier region is invalid.")
            .OverridePropertyName("supplier_region");
        _ = RuleFor(c => c.SupplierCountryCode.Value)
            .Length(2).When(c => c.SupplierCountryCode.Value is not null)
            .WithMessage("The supplier country code field must be 2 characters.")
            .OverridePropertyName("supplier_country_code");
        _ = RuleFor(c => c.TransactionNature).NotEmpty().WithMessage("The transaction nature field is required.").OverridePropertyName("transaction_nature");
        _ = RuleFor(c => c.TransactionNature).MaximumLength(30).WithMessage("The transaction nature field must not be greater than 30 characters.").OverridePropertyName("transaction_nature");
        _ = RuleFor(c => c.SourceVatNaturePrefix.Value)
            .MaximumLength(10).WithMessage("The source vat nature prefix field must not be greater than 10 characters.")
            .OverridePropertyName("source_vat_nature_prefix");
        Percent(c => c.DefaultVatRate, "default_vat_rate", "default vat rate");
        _ = RuleFor(c => c.DefaultVatNature.Value)
            .MaximumLength(10).WithMessage("The default vat nature field must not be greater than 10 characters.")
            .OverridePropertyName("default_vat_nature");
        Percent(c => c.DefaultDeductibilityPercent, "default_deductibility_percent", "default deductibility percent");
        _ = RuleFor(c => c.SoggettoEmittente.Value)
            .Must(s => string.Equals(s, SelfInvoiceDocumentTypes.BuyerIssuer, StringComparison.Ordinal) || string.Equals(s, "TZ", StringComparison.Ordinal)).When(c => c.SoggettoEmittente.Value is not null)
            .WithMessage("The selected soggetto emittente is invalid.")
            .OverridePropertyName("soggetto_emittente");
        _ = RuleFor(c => c.Priority.Value)
            .InclusiveBetween(1, MaxPriority).When(c => c.Priority.Value is not null)
            .WithMessage($"The priority field must be between 1 and {MaxPriority}.")
            .OverridePropertyName("priority");
        _ = RuleFor(c => c.LegalReference.Value)
            .MaximumLength(190).WithMessage("The legal reference field must not be greater than 190 characters.")
            .OverridePropertyName("legal_reference");
    }

    private void Percent(System.Linq.Expressions.Expression<Func<SaveSelfInvoiceRuleCommand, decimal?>> selector, string field, string label)
    {
        _ = RuleFor(selector).NotNull().WithMessage($"The {label} field is required.").OverridePropertyName(field);
        _ = RuleFor(selector)
            .InclusiveBetween(0m, MaxPercent).When(c => selector.Compile()(c) is not null)
            .WithMessage($"The {label} field must be between 0 and 100.")
            .OverridePropertyName(field);
    }
}
