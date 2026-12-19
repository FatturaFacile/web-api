// <copyright file="UpdateGoalKeyResultCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Validates <see cref="UpdateGoalKeyResultCommand"/>.</summary>
public sealed class UpdateGoalKeyResultCommandValidator : AbstractValidator<UpdateGoalKeyResultCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateGoalKeyResultCommandValidator"/> class.</summary>
    public UpdateGoalKeyResultCommandValidator()
    {
        this.Check<UpdateGoalKeyResultCommand>((command, failures) => GoalValidation.CheckKeyResult(failures, string.Empty, command, Presence.RequiredWhenSent));
    }
}
