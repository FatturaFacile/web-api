// <copyright file="MonthFlowChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates the month of a payment flow.</summary>
public static class MonthFlowChecks
{
    /// <summary>Requires a month written as "yyyy-MM".</summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="month">The month.</param>
    public static void Check<T>(ValidationContext<T> context, string? month)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (string.IsNullOrEmpty(month))
        {
            context.AddFailure("accrual_month", "The accrual month field is required.");
        }
        else if (!DateOnly.TryParseExact(month, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            context.AddFailure("accrual_month", "The accrual month field format is invalid.");
        }
    }
}
