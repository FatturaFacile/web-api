// <copyright file="UpdateBudgetDriverCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>Validates <see cref="UpdateBudgetDriverCommand"/>.</summary>
public sealed class UpdateBudgetDriverCommandValidator : AbstractValidator<UpdateBudgetDriverCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateBudgetDriverCommandValidator"/> class.</summary>
    public UpdateBudgetDriverCommandValidator()
    {
        this.Check((command, failures) => BudgetDriverRules.Check(failures, command, creating: false));
    }
}
