// <copyright file="ListReportsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="ListReportsQuery"/>.</summary>
public sealed class ListReportsQueryValidator : AbstractValidator<ListReportsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListReportsQueryValidator"/> class.</summary>
    public ListReportsQueryValidator()
    {
        _ = RuleFor(c => c).Custom((query, context) =>
        {
            if (!string.IsNullOrEmpty(query.Status)
                && !ExpenseReportStatuses.All.Contains(query.Status, StringComparer.Ordinal)
                && !ExpenseReconciliationStatuses.All.Contains(query.Status, StringComparer.Ordinal))
            {
                context.AddFailure("status", "The selected status is invalid.");
            }

            if (query.EmployeeId == Guid.Empty)
            {
                context.AddFailure("employee_id", "The employee id field must be a valid UUID.");
            }

            if (query.Search is { Length: > 100 })
            {
                context.AddFailure("q", "The q field must not be greater than 100 characters.");
            }
        });
    }
}
