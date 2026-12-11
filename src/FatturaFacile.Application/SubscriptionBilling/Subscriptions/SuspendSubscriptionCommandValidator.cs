// <copyright file="SuspendSubscriptionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Validates <see cref="SuspendSubscriptionCommand"/>, worded like the Laravel "PauseSubscriptionRequest".
/// </summary>
public sealed class SuspendSubscriptionCommandValidator : AbstractValidator<SuspendSubscriptionCommand>
{
    private const int ReasonMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="SuspendSubscriptionCommandValidator"/> class.
    /// </summary>
    public SuspendSubscriptionCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, ReasonMaxLength));
    }
}
