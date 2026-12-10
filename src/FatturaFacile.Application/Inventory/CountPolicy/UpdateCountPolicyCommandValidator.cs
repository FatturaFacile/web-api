// <copyright file="UpdateCountPolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.CountPolicy;

/// <summary>
/// Validates <see cref="UpdateCountPolicyCommand"/> (the legacy "UpdateCountPolicyRequest"): every field is optional, but a field
/// that is sent must have a valid value (only the recount and approval thresholds may be null).
/// </summary>
public sealed class UpdateCountPolicyCommandValidator : AbstractValidator<UpdateCountPolicyCommand>
{
    private const int MaxDays = 3660;
    private const decimal MaxPercent = 100_000m;
    private static readonly string[] Classes = ["A", "B", "C"];

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateCountPolicyCommandValidator"/> class.
    /// </summary>
    public UpdateCountPolicyCommandValidator()
    {
        _ = When(c => c.AbcAShare.HasValue, () => this.Required(c => c.AbcAShare.Value, "abc_a_share"));
        this.Between(c => c.AbcAShare.Value, "abc_a_share", min: 0m, max: 100m, exclusiveMin: true, exclusiveMax: true);
        _ = When(c => c.AbcBShare.HasValue, () => this.Required(c => c.AbcBShare.Value, "abc_b_share"));
        this.Between(c => c.AbcBShare.Value, "abc_b_share", min: 0m, max: 100m, exclusiveMin: true);

        _ = When(c => c.AbcPeriodDays.HasValue, () => this.Required(c => c.AbcPeriodDays.Value, "abc_period_days"));
        this.BetweenInt(c => c.AbcPeriodDays.Value, "abc_period_days", 1, MaxDays);
        _ = When(c => c.IntervalDaysA.HasValue, () => this.Required(c => c.IntervalDaysA.Value, "interval_days_a"));
        this.BetweenInt(c => c.IntervalDaysA.Value, "interval_days_a", 1, MaxDays);
        _ = When(c => c.IntervalDaysB.HasValue, () => this.Required(c => c.IntervalDaysB.Value, "interval_days_b"));
        this.BetweenInt(c => c.IntervalDaysB.Value, "interval_days_b", 1, MaxDays);
        _ = When(c => c.IntervalDaysC.HasValue, () => this.Required(c => c.IntervalDaysC.Value, "interval_days_c"));
        this.BetweenInt(c => c.IntervalDaysC.Value, "interval_days_c", 1, MaxDays);

        _ = When(c => c.NewItemClass.HasValue, () => this.Required(c => c.NewItemClass.Value, "new_item_class"));
        this.OneOf(c => c.NewItemClass.Value, "new_item_class", Classes);
        _ = When(c => c.ApprovalMode.HasValue, () => this.Required(c => c.ApprovalMode.Value, "approval_mode"));
        this.OneOf(c => c.ApprovalMode.Value, "approval_mode", InventoryCountPolicy.ApprovalModes.ToArray());

        _ = When(c => c.BlindByDefault.HasValue, () => this.Required(c => c.BlindByDefault.Value, "blind_by_default"));
        _ = When(c => c.RevealFirstCountOnRecount.HasValue, () => this.Required(c => c.RevealFirstCountOnRecount.Value, "reveal_first_count_on_recount"));
        _ = When(c => c.AutoApproveWithinTolerance.HasValue, () => this.Required(c => c.AutoApproveWithinTolerance.Value, "auto_approve_within_tolerance"));
        _ = When(c => c.EnforceSegregationOfDuties.HasValue, () => this.Required(c => c.EnforceSegregationOfDuties.Value, "enforce_segregation_of_duties"));

        this.Between(c => c.RecountThresholdPercent.Value, "recount_threshold_percent", 0m, MaxPercent);
        this.Between(c => c.RecountThresholdValue.Value, "recount_threshold_value", 0m, max: null);
        this.Between(c => c.Level1ThresholdPercent.Value, "level1_threshold_percent", 0m, MaxPercent);
        this.Between(c => c.Level1ThresholdValue.Value, "level1_threshold_value", 0m, max: null);
        this.Between(c => c.Level2ThresholdPercent.Value, "level2_threshold_percent", 0m, MaxPercent);
        this.Between(c => c.Level2ThresholdValue.Value, "level2_threshold_value", 0m, max: null);

        _ = When(c => c.MaxRecountRounds.HasValue, () => this.Required(c => c.MaxRecountRounds.Value, "max_recount_rounds"));
        this.BetweenInt(c => c.MaxRecountRounds.Value, "max_recount_rounds", 0, 10);

        _ = When(c => c.InventoryAccountCode.HasValue, () => this.Required(c => c.InventoryAccountCode.Value, "inventory_account_code"));
        this.MaxLength(c => c.InventoryAccountCode.Value, "inventory_account_code", InventoryCountPolicy.AccountCodeMaxLength);
        _ = When(c => c.GainAccountCode.HasValue, () => this.Required(c => c.GainAccountCode.Value, "gain_account_code"));
        this.MaxLength(c => c.GainAccountCode.Value, "gain_account_code", InventoryCountPolicy.AccountCodeMaxLength);
        _ = When(c => c.LossAccountCode.HasValue, () => this.Required(c => c.LossAccountCode.Value, "loss_account_code"));
        this.MaxLength(c => c.LossAccountCode.Value, "loss_account_code", InventoryCountPolicy.AccountCodeMaxLength);
    }
}
