// <copyright file="DecideBudgetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Validates <see cref="DecideBudgetCommand"/>: a rejection states why.</summary>
public sealed class DecideBudgetCommandValidator : AbstractValidator<DecideBudgetCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DecideBudgetCommandValidator"/> class.</summary>
    public DecideBudgetCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (command.Decision == BudgetDecision.Reject)
            {
                CostingRules.Reason(failures, command.Reason);
            }
        });
    }
}
