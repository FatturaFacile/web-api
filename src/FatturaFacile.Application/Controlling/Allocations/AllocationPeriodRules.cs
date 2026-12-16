// <copyright file="AllocationPeriodRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>The checks of the month of a run (Laravel "AllocationPeriodRequest").</summary>
public static class AllocationPeriodRules
{
    /// <summary>Checks the year and the month.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="year">The fiscal year.</param>
    /// <param name="month">The fiscal month.</param>
    public static void Check(ICollection<ValidationFailure> failures, Optional<int?> year, Optional<int?> month)
    {
        ArgumentNullException.ThrowIfNull(failures);
        Range(failures, "fiscal_year", year.Value, 2000, 2100);
        Range(failures, "fiscal_month", month.Value, 1, 12);
    }

    private static void Range(ICollection<ValidationFailure> failures, string field, int? value, int min, int max)
    {
        if (value is null)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required.");
        }
        else if (value < min || value > max)
        {
            ContractRules.Add(failures, field, string.Create(CultureInfo.InvariantCulture, $"The {ContractRules.Label(field)} field must be between {min} and {max}."));
        }
    }
}
