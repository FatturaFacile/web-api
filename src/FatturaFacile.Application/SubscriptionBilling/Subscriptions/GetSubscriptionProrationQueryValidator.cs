// <copyright file="GetSubscriptionProrationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Validates <see cref="GetSubscriptionProrationQuery"/>, worded like the inline rules of the Laravel "prorationPreview".
/// </summary>
public sealed class GetSubscriptionProrationQueryValidator : AbstractValidator<GetSubscriptionProrationQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetSubscriptionProrationQueryValidator"/> class.
    /// </summary>
    /// <param name="plans">The plans.</param>
    public GetSubscriptionProrationQueryValidator(IRepository<SubscriptionPlan> plans)
    {
        ArgumentNullException.ThrowIfNull(plans);
        this.Check((query, failures) =>
        {
            if (query.Quantity is <= 0m)
            {
                ContractRules.Add(failures, "quantity", "The quantity field must be greater than 0.");
            }
        });
        this.CheckLookups(async (query, failures, cancellationToken) =>
        {
            if (query.NewPlanId is { } planId && !await plans.AnyAsync(p => p.Id == planId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "new_plan_id", "The selected new plan id is invalid.");
            }
        });
    }
}
