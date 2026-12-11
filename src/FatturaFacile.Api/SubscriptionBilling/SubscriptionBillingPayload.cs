// <copyright file="SubscriptionBillingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.BillingRuns;
using FatturaFacile.Application.SubscriptionBilling.Dunning;
using FatturaFacile.Application.SubscriptionBilling.Indexation;
using FatturaFacile.Application.SubscriptionBilling.Plans;
using FatturaFacile.Application.SubscriptionBilling.Revenue;
using FatturaFacile.Application.SubscriptionBilling.Subscriptions;
using FatturaFacile.Application.SubscriptionBilling.Usage;
using FluentValidation;

namespace FatturaFacile.Api.SubscriptionBilling;

/// <summary>
/// Reads the JSON bodies of the subscription billing forms, reporting values of the wrong type with the validation errors.
/// </summary>
public static class SubscriptionBillingPayload
{
    /// <summary>Reads a new plan.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateSubscriptionPlanCommand> CreatePlanAsync(JsonElement body, IValidator<CreateSubscriptionPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateSubscriptionPlanCommand
        {
            PlanCode = reader.ReadString(body, "plan_code"),
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            ProductId = reader.ReadGuid(body, "product_id"),
            BillingInterval = reader.ReadString(body, "billing_interval"),
            IntervalCount = reader.ReadInt(body, "interval_count"),
            BillingAlignment = reader.ReadString(body, "billing_alignment"),
            PricingModel = reader.ReadString(body, "pricing_model"),
            Currency = reader.ReadString(body, "currency"),
            SetupFee = reader.ReadDecimal(body, "setup_fee"),
            BasePrice = reader.ReadDecimal(body, "base_price"),
            TaxRate = reader.ReadDecimal(body, "tax_rate"),
            TrialPeriodDays = reader.ReadInt(body, "trial_period_days"),
            MinCommitmentCycles = reader.ReadInt(body, "min_commitment_cycles"),
            RenewalPriceIncreasePercent = reader.ReadDecimal(body, "renewal_price_increase_percent"),
            RevenueAccountId = reader.ReadGuid(body, "revenue_account_id"),
            DeferredRevenueAccountId = reader.ReadGuid(body, "deferred_revenue_account_id"),
            Tiers = Tiers(reader, body),
            Features = Features(reader, body),
            Translations = Raw(reader, body, "translations"),
            Metadata = Raw(reader, body, "metadata"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a plan.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateSubscriptionPlanCommand> UpdatePlanAsync(Guid id, JsonElement body, IValidator<UpdateSubscriptionPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateSubscriptionPlanCommand(id)
        {
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            TaxRate = reader.ReadDecimal(body, "tax_rate"),
            TrialPeriodDays = reader.ReadInt(body, "trial_period_days"),
            RenewalPriceIncreasePercent = reader.ReadDecimal(body, "renewal_price_increase_percent"),
            RevenueAccountId = reader.ReadGuid(body, "revenue_account_id"),
            DeferredRevenueAccountId = reader.ReadGuid(body, "deferred_revenue_account_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the dunning policy.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static SaveDunningPolicyCommand SaveDunningPolicy(JsonElement body, IValidator<SaveDunningPolicyCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = new SaveDunningPolicyCommand
        {
            PolicyName = reader.ReadString(body, "policy_name"),
            SoftReminderDays = reader.ReadInt(body, "soft_reminder_days"),
            FormalNoticeDays = reader.ReadInt(body, "formal_notice_days"),
            SuspensionDays = reader.ReadInt(body, "suspension_days"),
            TerminationDays = reader.ReadInt(body, "termination_days"),
            MaxCollectionRetries = reader.ReadInt(body, "max_collection_retries"),
            RetryIntervalDays = reader.ReadInt(body, "retry_interval_days"),
        };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads an index value.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static RecordInflationIndexCommand RecordIndex(JsonElement body, IValidator<RecordInflationIndexCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = new RecordInflationIndexCommand
        {
            IndexType = reader.ReadString(body, "index_type"),
            ReferenceMonth = reader.ReadString(body, "reference_month"),
            IndexValue = reader.ReadDecimal(body, "index_value"),
            BasePeriod = reader.ReadString(body, "base_period"),
            Source = reader.ReadString(body, "source"),
        };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads a new subscription.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateSubscriptionCommand> CreateSubscriptionAsync(JsonElement body, IValidator<CreateSubscriptionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateSubscriptionCommand
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            PlanId = reader.ReadGuid(body, "plan_id"),
            Name = reader.ReadString(body, "name"),
            StartDate = reader.ReadDateOnly(body, "start_date"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            TrialDays = reader.ReadInt(body, "trial_days"),
            BillingAlignment = reader.ReadString(body, "billing_alignment"),
            ContractTermMonths = reader.ReadInt(body, "contract_term_months"),
            AutoRenew = reader.ReadBoolean(body, "auto_renew"),
            RenewalNoticeDays = reader.ReadInt(body, "renewal_notice_days"),
            CancellationNoticeDays = reader.ReadInt(body, "cancellation_notice_days"),
            RenewalPriceIncreasePercent = reader.ReadDecimal(body, "renewal_price_increase_percent"),
            BillingDayOfMonth = reader.ReadInt(body, "billing_day_of_month"),
            PaymentTermsDays = reader.ReadInt(body, "payment_terms_days"),
            PaymentMethod = reader.ReadString(body, "payment_method"),
            IndexationType = reader.ReadString(body, "indexation_type"),
            IndexationRatioPct = reader.ReadDecimal(body, "indexation_ratio_pct"),
            IndexationCapPct = reader.ReadDecimal(body, "indexation_cap_pct"),
            IndexationBaseMonth = reader.ReadString(body, "indexation_base_month"),
            BankAccountId = reader.ReadGuid(body, "bank_account_id"),
            Notes = reader.ReadString(body, "notes"),
            Items = Items(reader, body),
            Metadata = Raw(reader, body, "metadata"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the pause of a subscription.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PauseSubscriptionCommand> PauseAsync(Guid id, JsonElement body, IValidator<PauseSubscriptionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PauseSubscriptionCommand(id)
        {
            Reason = reader.ReadString(body, "reason"),
            ResumeOn = reader.ReadDateOnly(body, "resume_on"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the suspension of a subscription.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static SuspendSubscriptionCommand Suspend(Guid id, JsonElement body, IValidator<SuspendSubscriptionCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = new SuspendSubscriptionCommand(id) { Reason = reader.ReadString(body, "reason") };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads the cancellation of a subscription.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static CancelSubscriptionCommand Cancel(Guid id, JsonElement body, IValidator<CancelSubscriptionCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = new CancelSubscriptionCommand(id)
        {
            Reason = reader.ReadString(body, "reason"),
            ReasonCode = reader.ReadString(body, "reason_code"),
            CancellationType = reader.ReadString(body, "cancellation_type"),
            CancellationDate = reader.ReadDateOnly(body, "cancellation_date"),
            Refund = reader.ReadBoolean(body, "refund"),
        };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads the upgrade of a subscription.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpgradeSubscriptionCommand> UpgradeAsync(Guid id, JsonElement body, IValidator<UpgradeSubscriptionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpgradeSubscriptionCommand(id)
        {
            NewPlanId = reader.ReadGuid(body, "new_plan_id"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            EffectiveDate = reader.ReadDateOnly(body, "effective_date"),
            ChangeReason = reader.ReadString(body, "change_reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the downgrade of a subscription.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DowngradeSubscriptionCommand> DowngradeAsync(Guid id, JsonElement body, IValidator<DowngradeSubscriptionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DowngradeSubscriptionCommand(id)
        {
            NewPlanId = reader.ReadGuid(body, "new_plan_id"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            EffectiveDate = reader.ReadDateOnly(body, "effective_date"),
            ChangeReason = reader.ReadString(body, "change_reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the quantity change of a subscription.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static ChangeSubscriptionQuantityCommand ChangeQuantity(Guid id, JsonElement body, IValidator<ChangeSubscriptionQuantityCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = new ChangeSubscriptionQuantityCommand(id)
        {
            Quantity = reader.ReadDecimal(body, "quantity"),
            EffectiveDate = reader.ReadDateOnly(body, "effective_date"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads a failed collection.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordCollectionFailureCommand> CollectionFailureAsync(Guid id, JsonElement body, IValidator<RecordCollectionFailureCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordCollectionFailureCommand(id)
        {
            InvoiceId = reader.ReadGuid(body, "invoice_id"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the indexation clause of a subscription.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static ConfigureSubscriptionIndexationCommand ConfigureIndexation(Guid id, JsonElement body, IValidator<ConfigureSubscriptionIndexationCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = new ConfigureSubscriptionIndexationCommand(id)
        {
            IndexationType = reader.ReadString(body, "indexation_type"),
            IndexationRatioPct = reader.ReadDecimal(body, "indexation_ratio_pct"),
            IndexationCapPct = reader.ReadDecimal(body, "indexation_cap_pct"),
            IndexationBaseMonth = reader.ReadString(body, "indexation_base_month"),
            NextIndexationDate = reader.ReadDateOnly(body, "next_indexation_date"),
        };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads the application of an indexation.</summary>
    /// <param name="id">The subscription.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static ApplySubscriptionIndexationCommand ApplyIndexation(Guid id, JsonElement body, IValidator<ApplySubscriptionIndexationCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = new ApplySubscriptionIndexationCommand(id) { EffectiveDate = reader.ReadDateOnly(body, "effective_date") };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads a usage record.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordUsageCommand> RecordUsageAsync(JsonElement body, IValidator<RecordUsageCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordUsageCommand
        {
            SubscriptionItemId = reader.ReadGuid(body, "subscription_item_id"),
            MetricCode = reader.ReadString(body, "metric_code"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            EventTimestamp = reader.ReadDate(body, "event_timestamp"),
            IdempotencyKey = reader.ReadString(body, "idempotency_key"),
            Metadata = Raw(reader, body, "metadata"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a billing run.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ExecuteBillingRunCommand> ExecuteBillingRunAsync(JsonElement body, IValidator<ExecuteBillingRunCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ExecuteBillingRunCommand
        {
            RunDate = reader.ReadDateOnly(body, "run_date"),
            LookaheadDays = reader.ReadInt(body, "lookahead_days"),
            SubscriptionId = reader.ReadGuid(body, "subscription_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the due indexations to process.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <returns>The command.</returns>
    public static ProcessSubscriptionIndexationsCommand ProcessIndexations(JsonElement body, IValidator<ProcessSubscriptionIndexationsCommand> validator)
    {
        var reader = new JsonFieldReader();
        var command = new ProcessSubscriptionIndexationsCommand { AsOf = reader.ReadDateOnly(body, "as_of") };
        return reader.EnsureTypes(command, validator);
    }

    /// <summary>Reads a revenue recognition.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecognizeRevenueCommand> RecognizeRevenueAsync(JsonElement body, IValidator<RecognizeRevenueCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecognizeRevenueCommand { PeriodDate = reader.ReadDateOnly(body, "period_date") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static string Path(string array, int index, string field) => $"{array}.{index.ToString(System.Globalization.CultureInfo.InvariantCulture)}.{field}";

    private static Optional<string?> Raw(JsonFieldReader reader, JsonElement body, string name)
    {
        var value = reader.ReadStructure(body, name);
        return value.HasValue ? new Optional<string?>(value.Value?.GetRawText()) : default;
    }

    private static Optional<IReadOnlyList<PlanTierInput>?> Tiers(JsonFieldReader reader, JsonElement body)
    {
        var raw = reader.ReadArray(body, "tiers");
        if (!raw.HasValue)
        {
            return default;
        }

        IReadOnlyList<PlanTierInput>? tiers = raw.Value?
            .Select((item, index) => new PlanTierInput(
                reader.ReadDecimal(item, "from_quantity", Path("tiers", index, "from_quantity")),
                reader.ReadDecimal(item, "to_quantity", Path("tiers", index, "to_quantity")),
                reader.ReadDecimal(item, "unit_price", Path("tiers", index, "unit_price")),
                reader.ReadDecimal(item, "flat_fee", Path("tiers", index, "flat_fee"))))
            .ToList();
        return new Optional<IReadOnlyList<PlanTierInput>?>(tiers);
    }

    private static Optional<IReadOnlyList<PlanFeatureInput>?> Features(JsonFieldReader reader, JsonElement body)
    {
        var raw = reader.ReadArray(body, "features");
        if (!raw.HasValue)
        {
            return default;
        }

        IReadOnlyList<PlanFeatureInput>? features = raw.Value?
            .Select((item, index) => new PlanFeatureInput(
                reader.ReadString(item, "feature_code", Path("features", index, "feature_code")),
                reader.ReadString(item, "name", Path("features", index, "name")),
                reader.ReadString(item, "metric_type", Path("features", index, "metric_type")),
                reader.ReadDecimal(item, "included_quantity", Path("features", index, "included_quantity")),
                reader.ReadDecimal(item, "overage_unit_price", Path("features", index, "overage_unit_price"))))
            .ToList();
        return new Optional<IReadOnlyList<PlanFeatureInput>?>(features);
    }

    private static Optional<IReadOnlyList<SubscriptionItemInput>?> Items(JsonFieldReader reader, JsonElement body)
    {
        var raw = reader.ReadArray(body, "items");
        if (!raw.HasValue)
        {
            return default;
        }

        IReadOnlyList<SubscriptionItemInput>? items = raw.Value?
            .Select((item, index) => new SubscriptionItemInput(
                reader.ReadString(item, "item_type", Path("items", index, "item_type")),
                reader.ReadString(item, "description", Path("items", index, "description")),
                reader.ReadDecimal(item, "quantity", Path("items", index, "quantity")),
                reader.ReadDecimal(item, "unit_price", Path("items", index, "unit_price")),
                reader.ReadDecimal(item, "discount_percentage", Path("items", index, "discount_percentage")),
                reader.ReadDecimal(item, "tax_rate", Path("items", index, "tax_rate")),
                reader.ReadGuid(item, "metric_id", Path("items", index, "metric_id"))))
            .ToList();
        return new Optional<IReadOnlyList<SubscriptionItemInput>?>(items);
    }
}
