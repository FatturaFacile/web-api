// <copyright file="CreateGoalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Validates <see cref="CreateGoalCommand"/>.</summary>
public sealed class CreateGoalCommandValidator : AbstractValidator<CreateGoalCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateGoalCommandValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    /// <param name="references">The goal reference rules.</param>
    public CreateGoalCommandValidator(HrReferences hr, GoalReferences references)
    {
        ArgumentNullException.ThrowIfNull(hr);
        ArgumentNullException.ThrowIfNull(references);
        this.Check<CreateGoalCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "goal_cycle_id", command.GoalCycleId, Presence.Required);
            ContractRules.OneOf(failures, "level", command.Level, Presence.Required, GoalLevels.All);
            RequiredFor(failures, command, "employee_id", command.EmployeeId, GoalLevels.Employee);
            RequiredFor(failures, command, "team_id", command.TeamId, GoalLevels.Team);
            ContractRules.Text(failures, "title", command.Title, Presence.Required, 180);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 5000);
            ContractRules.Amount(failures, "weight", command.Weight, Presence.RequiredWhenSent, 0m, 1000m, minExclusive: true);
            ContractRules.OneOf(failures, "status", command.Status, Presence.RequiredWhenSent, GoalStatuses.All);
            CheckKeyResults(failures, command.KeyResults);
        });
        this.CheckLookups<CreateGoalCommand>(async (command, failures, cancellationToken) =>
        {
            await references.CycleAsync(failures, "goal_cycle_id", command.GoalCycleId, cancellationToken).ConfigureAwait(false);
            await hr.EmployeeAsync(failures, "employee_id", command.EmployeeId, cancellationToken).ConfigureAwait(false);
            await hr.TeamAsync(failures, "team_id", command.TeamId, cancellationToken).ConfigureAwait(false);
            await references.GoalAsync(failures, "parent_goal_id", command.ParentGoalId, cancellationToken).ConfigureAwait(false);
        });
    }

    private static void RequiredFor(ICollection<ValidationFailure> failures, CreateGoalCommand command, string field, Optional<Guid?> value, string level)
    {
        var filled = value.Or(fallback: null) is not null;
        if (!filled && string.Equals(command.Level.Or(fallback: null), level, StringComparison.Ordinal))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required when level is {level}.");
        }
    }

    private static void CheckKeyResults(ICollection<ValidationFailure> failures, IReadOnlyList<GoalKeyResultInput>? keyResults)
    {
        if (keyResults is null)
        {
            return;
        }

        if (keyResults.Count > GoalValidation.MaximumKeyResults)
        {
            ContractRules.Add(failures, "key_results", string.Create(CultureInfo.InvariantCulture, $"The key results field must not have more than {GoalValidation.MaximumKeyResults} items."));
        }

        for (var index = 0; index < keyResults.Count; index++)
        {
            GoalValidation.CheckKeyResult(failures, string.Create(CultureInfo.InvariantCulture, $"key_results.{index}."), keyResults[index], Presence.Required);
        }
    }
}
