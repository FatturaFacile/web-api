// <copyright file="UpdateWorkflowDefinitionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Definitions;

/// <summary>Validates <see cref="UpdateWorkflowDefinitionCommand"/>.</summary>
public sealed class UpdateWorkflowDefinitionCommandValidator : AbstractValidator<UpdateWorkflowDefinitionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateWorkflowDefinitionCommandValidator"/> class.</summary>
    public UpdateWorkflowDefinitionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "name", command.Name, Presence.RequiredWhenSent, 255);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 5000);
            ContractRules.Text(failures, "target_entity_type", command.TargetEntityType, Presence.RequiredWhenSent, 255);
            ContractRules.Text(failures, "configuration", command.ConfigurationJson, Presence.Optional, WorkflowJson.MaxLength);
            _ = ContractRules.Filled(failures, "is_active", command.IsActive, Presence.RequiredWhenSent);
            foreach (var field in command.ProhibitedFields)
            {
                ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is prohibited.");
            }
        });
    }
}
