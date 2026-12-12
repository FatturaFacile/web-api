// <copyright file="RebatePromotionRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Rebates;
using FluentValidation.Results;

namespace FatturaFacile.Application.Rebates.Promotions;

/// <summary>
/// The field rules of the promotion form, worded like the Laravel "PromotionRequest". A creation requires the main fields, a change only
/// validates the fields it sends.
/// </summary>
public static class RebatePromotionRules
{
    /// <summary>The highest percentage discount.</summary>
    public const decimal MaxPercentage = 100m;

    private const decimal MaxDiscount = 9_999_999_999m;

    private const decimal MaxQuantity = 99_999_999m;

    /// <summary>Checks the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="creating">Whether the promotion is created (the main fields are required) or changed.</param>
    public static void Check(ICollection<ValidationFailure> failures, IRebatePromotionBody body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", body.Code, presence, RebatePromotion.CodeMaxLength);
        ContractRules.Text(failures, "name", body.Name, presence, RebatePromotion.NameMaxLength);
        ContractRules.OneOf(failures, "discount_type", body.DiscountType, presence, RebateDiscountTypes.All);
        ContractRules.Amount(failures, "discount_value", body.DiscountValue, presence, 0m, MaxDiscount, minExclusive: true);
        ContractRules.Amount(failures, "min_quantity", body.MinQuantity, Presence.Optional, 0m, MaxQuantity, minExclusive: true);
        var starts = ContractRules.Filled(failures, "starts_on", body.StartsOn, presence);
        var ends = ContractRules.Filled(failures, "ends_on", body.EndsOn, presence);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, RebatePromotion.NotesMaxLength);
        if (creating && starts && ends && body.EndsOn.Value < body.StartsOn.Value)
        {
            ContractRules.Add(failures, "ends_on", "The ends on field must be a date after or equal to starts on.");
        }

        if (string.Equals(body.DiscountType.Value, RebateDiscountTypes.Percentage, StringComparison.Ordinal) && body.DiscountValue.Value > MaxPercentage)
        {
            ContractRules.Add(failures, "discount_value", "A percentage discount cannot exceed 100.");
        }
    }
}
