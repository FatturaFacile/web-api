// <copyright file="CreateWorkflowTransitionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Graph;

/// <summary>Validates <see cref="CreateWorkflowTransitionCommand"/>.</summary>
public sealed class CreateWorkflowTransitionCommandValidator : AbstractValidator<CreateWorkflowTransitionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateWorkflowTransitionCommandValidator"/> class.</summary>
    public CreateWorkflowTransitionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "from_node_id", command.FromNodeId, Presence.Required);
            _ = ContractRules.Filled(failures, "to_node_id", command.ToNodeId, Presence.Required);
            WorkflowTransitionRules.Check(failures, command, Presence.Optional, string.Empty);
        });
    }
}
