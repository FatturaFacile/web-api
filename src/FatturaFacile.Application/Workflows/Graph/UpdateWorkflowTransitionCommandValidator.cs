// <copyright file="UpdateWorkflowTransitionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Graph;

/// <summary>Validates <see cref="UpdateWorkflowTransitionCommand"/>.</summary>
public sealed class UpdateWorkflowTransitionCommandValidator : AbstractValidator<UpdateWorkflowTransitionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateWorkflowTransitionCommandValidator"/> class.</summary>
    public UpdateWorkflowTransitionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "from_node_id", command.FromNodeId, Presence.RequiredWhenSent);
            _ = ContractRules.Filled(failures, "to_node_id", command.ToNodeId, Presence.RequiredWhenSent);
            WorkflowTransitionRules.Check(failures, command, Presence.RequiredWhenSent, string.Empty);
        });
    }
}
