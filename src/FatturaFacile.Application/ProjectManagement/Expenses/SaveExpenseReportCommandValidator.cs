// <copyright file="SaveExpenseReportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Validates <see cref="SaveExpenseReportCommand"/>.</summary>
public sealed class SaveExpenseReportCommandValidator : AbstractValidator<SaveExpenseReportCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveExpenseReportCommandValidator"/> class.</summary>
    public SaveExpenseReportCommandValidator()
    {
        this.Check((command, failures) => ExpenseRules.Report(failures, command));
    }
}
