// <copyright file="AddGoalKeyResultCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Validates <see cref="AddGoalKeyResultCommand"/>.</summary>
public sealed class AddGoalKeyResultCommandValidator : AbstractValidator<AddGoalKeyResultCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddGoalKeyResultCommandValidator"/> class.</summary>
    public AddGoalKeyResultCommandValidator()
    {
        this.Check<AddGoalKeyResultCommand>((command, failures) => GoalValidation.CheckKeyResult(failures, string.Empty, command, Presence.Required));
    }
}
