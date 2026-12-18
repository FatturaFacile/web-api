// <copyright file="ShiftPeriodRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>The rules of the period that the plan, the board and the absence plan work on: at most a year, so that one call cannot walk the calendar without end.</summary>
public static class ShiftPeriodRules
{
    /// <summary>The days a period may span after its first day.</summary>
    public const int MaximumDays = 366;

    /// <summary>Checks a period of days.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    public static void Check(ICollection<ValidationFailure> failures, DateOnly? from, DateOnly? to)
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
        else if (last.DayNumber - first.DayNumber > MaximumDays)
        {
            ContractRules.Add(failures, "to", "The to field must be a date before or equal to one year after from.");
        }
    }

    /// <summary>Checks a period of days sent as optional values.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    public static void Check(ICollection<ValidationFailure> failures, Optional<DateOnly?> from, Optional<DateOnly?> to)
    {
        ArgumentNullException.ThrowIfNull(failures);
        var firstOk = ContractRules.Filled(failures, "from", from, Presence.Required);
        var lastOk = ContractRules.Filled(failures, "to", to, Presence.Required);
        if (firstOk && lastOk)
        {
            Check(failures, from.Value, to.Value);
        }
    }
}
