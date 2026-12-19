// <copyright file="GetExpenseBalanceQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="GetExpenseBalanceQuery"/>.</summary>
public sealed class GetExpenseBalanceQueryValidator : AbstractValidator<GetExpenseBalanceQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetExpenseBalanceQueryValidator"/> class.</summary>
    public GetExpenseBalanceQueryValidator()
    {
        _ = RuleFor(c => c).Custom((query, context) =>
        {
            if (query.EmployeeId == Guid.Empty)
            {
                context.AddFailure("employee_id", "The employee id field must be a valid UUID.");
            }
        });
    }
}
