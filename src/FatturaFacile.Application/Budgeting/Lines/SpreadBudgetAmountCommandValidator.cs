// <copyright file="SpreadBudgetAmountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>Validates <see cref="SpreadBudgetAmountCommand"/>.</summary>
public sealed class SpreadBudgetAmountCommandValidator : AbstractValidator<SpreadBudgetAmountCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SpreadBudgetAmountCommandValidator"/> class.</summary>
    public SpreadBudgetAmountCommandValidator()
    {
        this.Check((command, failures) => BudgetLineRules.Check(failures, command));
    }
}
