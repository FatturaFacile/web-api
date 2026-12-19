// <copyright file="UpdateGoalCycleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Validates <see cref="UpdateGoalCycleCommand"/>.</summary>
public sealed class UpdateGoalCycleCommandValidator : AbstractValidator<UpdateGoalCycleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateGoalCycleCommandValidator"/> class.</summary>
    public UpdateGoalCycleCommandValidator()
    {
        this.Check<UpdateGoalCycleCommand>((command, failures) => GoalValidation.CheckCycle(failures, command, Presence.RequiredWhenSent));
    }
}
