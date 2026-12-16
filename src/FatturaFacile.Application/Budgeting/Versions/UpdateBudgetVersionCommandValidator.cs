// <copyright file="UpdateBudgetVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Validates <see cref="UpdateBudgetVersionCommand"/>.</summary>
public sealed class UpdateBudgetVersionCommandValidator : AbstractValidator<UpdateBudgetVersionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateBudgetVersionCommandValidator"/> class.</summary>
    public UpdateBudgetVersionCommandValidator()
    {
        this.Check((command, failures) => BudgetVersionRules.Check(failures, command, creating: false));
    }
}
