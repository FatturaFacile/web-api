// <copyright file="ChangePlanRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// The rules of the form of a plan change (Laravel "ChangePlanRequest"), shared by the upgrade and the downgrade.
/// </summary>
public static class ChangePlanRules
{
    private const decimal MaxQuantity = 1_000_000m;

    private const int ReasonMaxLength = 255;

    /// <summary>Adds the rules to the validator of a plan change.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="plans">The plans.</param>
    public static void AddChangePlanRules<T>(this AbstractValidator<T> validator, IRepository<SubscriptionPlan> plans)
        where T : IChangePlanRequest
    {
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(plans);
        validator.Check((command, failures) => CheckFields(command, failures));
        validator.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.NewPlanId.Value is { } planId && !await plans.AnyAsync(p => p.Id == planId && p.IsActive, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "new_plan_id", "The selected new plan id is invalid.");
            }
        });
    }

    private static void CheckFields(IChangePlanRequest command, ICollection<ValidationFailure> failures)
    {
        _ = ContractRules.Filled(failures, "new_plan_id", command.NewPlanId, Presence.Required);
        ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Optional, 0m, MaxQuantity, minExclusive: true);
        ContractRules.Text(failures, "change_reason", command.ChangeReason, Presence.Optional, ReasonMaxLength);
    }
}
