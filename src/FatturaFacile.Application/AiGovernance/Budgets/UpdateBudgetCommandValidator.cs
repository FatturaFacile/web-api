// <copyright file="UpdateBudgetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// Validates <see cref="UpdateBudgetCommand"/>.
/// </summary>
public sealed class UpdateBudgetCommandValidator : BudgetFieldsValidator<UpdateBudgetCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateBudgetCommandValidator"/> class.
    /// </summary>
    public UpdateBudgetCommandValidator()
        : base(isCreate: false)
    {
    }
}
