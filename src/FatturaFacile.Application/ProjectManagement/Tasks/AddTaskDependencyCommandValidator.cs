// <copyright file="AddTaskDependencyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.ProjectManagement;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>Validates <see cref="AddTaskDependencyCommand"/>.</summary>
public sealed class AddTaskDependencyCommandValidator : AbstractValidator<AddTaskDependencyCommand>
{
    private const int LongestLag = 365;

    /// <summary>Initializes a new instance of the <see cref="AddTaskDependencyCommandValidator"/> class.</summary>
    public AddTaskDependencyCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "predecessor_task_id", command.PredecessorTaskId, Presence.Required);
            ContractRules.OneOf(failures, "dependency_type", command.DependencyType, Presence.Optional, PrjVocabulary.TaskDependencyTypes);
            if (command.LagDays.Value is < -LongestLag or > LongestLag)
            {
                ContractRules.Add(failures, "lag_days", "The lag days field must be between -365 and 365.");
            }
        });
    }
}
