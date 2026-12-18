// <copyright file="TimePeriodRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>The rules of the periods that the working time reports are asked for.</summary>
public static class TimePeriodRules
{
    /// <summary>The longest period of a report, in days.</summary>
    public const int MaximumDays = 366;

    /// <summary>Checks a period that must be sent: the last day cannot precede the first, and a report covers at most a year.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="limitToYear">Whether the period is limited to a year.</param>
    public static void Check(ICollection<ValidationFailure> failures, DateOnly? from, DateOnly? to, bool limitToYear)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (from is null)
        {
            ContractRules.Add(failures, "from", "The from field is required.");
        }

        if (to is null)
        {
            ContractRules.Add(failures, "to", "The to field is required.");
        }

        if (from is not { } first || to is not { } last)
        {
            return;
        }

        if (last < first)
        {
            ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
        }
        else if (limitToYear && last.DayNumber - first.DayNumber >= MaximumDays)
        {
            ContractRules.Add(failures, "to", "The period cannot exceed one year.");
        }
    }
}
