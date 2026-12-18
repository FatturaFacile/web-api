// <copyright file="MovePflWbsNodeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>Validates <see cref="MovePflWbsNodeCommand"/>.</summary>
public sealed class MovePflWbsNodeCommandValidator : AbstractValidator<MovePflWbsNodeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="MovePflWbsNodeCommandValidator"/> class.</summary>
    /// <param name="rules">The plan rules.</param>
    public MovePflWbsNodeCommandValidator(PflScheduleRules rules)
    {
        this.Check((command, failures) => PflScheduleRules.CheckPosition(failures, command.SortOrder));
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckNodeReferencesAsync(
            failures, command.ProjectId, command.NodeId, command.ParentNodeId.Value, assigneeId: null, cancellationToken));
    }
}
