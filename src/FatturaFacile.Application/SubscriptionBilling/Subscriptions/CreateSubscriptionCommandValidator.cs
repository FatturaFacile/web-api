// <copyright file="CreateSubscriptionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Validates <see cref="CreateSubscriptionCommand"/>, worded like the Laravel "CreateSubscriptionRequest".
/// </summary>
public sealed class CreateSubscriptionCommandValidator : AbstractValidator<CreateSubscriptionCommand>
{
    private const int MaxLines = 50;

    private const decimal MaxQuantity = 1_000_000m;

    private const decimal MaxPrice = 999_999_999m;

    private const decimal MaxPercent = 100m;

    private const int MaxTrialDays = 730;

    private const int MaxTermMonths = 120;

    private const int MaxNoticeDays = 365;

    private const int MaxDayOfMonth = 31;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateSubscriptionCommandValidator"/> class.
    /// </summary>
    /// <param name="customers">The contacts.</param>
    /// <param name="plans">The plans.</param>
    /// <param name="bankAccounts">The bank accounts.</param>
    public CreateSubscriptionCommandValidator(IRepository<Contact> customers, IRepository<SubscriptionPlan> plans, IRepository<BankAccount> bankAccounts)
    {
        ArgumentNullException.ThrowIfNull(customers);
        ArgumentNullException.ThrowIfNull(plans);
        ArgumentNullException.ThrowIfNull(bankAccounts);
        this.Check(CheckFields);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.CustomerId.Value is { } customerId && !await customers.AnyAsync(c => c.Id == customerId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "customer_id", "The selected customer id is invalid.");
            }

            if (command.PlanId.Value is { } planId && !await plans.AnyAsync(p => p.Id == planId && p.IsActive, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "plan_id", "The selected plan id is invalid.");
            }

            if (command.BankAccountId.Value is { } accountId && !await bankAccounts.AnyAsync(b => b.Id == accountId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "bank_account_id", "The selected bank account id is invalid.");
            }
        });
    }

    private static void CheckFields(CreateSubscriptionCommand command, ICollection<ValidationFailure> failures)
    {
        _ = ContractRules.Filled(failures, "customer_id", command.CustomerId, Presence.Required);
        _ = ContractRules.Filled(failures, "plan_id", command.PlanId, Presence.Required);
        ContractRules.Text(failures, "name", command.Name, Presence.Optional, Subscription.NameMaxLength);
        _ = ContractRules.Filled(failures, "start_date", command.StartDate, Presence.Required);
        ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Optional, 0m, MaxQuantity, minExclusive: true);
        ClmValidation.Whole(failures, "trial_days", command.TrialDays, Presence.Optional, 0, MaxTrialDays);
        ContractRules.OneOf(failures, "billing_alignment", command.BillingAlignment, Presence.Optional, BillingAlignments.All);
        ClmValidation.Whole(failures, "contract_term_months", command.ContractTermMonths, Presence.Optional, 1, MaxTermMonths);
        ClmValidation.Whole(failures, "renewal_notice_days", command.RenewalNoticeDays, Presence.Optional, 0, MaxNoticeDays);
        ClmValidation.Whole(failures, "cancellation_notice_days", command.CancellationNoticeDays, Presence.Optional, 0, MaxNoticeDays);
        ContractRules.Amount(failures, "renewal_price_increase_percent", command.RenewalPriceIncreasePercent, Presence.Optional, 0m, MaxPercent);
        ClmValidation.Whole(failures, "billing_day_of_month", command.BillingDayOfMonth, Presence.Optional, 1, MaxDayOfMonth);
        ClmValidation.Whole(failures, "payment_terms_days", command.PaymentTermsDays, Presence.Optional, 0, MaxNoticeDays);
        ContractRules.OneOf(failures, "payment_method", command.PaymentMethod, Presence.Optional, SubscriptionPaymentMethods.All);
        ContractRules.OneOf(failures, "indexation_type", command.IndexationType, Presence.Optional, InflationIndexTypes.All);
        ContractRules.Amount(failures, "indexation_ratio_pct", command.IndexationRatioPct, Presence.Optional, 0m, MaxPercent);
        ContractRules.Amount(failures, "indexation_cap_pct", command.IndexationCapPct, Presence.Optional, 0m, MaxPercent);
        ContractRules.Period(failures, "indexation_base_month", command.IndexationBaseMonth, Presence.Optional);
        ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, Subscription.NotesMaxLength);
        CheckItems(command, failures);
    }

    private static void CheckItems(CreateSubscriptionCommand command, ICollection<ValidationFailure> failures)
    {
        var items = command.Items.Value ?? [];
        if (items.Count > MaxLines)
        {
            ContractRules.Add(failures, "items", $"The items field must not have more than {MaxLines.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        for (var index = 0; index < items.Count; index++)
        {
            var item = items[index];
            var path = $"items.{index.ToString(CultureInfo.InvariantCulture)}.";
            ContractRules.OneOf(failures, path + "item_type", item.ItemType, Presence.Optional, SubscriptionItemTypes.Lines);
            ContractRules.Text(failures, path + "description", item.Description, Presence.Required, SubscriptionItem.DescriptionMaxLength);
            ContractRules.Amount(failures, path + "quantity", item.Quantity, Presence.Optional, 0m, MaxQuantity);
            ContractRules.Amount(failures, path + "unit_price", item.UnitPrice, Presence.Optional, 0m, MaxPrice);
            ContractRules.Amount(failures, path + "discount_percentage", item.DiscountPercentage, Presence.Optional, 0m, MaxPercent);
            ContractRules.Amount(failures, path + "tax_rate", item.TaxRate, Presence.Optional, 0m, MaxPercent);
            if (item.MetricId.Value is not null)
            {
                ContractRules.Add(failures, path + "metric_id", $"The selected {ContractRules.Label(path + "metric_id")} is invalid.");
            }
        }
    }
}
