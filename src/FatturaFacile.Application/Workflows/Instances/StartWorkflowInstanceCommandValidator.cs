// <copyright file="StartWorkflowInstanceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Rules of a new instance.</summary>
public sealed class StartWorkflowInstanceCommandValidator : AbstractValidator<StartWorkflowInstanceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="StartWorkflowInstanceCommandValidator"/> class.</summary>
    public StartWorkflowInstanceCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "workflow_code", command.WorkflowCode, Presence.Required, 100);
            ContractRules.OneOf(failures, "approvable_type", command.ApprovableType, Presence.Required, [.. WorkflowSubjects.Modules.Keys]);
            _ = ContractRules.Filled(failures, "approvable_id", command.ApprovableId, Presence.Required);
            if (command.ContextJson.Value is { } context && (context.Length > WorkflowJson.MaxLength || context is not ['{', ..]))
            {
                ContractRules.Add(failures, "context_snapshot", "The context snapshot field must be an object of limited size.");
            }
        });
    }
}
