// <copyright file="ListPolicyViolationsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="ListPolicyViolationsQuery"/>.</summary>
public sealed class ListPolicyViolationsQueryValidator : AbstractValidator<ListPolicyViolationsQuery>
{
    private const int MaxPerPage = 100;

    /// <summary>Initializes a new instance of the <see cref="ListPolicyViolationsQueryValidator"/> class.</summary>
    public ListPolicyViolationsQueryValidator()
    {
        _ = RuleFor(c => c).Custom((query, context) =>
        {
            if (!string.IsNullOrEmpty(query.Severity) && !ExpenseSeverities.All.Contains(query.Severity, StringComparer.Ordinal))
            {
                context.AddFailure("severity", "The selected severity is invalid.");
            }

            if (query.ReportId == Guid.Empty)
            {
                context.AddFailure("report_id", "The report id field must be a valid UUID.");
            }

            if (query.EmployeeId == Guid.Empty)
            {
                context.AddFailure("employee_id", "The employee id field must be a valid UUID.");
            }

            if (query.Page < 1)
            {
                context.AddFailure("page", "The page field must be at least 1.");
            }

            if (query.PerPage is < 1 or > MaxPerPage)
            {
                context.AddFailure("per_page", "The per page field must be between 1 and 100.");
            }
        });
    }
}
