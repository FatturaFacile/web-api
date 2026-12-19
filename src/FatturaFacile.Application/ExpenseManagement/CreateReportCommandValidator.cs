// <copyright file="CreateReportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="CreateReportCommand"/>.</summary>
public sealed class CreateReportCommandValidator : AbstractValidator<CreateReportCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateReportCommandValidator"/> class.</summary>
    public CreateReportCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.PeriodStart is null)
            {
                context.AddFailure("period_start", "The period start field is required.");
            }

            if (command.PeriodEnd is null)
            {
                context.AddFailure("period_end", "The period end field is required.");
            }

            ExpenseReportRules.Check(command.Title, command.EmployeeId, command.CostCenterId, command.PeriodStart, command.PeriodEnd, command.Currency, context);
        });
    }
}
