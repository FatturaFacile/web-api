// <copyright file="UpdateRatingSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FluentValidation;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The rules of the policy.</summary>
public sealed class UpdateRatingSettingsCommandValidator : AbstractValidator<UpdateRatingSettingsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateRatingSettingsCommandValidator"/> class.</summary>
    public UpdateRatingSettingsCommandValidator()
    {
        Range(c => c.Input.WeightOtif, 0, 100, "weight_otif");
        Range(c => c.Input.WeightQuality, 0, 100, "weight_quality");
        Range(c => c.Input.WeightPrice, 0, 100, "weight_price");
        Range(c => c.Input.WeightCompliance, 0, 100, "weight_compliance");
        Range(c => c.Input.TierAThreshold, 1, 100, "tier_a_threshold");
        Range(c => c.Input.TierBThreshold, 1, 100, "tier_b_threshold");
        Range(c => c.Input.TierCThreshold, 1, 100, "tier_c_threshold");
        Range(c => c.Input.OtifToleranceDays, 0, 60, "otif_tolerance_days");
        Range(c => c.Input.EvaluationMonths, 1, 60, "evaluation_months");
        _ = RuleFor(c => c.Input.MinimumScore).NotNull().InclusiveBetween(0m, 100m).OverridePropertyName("minimum_score");
        _ = RuleFor(c => c.Input.OtifTolerancePercent).NotNull().InclusiveBetween(0m, 50m).OverridePropertyName("otif_tolerance_percent");
        Mode(c => c.Input.BlockModeCreate, "block_mode_create");
        Mode(c => c.Input.BlockModeApprove, "block_mode_approve");
        Mode(c => c.Input.BlockModeIssue, "block_mode_issue");
        _ = RuleFor(c => c.Input.BlockModePayment).Must(m => m is null || SupplierMasterRules.BlockModes.Contains(m, StringComparer.Ordinal)).OverridePropertyName("block_mode_payment");
        _ = RuleFor(c => c.Input.BlockOnCertifications).NotNull().OverridePropertyName("block_on_certifications");
        _ = RuleFor(c => c.Input.BlockOnRating).NotNull().OverridePropertyName("block_on_rating");
        _ = RuleFor(c => c.Input.BlockOnStatus).NotNull().OverridePropertyName("block_on_status");
        _ = RuleFor(c => c.Input.AlertDays).NotEmpty().Must(d => d is null || (d.Count <= 10 && d.All(v => v is >= 0 and <= 365))).OverridePropertyName("alert_days");
        _ = RuleFor(c => c.Input)
            .Must(i => i.WeightOtif + i.WeightQuality + i.WeightPrice + i.WeightCompliance == 100)
            .WithMessage("supplier_master.validation.weights_sum")
            .OverridePropertyName("weight_otif");
        _ = RuleFor(c => c.Input)
            .Must(i => i.TierAThreshold > i.TierBThreshold && i.TierBThreshold > i.TierCThreshold)
            .WithMessage("supplier_master.validation.tier_order")
            .OverridePropertyName("tier_a_threshold");
    }

    private void Range(Expression<Func<UpdateRatingSettingsCommand, int?>> field, int min, int max, string name) =>
        _ = RuleFor(field).NotNull().InclusiveBetween(min, max).OverridePropertyName(name);

    private void Mode(Expression<Func<UpdateRatingSettingsCommand, string?>> field, string name) =>
        _ = RuleFor(field).NotEmpty().Must(m => SupplierMasterRules.BlockModes.Contains(m, StringComparer.Ordinal)).OverridePropertyName(name);
}
