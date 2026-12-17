// <copyright file="AddWbsDependencyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Validates <see cref="AddWbsDependencyCommand"/>.</summary>
public sealed class AddWbsDependencyCommandValidator : AbstractValidator<AddWbsDependencyCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddWbsDependencyCommandValidator"/> class.</summary>
    public AddWbsDependencyCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "predecessor_node_id", command.PredecessorNodeId, Presence.Required);
            _ = ContractRules.Filled(failures, "successor_node_id", command.SuccessorNodeId, Presence.Required);
            if (command.SuccessorNodeId.Value is { } successor && successor == command.PredecessorNodeId.Value)
            {
                ContractRules.Add(failures, "successor_node_id", "The successor node id and predecessor node id must be different.");
            }

            WbsDependencyRules.Check(failures, command.DependencyType, command.LagDays);
        });
    }
}
