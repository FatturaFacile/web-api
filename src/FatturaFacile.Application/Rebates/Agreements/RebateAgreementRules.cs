// <copyright file="RebateAgreementRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Rebates;
using FluentValidation.Results;

namespace FatturaFacile.Application.Rebates.Agreements;

/// <summary>
/// The field rules of the rebate agreement form, worded like the Laravel "AgreementRequest". A change only validates the fields it
/// sends, a creation also requires the code, the name, the direction, the contact and the period.
/// </summary>
public static class RebateAgreementRules
{
    private const decimal MaxAmount = 9_999_999_999_999m;

    private const decimal MaxPercent = 100m;

    /// <summary>Checks the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="creating">Whether the agreement is created (the required fields must be sent) or changed.</param>
    public static void Check(ICollection<ValidationFailure> failures, IRebateAgreementBody body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", body.Code, required, RebateAgreement.CodeMaxLength);
        ContractRules.Text(failures, "name", body.Name, required, RebateAgreement.NameMaxLength);
        ContractRules.OneOf(failures, "direction", body.Direction, required, RebateDirections.All);
        _ = ContractRules.Filled(failures, "contact_id", body.ContactId, required);
        ContractRules.OneOf(failures, "tier_mode", body.TierMode, Presence.RequiredWhenSent, RebateTierModes.All);
        _ = ContractRules.Filled(failures, "starts_on", body.StartsOn, required);
        _ = ContractRules.Filled(failures, "ends_on", body.EndsOn, required);
        if (creating)
        {
            ClmValidation.NotBefore(failures, "ends_on", body.EndsOn.Value, body.StartsOn.Value, "starts_on");
        }

        ClmValidation.ExactLength(failures, "currency", body.Currency, Presence.RequiredWhenSent, RebateAgreement.CurrencyLength);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, RebateAgreement.NotesMaxLength);
        ContractRules.OneOf(failures, "rebate_type", body.RebateType, Presence.RequiredWhenSent, RebateTypes.All);
        ContractRules.Amount(failures, "fixed_bonus_target", body.FixedBonusTarget, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "fixed_bonus_amount", body.FixedBonusAmount, Presence.Optional, 0m, MaxAmount);
        ContractRules.OneOf(failures, "accrual_frequency", body.AccrualFrequency, Presence.RequiredWhenSent, RebateAccrualFrequencies.All);
        if (string.Equals(body.RebateType.Value, RebateTypes.FixedBonus, StringComparison.Ordinal) && (body.FixedBonusTarget.Value is null || body.FixedBonusAmount.Value is null))
        {
            ContractRules.Add(failures, "fixed_bonus_target", "Enter the target and the amount of the fixed bonus.");
        }

        CheckTiers(failures, body, creating);
    }

    private static void CheckTiers(ICollection<ValidationFailure> failures, IRebateAgreementBody body, bool creating)
    {
        var tiered = string.Equals(body.RebateType.Or(RebateTypes.TieredVolume), RebateTypes.TieredVolume, StringComparison.Ordinal);
        var scale = body.Tiers.Value;
        if (scale is null)
        {
            if (tiered && (creating || body.Tiers.HasValue))
            {
                ContractRules.Add(failures, "tiers", "The tiers field is required.");
            }
            else if (body.Tiers.HasValue)
            {
                ContractRules.Add(failures, "tiers", "The tiers field must be an array.");
            }

            return;
        }

        if (scale.Count == 0 && tiered)
        {
            ContractRules.Add(failures, "tiers", "The tiers field is required.");
            return;
        }

        if (scale.Count > RebateAgreement.MaxTiers)
        {
            ContractRules.Add(failures, "tiers", $"The tiers field must not have more than {RebateAgreement.MaxTiers.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        for (var index = 0; index < scale.Count; index++)
        {
            var path = $"tiers.{index.ToString(CultureInfo.InvariantCulture)}.";
            ContractRules.Amount(failures, path + "threshold_amount", scale[index].ThresholdAmount, Presence.Required, 0m, MaxAmount);
            ContractRules.Amount(failures, path + "rate_percent", scale[index].RatePercent, Presence.Required, 0m, MaxPercent);
            ContractRules.Amount(failures, path + "flat_amount", scale[index].FlatAmount, Presence.Optional, 0m, MaxAmount);
        }

        var thresholds = scale.Select(t => Math.Round(t.ThresholdAmount.Value ?? 0m, 2, MidpointRounding.AwayFromZero)).ToList();
        if (thresholds.ToHashSet().Count != thresholds.Count)
        {
            ContractRules.Add(failures, "tiers", "Every tier needs a different threshold.");
        }
    }
}
