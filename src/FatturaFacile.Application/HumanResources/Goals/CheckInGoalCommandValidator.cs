// <copyright file="CheckInGoalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Validates <see cref="CheckInGoalCommand"/>.</summary>
public sealed class CheckInGoalCommandValidator : AbstractValidator<CheckInGoalCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CheckInGoalCommandValidator"/> class.</summary>
    /// <param name="references">The goal reference rules.</param>
    public CheckInGoalCommandValidator(GoalReferences references)
    {
        ArgumentNullException.ThrowIfNull(references);
        this.Check<CheckInGoalCommand>((command, failures) =>
        {
            var onKeyResult = command.KeyResultId.Or(fallback: null) is not null;
            var value = onKeyResult ? Presence.Required : Presence.Optional;
            var progress = onKeyResult ? Presence.Optional : Presence.Required;
            ContractRules.Amount(failures, "value", command.Value, value, -GoalValidation.MaximumValue, GoalValidation.MaximumValue);
            ContractRules.Amount(failures, "progress", command.Progress, progress, 0m, GoalRules.FullProgress);
            ContractRules.Text(failures, "comment", command.Comment, Presence.Optional, 2000);
        });
        this.CheckLookups<CheckInGoalCommand>((command, failures, cancellationToken) => references.KeyResultAsync(failures, "key_result_id", command.KeyResultId, cancellationToken));
    }
}
