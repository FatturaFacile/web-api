// <copyright file="DecideExpenseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Validates <see cref="DecideExpenseCommand"/>: a rejection states why.</summary>
public sealed class DecideExpenseCommandValidator : AbstractValidator<DecideExpenseCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DecideExpenseCommandValidator"/> class.</summary>
    public DecideExpenseCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (!command.Approve)
            {
                CostingRules.Reason(failures, command.Reason);
            }
        });
    }
}
