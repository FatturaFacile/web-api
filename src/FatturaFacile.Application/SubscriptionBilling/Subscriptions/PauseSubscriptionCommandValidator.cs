// <copyright file="PauseSubscriptionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Sales.Documents;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Validates <see cref="PauseSubscriptionCommand"/>, worded like the Laravel "PauseSubscriptionRequest".
/// </summary>
public sealed class PauseSubscriptionCommandValidator : AbstractValidator<PauseSubscriptionCommand>
{
    private const int ReasonMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="PauseSubscriptionCommandValidator"/> class.
    /// </summary>
    /// <param name="calendar">The calendar of the active company.</param>
    public PauseSubscriptionCommandValidator(ITenantCalendar calendar)
    {
        ArgumentNullException.ThrowIfNull(calendar);
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, ReasonMaxLength));
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.ResumeOn.Value is { } resumeOn && resumeOn <= await calendar.TodayAsync(cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "resume_on", "The resume on field must be a date after today.");
            }
        });
    }
}
