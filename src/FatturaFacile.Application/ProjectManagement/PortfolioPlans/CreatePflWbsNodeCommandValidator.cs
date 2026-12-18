// <copyright file="CreatePflWbsNodeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Validates <see cref="CreatePflWbsNodeCommand"/>.</summary>
public sealed class CreatePflWbsNodeCommandValidator : AbstractValidator<CreatePflWbsNodeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreatePflWbsNodeCommandValidator"/> class.</summary>
    /// <param name="rules">The plan rules.</param>
    public CreatePflWbsNodeCommandValidator(PflScheduleRules rules)
    {
        this.Check((command, failures) => PflScheduleRules.CheckNode(failures, command, Presence.Required));
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckNodeReferencesAsync(
            failures, command.ProjectId, nodeId: null, command.ParentNodeId.Value, command.AssigneeId.Value, cancellationToken));
    }
}
