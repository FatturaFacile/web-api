// <copyright file="ClassifyPreviewQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Esterometro;
using FluentValidation;

namespace FatturaFacile.Application.Esterometro;

/// <summary>The rules of <see cref="ClassifyPreviewQuery"/> (Laravel "ClassifyPreviewRequest").</summary>
public sealed class ClassifyPreviewQueryValidator : AbstractValidator<ClassifyPreviewQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ClassifyPreviewQueryValidator"/> class.</summary>
    public ClassifyPreviewQueryValidator()
    {
        _ = RuleFor(q => q.SupplierCountryCode)
            .NotEmpty().When(q => q.PassiveInvoiceId is null)
            .WithMessage("The supplier country code field is required when passive invoice id is not present.")
            .OverridePropertyName("supplier_country_code");
        _ = RuleFor(q => q.SupplierCountryCode)
            .Length(2).When(q => q.SupplierCountryCode is not null)
            .WithMessage("The supplier country code field must be 2 characters.")
            .OverridePropertyName("supplier_country_code");
        _ = RuleFor(q => q.TransactionNature)
            .Must(n => TransactionNatures.All.Contains(n, StringComparer.Ordinal)).When(q => q.TransactionNature is not null)
            .WithMessage("The selected transaction nature is invalid.")
            .OverridePropertyName("transaction_nature");
        _ = RuleFor(q => q.SourceVatNature)
            .MaximumLength(10).WithMessage("The source vat nature field must not be greater than 10 characters.")
            .OverridePropertyName("source_vat_nature");
        _ = RuleFor(q => q.RegularizationTrigger)
            .Must(t => SelfInvoiceDeadlines.Triggers.Contains(t, StringComparer.Ordinal)).When(q => q.RegularizationTrigger is not null)
            .WithMessage("The selected regularization trigger is invalid.")
            .OverridePropertyName("regularization_trigger");
        _ = RuleFor(q => q.OverrideDocumentType)
            .Must(t => SelfInvoiceDocumentTypes.All.Contains(t, StringComparer.Ordinal)).When(q => q.OverrideDocumentType is not null)
            .WithMessage("The selected override document type is invalid.")
            .OverridePropertyName("override_document_type");
    }
}
