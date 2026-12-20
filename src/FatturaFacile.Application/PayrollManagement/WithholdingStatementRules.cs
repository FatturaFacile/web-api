// <copyright file="WithholdingStatementRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Features.Payroll.Validators;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The rules of the period and the canton of a withholding tax statement.</summary>
public static class WithholdingStatementRules
{
    /// <summary>Checks the year, the period type, the period and the canton.</summary>
    /// <typeparam name="T">The type of the validated request.</typeparam>
    /// <param name="year">The year.</param>
    /// <param name="periodType">The type of the period.</param>
    /// <param name="period">The number of the period.</param>
    /// <param name="canton">The canton.</param>
    /// <param name="cantonRequired">Whether the canton must be sent.</param>
    /// <param name="context">The validation context.</param>
    public static void Check<T>(int? year, string? periodType, int? period, string? canton, bool cantonRequired, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        PayrollPeriodRules.CheckYear(year, context);
        if (string.IsNullOrEmpty(periodType))
        {
            context.AddFailure("period_type", "The period type field is required.");
        }
        else if (!PayrollWithholdingPeriodTypes.All.Contains(periodType, StringComparer.Ordinal))
        {
            context.AddFailure("period_type", "The selected period type is invalid.");
        }

        if (period is not { } number)
        {
            context.AddFailure("period", "The period field is required.");
        }
        else if (number < 1)
        {
            context.AddFailure("period", "The period field must be at least 1.");
        }
        else if (number > PayrollWithholdingPeriodTypes.Maximum(periodType))
        {
            context.AddFailure("period", string.Create(CultureInfo.InvariantCulture, $"The period cannot exceed {PayrollWithholdingPeriodTypes.Maximum(periodType)}."));
        }

        if (string.IsNullOrEmpty(canton))
        {
            if (cantonRequired)
            {
                context.AddFailure("canton", "The canton field is required.");
            }
        }
        else if (!PayrollValidation.Cantons.Contains(canton, StringComparer.Ordinal))
        {
            context.AddFailure("canton", "The selected canton is invalid.");
        }
    }
}
