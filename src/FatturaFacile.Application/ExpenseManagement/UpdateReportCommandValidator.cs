// <copyright file="UpdateReportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="UpdateReportCommand"/>.</summary>
public sealed class UpdateReportCommandValidator : AbstractValidator<UpdateReportCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateReportCommandValidator"/> class.</summary>
    public UpdateReportCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
            ExpenseReportRules.Check(command.Title, command.EmployeeId, command.CostCenterId, command.PeriodStart, command.PeriodEnd, command.Currency, context));
    }
}
