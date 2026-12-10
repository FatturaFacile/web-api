// <copyright file="CreateBudgetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// Validates <see cref="CreateBudgetCommand"/>.
/// </summary>
public sealed class CreateBudgetCommandValidator : BudgetFieldsValidator<CreateBudgetCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateBudgetCommandValidator"/> class.
    /// </summary>
    public CreateBudgetCommandValidator()
        : base(isCreate: true)
    {
    }
}
