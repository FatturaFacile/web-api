// <copyright file="TransitionSubscriptionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales.BoundedContext;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.Subscriptions;

/// <summary>
/// Validates <see cref="TransitionSubscriptionCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class TransitionSubscriptionCommandValidator : AbstractValidator<TransitionSubscriptionCommand>
{
    private static readonly string[] BillingCycleValues = ["monthly", "quarterly", "annual"];

    private static readonly string[] IndexationTypeValues = ["ISTAT_FOI", "SWISS_LIK"];

    /// <summary>
    /// Initializes a new instance of the <see cref="TransitionSubscriptionCommandValidator"/> class.
    /// </summary>
    public TransitionSubscriptionCommandValidator()
    {
        this.OptionalText(c => c.ContractCode.Value, "contract_code", 40);
        this.OptionalText(c => c.PlanName.Value, "plan_name", 160);
        this.OptionalChoice(c => c.BillingCycle.Value, "billing_cycle", BillingCycleValues);
        this.OptionalExactText(c => c.Currency.Value, "currency", 3);
        this.OptionalNumber(c => c.BaseRecurringAmount.Value, "base_recurring_amount", min: 0m, max: null);
        this.OptionalInteger(c => c.ProRataActiveDays.Value, "pro_rata_active_days", min: 0, max: 366);
        this.OptionalInteger(c => c.ProRataPeriodDays.Value, "pro_rata_period_days", min: 1, max: 366);
        this.OptionalChoice(c => c.IndexationType.Value, "indexation_type", IndexationTypeValues);
        this.OptionalChoice(c => c.Action.Value, "action", SubscriptionLifecycleActions.Values);
        this.OptionalNumber(c => c.NewAmount.Value, "new_amount", min: 0m, max: null);
        this.OptionalNumber(c => c.IndexRatePct.Value, "index_rate_pct", min: -50m, max: 100m);
        this.OptionalText(c => c.ChurnReason.Value, "churn_reason", 160);
    }
}
