// <copyright file="RosterWindow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The date window of the shift lists: it starts today and lasts 30 days unless the caller says otherwise.</summary>
public static class RosterWindow
{
    private const int DefaultDays = 30;

    /// <summary>Resolves the window of a list.</summary>
    /// <param name="from">The first day, or null for today.</param>
    /// <param name="to">The last day, or null for 30 days after the first.</param>
    /// <param name="today">Today.</param>
    /// <returns>The first and the last day.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The window ends before it starts.</exception>
    public static (DateOnly From, DateOnly To) Resolve(DateOnly? from, DateOnly? to, DateOnly today)
    {
        var first = from ?? today;
        var last = to ?? first.AddDays(DefaultDays);
        return last < first ? throw RosterErrors.WindowReversed() : (first, last);
    }
}
