// <copyright file="PromotionRulesChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Pricing.Promotions;

/// <summary>
/// Checks the keys of the rules of a promotion that the Laravel "PromotionRequest" validates ("rules.product_id", "rules.buy_qty",
/// "rules.tiers.*", ...); every other key is kept as sent.
/// </summary>
/// <param name="products">The catalogue products.</param>
public sealed class PromotionRulesChecker(IRepository<CatalogProduct> products)
{
    /// <summary>
    /// Checks the rules and adds the failures, named "rules.&lt;key&gt;".
    /// </summary>
    /// <param name="failures">The failures.</param>
    /// <param name="rules">The rules as sent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the rules are checked.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, JsonElement rules, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckCoreAsync(failures, rules, cancellationToken);
    }

    private static bool TryNumber(JsonElement value, out decimal number)
    {
        number = 0m;
        return value.ValueKind == JsonValueKind.Number
            ? value.TryGetDecimal(out number)
            : value.ValueKind == JsonValueKind.String && decimal.TryParse(value.GetString(), NumberStyles.Number, CultureInfo.InvariantCulture, out number);
    }

    private static bool Sent(JsonElement rules, string key, out JsonElement value) =>
        rules.TryGetProperty(key, out value) && value.ValueKind != JsonValueKind.Null;

    private static void CheckNumber(ICollection<ValidationFailure> failures, string field, JsonElement value, decimal min, decimal? max, bool whole)
    {
        var label = ContractRules.Label(field);
        if (!TryNumber(value, out var number))
        {
            ContractRules.Add(failures, field, $"The {label} field must be {(whole ? "an integer" : "a number")}.");
        }
        else if (whole && number != Math.Truncate(number))
        {
            ContractRules.Add(failures, field, $"The {label} field must be an integer.");
        }
        else if (number < min)
        {
            ContractRules.Add(failures, field, $"The {label} field must be at least {min.ToString(CultureInfo.InvariantCulture)}.");
        }
        else if (max is { } high && number > high)
        {
            ContractRules.Add(failures, field, $"The {label} field must not be greater than {high.ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    private static void CheckQuantities(ICollection<ValidationFailure> failures, JsonElement rules)
    {
        decimal? buy = null;
        if (Sent(rules, "buy_qty", out var buyValue))
        {
            CheckNumber(failures, "rules.buy_qty", buyValue, 2m, max: null, whole: true);
            buy = TryNumber(buyValue, out var number) ? number : null;
        }

        if (!Sent(rules, "pay_qty", out var payValue))
        {
            return;
        }

        var known = failures.Count;
        CheckNumber(failures, "rules.pay_qty", payValue, 1m, max: null, whole: true);
        if (failures.Count == known && TryNumber(payValue, out var pay) && !(buy is { } buyQuantity && pay < buyQuantity))
        {
            ContractRules.Add(failures, "rules.pay_qty", "The rules.pay qty field must be less than rules.buy qty.");
        }
    }

    private static void CheckTiers(ICollection<ValidationFailure> failures, JsonElement rules)
    {
        if (!Sent(rules, "tiers", out var tiers))
        {
            return;
        }

        if (tiers.ValueKind != JsonValueKind.Array)
        {
            ContractRules.Add(failures, "rules.tiers", "The rules.tiers field must be an array.");
            return;
        }

        for (var index = 0; index < tiers.GetArrayLength(); index++)
        {
            var tier = tiers[index];
            var prefix = "rules.tiers." + index.ToString(CultureInfo.InvariantCulture) + ".";
            foreach (var (key, max) in new (string Key, decimal? Max)[] { ("min_amount", null), ("discount_percent", 100m) })
            {
                var field = prefix + key;
                if (tier.ValueKind == JsonValueKind.Object && Sent(tier, key, out var value))
                {
                    CheckNumber(failures, field, value, 0m, max, whole: false);
                }
                else
                {
                    ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required when rules.tiers is present.");
                }
            }
        }
    }

    private async Task CheckProductAsync(ICollection<ValidationFailure> failures, string field, JsonElement value, CancellationToken cancellationToken)
    {
        if (value.ValueKind != JsonValueKind.String || !Guid.TryParseExact(value.GetString(), "D", out var id))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid UUID.");
        }
        else if (!await products.AnyAsync(p => p.Id == id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }

    private async Task CheckProductsAsync(ICollection<ValidationFailure> failures, JsonElement rules, CancellationToken cancellationToken)
    {
        foreach (var key in new[] { "product_id", "trigger_product_id", "gift_product_id" })
        {
            if (Sent(rules, key, out var value))
            {
                await CheckProductAsync(failures, "rules." + key, value, cancellationToken).ConfigureAwait(false);
            }
        }

        if (!Sent(rules, "product_ids", out var list))
        {
            return;
        }

        if (list.ValueKind != JsonValueKind.Array)
        {
            ContractRules.Add(failures, "rules.product_ids", "The rules.product ids field must be an array.");
            return;
        }

        for (var index = 0; index < list.GetArrayLength(); index++)
        {
            await CheckProductAsync(failures, "rules.product_ids." + index.ToString(CultureInfo.InvariantCulture), list[index], cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, JsonElement rules, CancellationToken cancellationToken)
    {
        if (rules.ValueKind != JsonValueKind.Object)
        {
            return;
        }

        await CheckProductsAsync(failures, rules, cancellationToken).ConfigureAwait(false);
        if (Sent(rules, "vat_treatment", out var treatment) && !(treatment.ValueKind == JsonValueKind.String && PromotionVatTreatments.All.Contains(treatment.GetString(), StringComparer.Ordinal)))
        {
            ContractRules.Add(failures, "rules.vat_treatment", "The selected rules.vat treatment is invalid.");
        }

        CheckQuantities(failures, rules);
        if (Sent(rules, "discount_percent", out var percent))
        {
            CheckNumber(failures, "rules.discount_percent", percent, 0m, 100m, whole: false);
        }

        CheckTiers(failures, rules);
    }
}
