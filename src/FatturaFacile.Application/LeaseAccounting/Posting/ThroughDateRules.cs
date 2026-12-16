// <copyright file="ThroughDateRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Sales.Documents;
using FluentValidation.Results;

namespace FatturaFacile.Application.LeaseAccounting.Posting;

/// <summary>The "through_date" of a posting: required and not after today.</summary>
public static class ThroughDateRules
{
    /// <summary>Checks the date.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="value">The date.</param>
    /// <param name="calendar">The calendar of the company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task of the check.</returns>
    public static Task CheckAsync(ICollection<ValidationFailure> failures, Optional<DateOnly?> value, ITenantCalendar calendar, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(calendar);
        return CheckCoreAsync(failures, value, calendar, cancellationToken);
    }

    private static async Task CheckCoreAsync(ICollection<ValidationFailure> failures, Optional<DateOnly?> value, ITenantCalendar calendar, CancellationToken cancellationToken)
    {
        if (!ContractRules.Filled(failures, "through_date", value, Presence.Required))
        {
            return;
        }

        if (value.Value > await calendar.TodayAsync(cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "through_date", "The through date field must be a date before or equal to today.");
        }
    }
}
