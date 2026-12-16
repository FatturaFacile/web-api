// <copyright file="SaveBudgetLineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>Validates <see cref="SaveBudgetLineCommand"/>.</summary>
public sealed class SaveBudgetLineCommandValidator : AbstractValidator<SaveBudgetLineCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveBudgetLineCommandValidator"/> class.</summary>
    public SaveBudgetLineCommandValidator()
    {
        this.Check((command, failures) => BudgetLineRules.Check(failures, command, creating: true));
    }
}
