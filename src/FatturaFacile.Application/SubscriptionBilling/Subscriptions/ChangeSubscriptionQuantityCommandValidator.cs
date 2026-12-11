// <copyright file="ChangeSubscriptionQuantityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Validates <see cref="ChangeSubscriptionQuantityCommand"/>, worded like the Laravel "ChangeQuantityRequest".
/// </summary>
public sealed class ChangeSubscriptionQuantityCommandValidator : AbstractValidator<ChangeSubscriptionQuantityCommand>
{
    private const decimal MaxQuantity = 1_000_000m;

    private const int ReasonMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="ChangeSubscriptionQuantityCommandValidator"/> class.
    /// </summary>
    public ChangeSubscriptionQuantityCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Required, 0m, MaxQuantity, minExclusive: true);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, ReasonMaxLength);
        });
    }
}
