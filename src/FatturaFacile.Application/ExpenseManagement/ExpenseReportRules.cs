// <copyright file="ExpenseReportRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The rules the fields of an expense report share when it is opened and when it is edited.</summary>
public static class ExpenseReportRules
{
    /// <summary>Checks the fields that were sent.</summary>
    /// <typeparam name="T">The type of the request.</typeparam>
    /// <param name="title">The title.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="costCenterId">The cost center.</param>
    /// <param name="periodStart">The first day of the period.</param>
    /// <param name="periodEnd">The last day of the period.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="context">The validation context that receives the failures.</param>
    public static void Check<T>(string? title, Guid? employeeId, Guid? costCenterId, DateOnly? periodStart, DateOnly? periodEnd, string? currency, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (title is { Length: > 200 })
        {
            context.AddFailure("title", "The title field must not be greater than 200 characters.");
        }

        if (employeeId == Guid.Empty)
        {
            context.AddFailure("employee_id", "The employee id field must be a valid UUID.");
        }

        if (costCenterId == Guid.Empty)
        {
            context.AddFailure("cost_center_id", "The cost center id field must be a valid UUID.");
        }

        if (currency is { } code && code.Length != 3)
        {
            context.AddFailure("currency", "The currency field must be 3 characters.");
        }

        if (periodStart is { } start && periodEnd is { } end && end < start)
        {
            context.AddFailure("period_end", "The period end field must be a date after or equal to period start.");
        }
    }
}
