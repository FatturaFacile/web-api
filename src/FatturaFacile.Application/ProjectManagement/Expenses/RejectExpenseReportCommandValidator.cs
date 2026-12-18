// <copyright file="RejectExpenseReportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Validates <see cref="RejectExpenseReportCommand"/>.</summary>
public sealed class RejectExpenseReportCommandValidator : AbstractValidator<RejectExpenseReportCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RejectExpenseReportCommandValidator"/> class.</summary>
    public RejectExpenseReportCommandValidator()
    {
        this.Check((command, failures) => ExpenseRules.Rejection(failures, command));
    }
}
