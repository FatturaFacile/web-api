// <copyright file="SaveBudgetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Validates <see cref="SaveBudgetCommand"/>.</summary>
public sealed class SaveBudgetCommandValidator : AbstractValidator<SaveBudgetCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveBudgetCommandValidator"/> class.</summary>
    public SaveBudgetCommandValidator()
    {
        this.Check((command, failures) => CostingRules.Budget(failures, command));
    }
}
