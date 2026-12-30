// <copyright file="GovObligationRecurrences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>How often an obligation recurs.</summary>
public static class GovObligationRecurrences
{
    /// <summary>One-off.</summary>
    public const string Once = "once";

    /// <summary>Every month.</summary>
    public const string Monthly = "monthly";

    /// <summary>Every quarter.</summary>
    public const string Quarterly = "quarterly";

    /// <summary>Twice a year.</summary>
    public const string Semiannual = "semiannual";

    /// <summary>Every year.</summary>
    public const string Annual = "annual";

    /// <summary>Gets the recurrences.</summary>
    public static IReadOnlyList<string> All { get; } = [Once, Monthly, Quarterly, Semiannual, Annual];

    /// <summary>
    /// Gets the first due date after a completion: the current one plus whole periods, so an obligation fulfilled very
    /// late skips the periods already gone.
    /// </summary>
    /// <param name="dueDate">The current due date.</param>
    /// <param name="recurrence">A recurring value.</param>
    /// <param name="completedOn">The day of the completion.</param>
    /// <returns>The next due date.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The obligation does not recur.</exception>
    public static DateOnly NextDueDate(DateOnly dueDate, string recurrence, DateOnly completedOn)
    {
        var months = recurrence switch
        {
            Monthly => 1,
            Quarterly => 3,
            Semiannual => 6,
            Annual => 12,
            _ => throw new ArgumentOutOfRangeException(nameof(recurrence), recurrence, "The obligation does not recur."),
        };
        var next = dueDate.AddMonths(months);
        while (next <= completedOn)
        {
            next = next.AddMonths(months);
        }

        return next;
    }
}
