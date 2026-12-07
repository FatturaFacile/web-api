// <copyright file="SaveInputTaxAdjustmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.SwissVat;
using FluentValidation;

namespace FatturaFacile.Application.SwissVat.Adjustments;

/// <summary>
/// Validates <see cref="SaveInputTaxAdjustmentCommand"/> with the rules of Laravel "StoreInputTaxAdjustmentRequest" (creation: the
/// type, effective date and description are required) and "UpdateInputTaxAdjustmentRequest" (update: a field that is sent cannot
/// be null for those three). The cost and the amount are greater than zero, the rate and the ratio are between 0 and 100 and the
/// years elapsed between 0 and 30.
/// </summary>
public sealed class SaveInputTaxAdjustmentCommandValidator : AbstractValidator<SaveInputTaxAdjustmentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveInputTaxAdjustmentCommandValidator"/> class.
    /// </summary>
    public SaveInputTaxAdjustmentCommandValidator()
    {
        _ = When(c => c.Id is null || c.AdjustmentType.HasValue, () =>
            RuleFor(c => c.AdjustmentType.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The adjustment type field is required.")
                .Must(SwissVatVocabulary.IsAdjustmentType)
                .WithMessage("The selected adjustment type is invalid.")
                .OverridePropertyName("adjustment_type"));
        _ = When(c => c.Id is null || c.EffectiveDate.HasValue, () =>
            RuleFor(c => c.EffectiveDate.Value)
                .NotNull()
                .WithMessage("The effective date field is required.")
                .OverridePropertyName("effective_date"));
        _ = When(c => c.Id is null || c.Description.HasValue, () =>
            RuleFor(c => c.Description.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The description field is required.")
                .AtMost(SwissVatInputTaxAdjustment.DescriptionMaxLength, "description")
                .OverridePropertyName("description"));
        _ = When(c => c.AssetCategory.Value is not null, () =>
            RuleFor(c => c.AssetCategory.Value)
                .Must(SwissVatVocabulary.IsAssetCategory)
                .WithMessage("The selected asset category is invalid.")
                .OverridePropertyName("asset_category"));
        _ = RuleFor(c => c.ReferenceDocument.Value).AtMost(SwissVatInputTaxAdjustment.ReferenceMaxLength, "reference document").OverridePropertyName("reference_document");
        _ = RuleFor(c => c.Notes.Value).AtMost(SwissVatInputTaxAdjustment.NotesMaxLength, "notes").OverridePropertyName("notes");
        _ = When(c => c.OriginalCostChf.Value is not null, () =>
            RuleFor(c => c.OriginalCostChf.Value)
                .GreaterThan(0m)
                .WithMessage("The original cost chf field must be greater than 0.")
                .OverridePropertyName("original_cost_chf"));
        _ = When(c => c.AdjustmentAmountChf.Value is not null, () =>
            RuleFor(c => c.AdjustmentAmountChf.Value)
                .GreaterThan(0m)
                .WithMessage("The adjustment amount chf field must be greater than 0.")
                .OverridePropertyName("adjustment_amount_chf"));
        _ = When(c => c.OriginalVatRate.Value is not null, () =>
            RuleFor(c => c.OriginalVatRate.Value)
                .Cascade(CascadeMode.Stop)
                .GreaterThanOrEqualTo(0m)
                .WithMessage("The original vat rate field must be at least 0.")
                .LessThanOrEqualTo(100m)
                .WithMessage("The original vat rate field must not be greater than 100.")
                .OverridePropertyName("original_vat_rate"));
        _ = When(c => c.PrivateOrExemptRatio.Value is not null, () =>
            RuleFor(c => c.PrivateOrExemptRatio.Value)
                .Cascade(CascadeMode.Stop)
                .GreaterThanOrEqualTo(0m)
                .WithMessage("The private or exempt ratio field must be at least 0.")
                .LessThanOrEqualTo(100m)
                .WithMessage("The private or exempt ratio field must not be greater than 100.")
                .OverridePropertyName("private_or_exempt_ratio"));
        _ = When(c => c.YearsElapsed.Value is not null, () =>
            RuleFor(c => c.YearsElapsed.Value)
                .Cascade(CascadeMode.Stop)
                .GreaterThanOrEqualTo(0)
                .WithMessage("The years elapsed field must be at least 0.")
                .LessThanOrEqualTo(SwissVatInputTaxAdjustment.MaxYearsElapsed)
                .WithMessage("The years elapsed field must not be greater than 30.")
                .OverridePropertyName("years_elapsed"));
    }
}
