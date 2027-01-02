// <copyright file="SelfBillingAgreementInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierPortals;
using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The shape of an agreement; uniqueness, overlap and ownership are checked when it is saved.</summary>
public sealed class SelfBillingAgreementInputValidator : AbstractValidator<SelfBillingAgreementInput>
{
    private static readonly string[] DocumentTypes = ["TD01", "TD20"];
    private static readonly string[] Languages = ["it", "de", "fr", "en"];

    /// <summary>Initializes a new instance of the <see cref="SelfBillingAgreementInputValidator"/> class.</summary>
    public SelfBillingAgreementInputValidator()
    {
        _ = RuleFor(i => i.SupplierId).NotNull();
        _ = RuleFor(i => i.AgreementNumber).MaximumLength(40);
        _ = RuleFor(i => i.FiscalRegime).NotEmpty().Must(v => SelfBillingVocabulary.Regimes.Contains(v, StringComparer.Ordinal)).When(i => i.FiscalRegime is not null, ApplyConditionTo.CurrentValidator);
        _ = RuleFor(i => i.DocumentType)
            .NotEmpty().WithMessage("Italian self-billing needs a document type (TD01 or TD20).")
            .Must(v => DocumentTypes.Contains(v, StringComparer.Ordinal))
            .When(i => string.Equals(i.FiscalRegime, SelfBillingVocabulary.Italy, StringComparison.Ordinal));
        _ = RuleFor(i => i.DocumentType)
            .Empty().WithMessage("The Swiss credit document has no FatturaPA document type.")
            .When(i => string.Equals(i.FiscalRegime, SelfBillingVocabulary.Switzerland, StringComparison.Ordinal));
        _ = RuleFor(i => i.SourceType).NotEmpty().Must(v => v is null || SelfBillingVocabulary.SourceTypes.Contains(v, StringComparer.Ordinal));
        _ = RuleFor(i => i.Frequency).NotEmpty().Must(v => v is null || SelfBillingVocabulary.Frequencies.Contains(v, StringComparer.Ordinal));
        _ = RuleFor(i => i.EffectiveFrom).NotNull();
        _ = RuleFor(i => i.EffectiveTo).GreaterThanOrEqualTo(i => i.EffectiveFrom).When(i => i.EffectiveTo is not null && i.EffectiveFrom is not null);
        _ = RuleFor(i => i.SeriesPrefix)
            .NotEmpty()
            .Matches("^[A-Za-z0-9]{1,8}$").WithMessage("The numbering prefix takes 1 to 8 letters or digits.");
        _ = RuleFor(i => i.SeriesStartNumber).InclusiveBetween(1, 999999);
        _ = RuleFor(i => i.SeriesPadding).InclusiveBetween(1, 6);
        _ = RuleFor(i => i.Currency).NotEmpty().Length(3);
        _ = RuleFor(i => i.DocumentLanguage).Must(v => string.IsNullOrEmpty(v) || Languages.Contains(v, StringComparer.Ordinal));
        _ = RuleFor(i => i.SupplierFiscalRegime)
            .Matches("^RF[0-9]{2}$").WithMessage("The supplier fiscal regime is a code like RF01.")
            .When(i => !string.IsNullOrEmpty(i.SupplierFiscalRegime));
        _ = RuleFor(i => i.DefaultVatRate).NotNull().WithMessage("Work statements carry no VAT rate: set the default rate of the agreement.").When(i => string.Equals(i.SourceType, SelfBillingVocabulary.Sal, StringComparison.Ordinal));
        _ = RuleFor(i => i.DefaultVatRate).InclusiveBetween(0m, 100m);
        _ = RuleFor(i => i.DefaultVatNature)
            .Must(SelfBillingFatturaPa.IsNature).WithMessage("The VAT nature is a code like N2.2.")
            .When(i => !string.IsNullOrEmpty(i.DefaultVatNature));
        _ = RuleFor(i => i.VatLegalReference).MaximumLength(200);
        _ = RuleFor(i => i.PaymentTermsDays).InclusiveBetween(0, 365);
        _ = RuleFor(i => i.PaymentTermsCode).MaximumLength(30);
        _ = RuleFor(i => i.Notes).MaximumLength(2000);
    }
}
