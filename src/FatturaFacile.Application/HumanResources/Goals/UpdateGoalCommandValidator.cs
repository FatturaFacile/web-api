// <copyright file="UpdateGoalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Validates <see cref="UpdateGoalCommand"/>.</summary>
public sealed class UpdateGoalCommandValidator : AbstractValidator<UpdateGoalCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateGoalCommandValidator"/> class.</summary>
    /// <param name="references">The goal reference rules.</param>
    public UpdateGoalCommandValidator(GoalReferences references)
    {
        ArgumentNullException.ThrowIfNull(references);
        this.Check<UpdateGoalCommand>((command, failures) =>
        {
            GoalValidation.CheckProhibited(failures, command.Prohibited);
            ContractRules.Text(failures, "title", command.Title, Presence.RequiredWhenSent, 180);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 5000);
            ContractRules.Amount(failures, "weight", command.Weight, Presence.RequiredWhenSent, 0m, 1000m, minExclusive: true);
            ContractRules.OneOf(failures, "status", command.Status, Presence.RequiredWhenSent, GoalStatuses.All);
        });
        this.CheckLookups<UpdateGoalCommand>((command, failures, cancellationToken) => references.GoalAsync(failures, "parent_goal_id", command.ParentGoalId, cancellationToken));
    }
}
