// <copyright file="UpdatePflWbsNodeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Validates <see cref="UpdatePflWbsNodeCommand"/>.</summary>
public sealed class UpdatePflWbsNodeCommandValidator : AbstractValidator<UpdatePflWbsNodeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdatePflWbsNodeCommandValidator"/> class.</summary>
    /// <param name="rules">The plan rules.</param>
    public UpdatePflWbsNodeCommandValidator(PflScheduleRules rules)
    {
        this.Check((command, failures) => PflScheduleRules.CheckNode(failures, command, Presence.RequiredWhenSent));
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckNodeReferencesAsync(
            failures, command.ProjectId, command.NodeId, command.ParentNodeId.Value, command.AssigneeId.Value, cancellationToken));
    }
}
