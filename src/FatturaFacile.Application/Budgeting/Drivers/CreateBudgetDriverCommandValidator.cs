// <copyright file="CreateBudgetDriverCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>Validates <see cref="CreateBudgetDriverCommand"/>.</summary>
public sealed class CreateBudgetDriverCommandValidator : AbstractValidator<CreateBudgetDriverCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateBudgetDriverCommandValidator"/> class.</summary>
    public CreateBudgetDriverCommandValidator()
    {
        this.Check((command, failures) => BudgetDriverRules.Check(failures, command, creating: true));
    }
}
