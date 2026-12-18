// <copyright file="ReconciliationErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>The errors of the payroll reconciliation.</summary>
public static class ReconciliationErrors
{
    /// <summary>The month has blocking anomalies and no acknowledged override reason.</summary>
    /// <param name="blocking">The blocking anomalies.</param>
    /// <param name="minimumLength">The shortest accepted reason.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException Blocked(int blocking, int minimumLength) => new(
        "hr_reconciliation_blocked",
        "override_reason",
        string.Create(CultureInfo.InvariantCulture, $"The month has {blocking} blocking anomalies: acknowledge them and give a reason of at least {minimumLength} characters to lock it."),
        new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["count"] = blocking.ToString(CultureInfo.InvariantCulture),
            ["min"] = minimumLength.ToString(CultureInfo.InvariantCulture),
        });

    /// <summary>The month is not locked, so there is nothing to export.</summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException NotLocked(int year, int month) => new(
        "hr_reconciliation_not_locked",
        string.Create(CultureInfo.InvariantCulture, $"The month {month:00}/{year} is not locked."),
        new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["month"] = string.Create(CultureInfo.InvariantCulture, $"{month:00}/{year}"),
        });
}
