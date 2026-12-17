// <copyright file="DecideChangeOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Validates <see cref="DecideChangeOrderCommand"/>: a rejection states why.</summary>
public sealed class DecideChangeOrderCommandValidator : AbstractValidator<DecideChangeOrderCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DecideChangeOrderCommandValidator"/> class.</summary>
    public DecideChangeOrderCommandValidator()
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
