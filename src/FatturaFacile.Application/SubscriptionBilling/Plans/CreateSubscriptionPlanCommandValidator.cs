// <copyright file="CreateSubscriptionPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.SubscriptionBilling.Plans;

/// <summary>
/// Validates <see cref="CreateSubscriptionPlanCommand"/>, worded like the Laravel "CreatePlanRequest".
/// </summary>
public sealed class CreateSubscriptionPlanCommandValidator : AbstractValidator<CreateSubscriptionPlanCommand>
{
    private const int MaxLines = 50;

    private const int MaxIntervalCount = 12;

    private const int MaxTrialDays = 730;

    private const int MaxCommitmentCycles = 120;

    private const decimal MaxAmount = 999_999_999m;

    private const decimal MaxPercent = 100m;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateSubscriptionPlanCommandValidator"/> class.
    /// </summary>
    /// <param name="plans">The plans.</param>
    /// <param name="accounts">The ledger accounts.</param>
    public CreateSubscriptionPlanCommandValidator(IRepository<SubscriptionPlan> plans, IRepository<LedgerAccount> accounts)
    {
        ArgumentNullException.ThrowIfNull(plans);
        ArgumentNullException.ThrowIfNull(accounts);
        this.Check(CheckFields);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.PlanCode.Value is { Length: > 0 and <= SubscriptionPlan.CodeMaxLength } code
                && await plans.AnyAsync(p => p.PlanCode == code, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "plan_code", "The plan code has already been taken.");
            }

            if (command.ProductId.Value is not null)
            {
                ContractRules.Add(failures, "product_id", "The selected product id is invalid.");
            }

            await CheckAccountAsync(accounts, failures, "revenue_account_id", command.RevenueAccountId, cancellationToken).ConfigureAwait(false);
            await CheckAccountAsync(accounts, failures, "deferred_revenue_account_id", command.DeferredRevenueAccountId, cancellationToken).ConfigureAwait(false);
        });
    }

    private static async Task CheckAccountAsync(IRepository<LedgerAccount> accounts, ICollection<ValidationFailure> failures, string field, Optional<Guid?> value, CancellationToken cancellationToken)
    {
        if (value.Value is { } id && !await accounts.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
        }
    }

    private static void CheckFields(CreateSubscriptionPlanCommand command, ICollection<ValidationFailure> failures)
    {
        ContractRules.Text(failures, "plan_code", command.PlanCode, Presence.Required, SubscriptionPlan.CodeMaxLength);
        ContractRules.Text(failures, "name", command.Name, Presence.Required, SubscriptionPlan.NameMaxLength);
        ContractRules.Text(failures, "description", command.Description, Presence.Optional, SubscriptionPlan.DescriptionMaxLength);
        ContractRules.OneOf(failures, "billing_interval", command.BillingInterval, Presence.Required, BillingIntervals.All);
        ClmValidation.Whole(failures, "interval_count", command.IntervalCount, Presence.Optional, 1, MaxIntervalCount);
        ContractRules.OneOf(failures, "billing_alignment", command.BillingAlignment, Presence.Optional, BillingAlignments.All);
        ContractRules.OneOf(failures, "pricing_model", command.PricingModel, Presence.Optional, PricingModels.All);
        ClmValidation.ExactLength(failures, "currency", command.Currency, Presence.Optional, SubscriptionPlan.CurrencyLength);
        ContractRules.Amount(failures, "setup_fee", command.SetupFee, Presence.Optional, 0m, MaxAmount);
        ContractRules.Amount(failures, "base_price", command.BasePrice, Presence.Required, 0m, MaxAmount);
        ContractRules.Amount(failures, "tax_rate", command.TaxRate, Presence.Optional, 0m, MaxPercent);
        ClmValidation.Whole(failures, "trial_period_days", command.TrialPeriodDays, Presence.Optional, 0, MaxTrialDays);
        ClmValidation.Whole(failures, "min_commitment_cycles", command.MinCommitmentCycles, Presence.Optional, 1, MaxCommitmentCycles);
        ContractRules.Amount(failures, "renewal_price_increase_percent", command.RenewalPriceIncreasePercent, Presence.Optional, 0m, MaxPercent);
        CheckTiers(command, failures);
        CheckFeatures(command, failures);
    }

    private static void CheckTiers(CreateSubscriptionPlanCommand command, ICollection<ValidationFailure> failures)
    {
        var tiers = command.Tiers.Value ?? [];
        if (tiers.Count > MaxLines)
        {
            ContractRules.Add(failures, "tiers", $"The tiers field must not have more than {MaxLines.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        for (var index = 0; index < tiers.Count; index++)
        {
            var tier = tiers[index];
            var path = $"tiers.{index.ToString(CultureInfo.InvariantCulture)}.";
            ContractRules.Amount(failures, path + "from_quantity", tier.FromQuantity, Presence.Required, 0m, max: null);
            ContractRules.Amount(failures, path + "to_quantity", tier.ToQuantity, Presence.Optional, 0m, max: null, minExclusive: true);
            ContractRules.Amount(failures, path + "unit_price", tier.UnitPrice, Presence.Required, 0m, max: null);
            ContractRules.Amount(failures, path + "flat_fee", tier.FlatFee, Presence.Optional, 0m, max: null);
        }

        var model = command.PricingModel.Value ?? PricingModels.FlatFee;
        if (PricingModels.NeedsTiers(model) && tiers.Count == 0)
        {
            ContractRules.Add(failures, "tiers", "A tiered or volume plan needs its pricing tiers.");
            return;
        }

        var error = PricingCalculator.TierLadderError([.. tiers.Select(t => (t.FromQuantity.Value ?? 0m, t.ToQuantity.Value))]);
        if (error is not null)
        {
            ContractRules.Add(failures, "tiers", error);
        }
    }

    private static void CheckFeatures(CreateSubscriptionPlanCommand command, ICollection<ValidationFailure> failures)
    {
        var features = command.Features.Value ?? [];
        if (features.Count > MaxLines)
        {
            ContractRules.Add(failures, "features", $"The features field must not have more than {MaxLines.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (var index = 0; index < features.Count; index++)
        {
            var feature = features[index];
            var path = $"features.{index.ToString(CultureInfo.InvariantCulture)}.";
            ContractRules.Text(failures, path + "feature_code", feature.FeatureCode, Presence.Required, PlanFeature.CodeMaxLength);
            if (feature.FeatureCode.Value is { } code && !seen.Add(code))
            {
                ContractRules.Add(failures, path + "feature_code", $"The {ContractRules.Label(path + "feature_code")} field has a duplicate value.");
            }

            ContractRules.Text(failures, path + "name", feature.Name, Presence.Required, PlanFeature.NameMaxLength);
            ContractRules.OneOf(failures, path + "metric_type", feature.MetricType, Presence.Optional, PlanFeatureMetricTypes.All);
            ContractRules.Amount(failures, path + "included_quantity", feature.IncludedQuantity, Presence.Optional, 0m, max: null);
            ContractRules.Amount(failures, path + "overage_unit_price", feature.OverageUnitPrice, Presence.Optional, 0m, max: null);
        }
    }
}
