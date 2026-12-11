// <copyright file="UpgradeSubscriptionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Validates <see cref="UpgradeSubscriptionCommand"/>, worded like the Laravel "ChangePlanRequest".
/// </summary>
public sealed class UpgradeSubscriptionCommandValidator : AbstractValidator<UpgradeSubscriptionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpgradeSubscriptionCommandValidator"/> class.
    /// </summary>
    /// <param name="plans">The plans.</param>
    public UpgradeSubscriptionCommandValidator(IRepository<SubscriptionPlan> plans)
    {
        this.AddChangePlanRules(plans);
    }
}
