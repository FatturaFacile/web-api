// <copyright file="RecognizeRevenueCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Sales.Documents;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.Revenue;

/// <summary>
/// Validates <see cref="RecognizeRevenueCommand"/>, worded like the Laravel "RecognizeRevenueRequest".
/// </summary>
public sealed class RecognizeRevenueCommandValidator : AbstractValidator<RecognizeRevenueCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecognizeRevenueCommandValidator"/> class.
    /// </summary>
    /// <param name="calendar">The calendar of the active company.</param>
    public RecognizeRevenueCommandValidator(ITenantCalendar calendar)
    {
        ArgumentNullException.ThrowIfNull(calendar);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.PeriodDate.Value is { } date && date > await calendar.TodayAsync(cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "period_date", "The period date field must be a date before or equal to today.");
            }
        });
    }
}
