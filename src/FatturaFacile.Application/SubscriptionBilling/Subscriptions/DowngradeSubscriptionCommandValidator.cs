// <copyright file="DowngradeSubscriptionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Validates <see cref="DowngradeSubscriptionCommand"/>, worded like the Laravel "ChangePlanRequest".
/// </summary>
public sealed class DowngradeSubscriptionCommandValidator : AbstractValidator<DowngradeSubscriptionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DowngradeSubscriptionCommandValidator"/> class.
    /// </summary>
    /// <param name="plans">The plans.</param>
    public DowngradeSubscriptionCommandValidator(IRepository<SubscriptionPlan> plans)
    {
        this.AddChangePlanRules(plans);
    }
}
