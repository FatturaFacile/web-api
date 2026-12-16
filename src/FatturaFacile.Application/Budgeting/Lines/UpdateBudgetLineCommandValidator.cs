// <copyright file="UpdateBudgetLineCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>Validates <see cref="UpdateBudgetLineCommand"/>.</summary>
public sealed class UpdateBudgetLineCommandValidator : AbstractValidator<UpdateBudgetLineCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateBudgetLineCommandValidator"/> class.</summary>
    public UpdateBudgetLineCommandValidator()
    {
        this.Check((command, failures) => BudgetLineRules.Check(failures, command, creating: false));
    }
}
