// <copyright file="CreatePflDependencyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Validates <see cref="CreatePflDependencyCommand"/>.</summary>
public sealed class CreatePflDependencyCommandValidator : AbstractValidator<CreatePflDependencyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreatePflDependencyCommandValidator"/> class.</summary>
    /// <param name="rules">The plan rules.</param>
    public CreatePflDependencyCommandValidator(PflScheduleRules rules)
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "predecessor_node_id", command.PredecessorNodeId, Presence.Required);
            _ = ContractRules.Filled(failures, "successor_node_id", command.SuccessorNodeId, Presence.Required);
            PflScheduleRules.CheckLink(failures, command.DependencyType, command.LagDays);
        });
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckEndsAsync(failures, command, cancellationToken));
    }
}
