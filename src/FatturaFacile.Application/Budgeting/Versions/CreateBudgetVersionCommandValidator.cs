// <copyright file="CreateBudgetVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Validates <see cref="CreateBudgetVersionCommand"/>.</summary>
public sealed class CreateBudgetVersionCommandValidator : AbstractValidator<CreateBudgetVersionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateBudgetVersionCommandValidator"/> class.</summary>
    public CreateBudgetVersionCommandValidator()
    {
        this.Check((command, failures) => BudgetVersionRules.Check(failures, command, creating: true));
    }
}
