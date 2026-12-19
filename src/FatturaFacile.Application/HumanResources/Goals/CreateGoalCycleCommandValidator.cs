// <copyright file="CreateGoalCycleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Validates <see cref="CreateGoalCycleCommand"/>.</summary>
public sealed class CreateGoalCycleCommandValidator : AbstractValidator<CreateGoalCycleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateGoalCycleCommandValidator"/> class.</summary>
    public CreateGoalCycleCommandValidator()
    {
        this.Check<CreateGoalCycleCommand>((command, failures) => GoalValidation.CheckCycle(failures, command, Presence.Required));
    }
}
