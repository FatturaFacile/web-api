// <copyright file="CancelSubscriptionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.SubscriptionBilling;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Validates <see cref="CancelSubscriptionCommand"/>, worded like the Laravel "CancelSubscriptionRequest".
/// </summary>
public sealed class CancelSubscriptionCommandValidator : AbstractValidator<CancelSubscriptionCommand>
{
    private const int ReasonMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="CancelSubscriptionCommandValidator"/> class.
    /// </summary>
    public CancelSubscriptionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "reason", command.Reason, Presence.Required, ReasonMaxLength);
            ContractRules.OneOf(failures, "reason_code", command.ReasonCode, Presence.Optional, CancellationReasonCodes.All);
            ContractRules.OneOf(failures, "cancellation_type", command.CancellationType, Presence.Optional, CancellationTypes.All);
            if (command.CancellationDate.Value is not null && string.Equals(command.CancellationType.Value, CancellationTypes.EndOfTerm, StringComparison.Ordinal))
            {
                ContractRules.Add(failures, "cancellation_date", "The cancellation date field is prohibited when cancellation type is end_of_term.");
            }
        });
    }
}
