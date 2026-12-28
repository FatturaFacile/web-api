// <copyright file="CreateWorkflowDefinitionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Definitions;

/// <summary>Validates <see cref="CreateWorkflowDefinitionCommand"/>.</summary>
public sealed partial class CreateWorkflowDefinitionCommandValidator : AbstractValidator<CreateWorkflowDefinitionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateWorkflowDefinitionCommandValidator"/> class.</summary>
    public CreateWorkflowDefinitionCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "code", command.Code, Presence.Required, 100);
            if (command.Code.Value is { Length: > 0 } code && !CodePattern.IsMatch(code))
            {
                ContractRules.Add(failures, "code", "The code field format is invalid.");
            }

            ContractRules.Text(failures, "name", command.Name, Presence.Required, 255);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 5000);
            ContractRules.Text(failures, "target_entity_type", command.TargetEntityType, Presence.Required, 255);
            ContractRules.Text(failures, "configuration", command.ConfigurationJson, Presence.Optional, WorkflowJson.MaxLength);
            foreach (var field in command.ProhibitedFields)
            {
                ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is prohibited.");
            }

            if (command.Nodes.Count > 100)
            {
                ContractRules.Add(failures, "nodes", "The nodes field must not have more than 100 items.");
                return;
            }

            if (command.Transitions.Count > 300)
            {
                ContractRules.Add(failures, "transitions", "The transitions field must not have more than 300 items.");
                return;
            }

            var keys = new HashSet<string>(StringComparer.Ordinal);
            for (var index = 0; index < command.Nodes.Count; index++)
            {
                var node = command.Nodes[index];
                var prefix = string.Create(CultureInfo.InvariantCulture, $"nodes.{index}.");
                WorkflowNodeRules.Check(failures, node, Presence.Required, prefix, strictKey: false);
                if (node.NodeKey.Value is { } key && !keys.Add(key))
                {
                    ContractRules.Add(failures, prefix + "node_key", "The node key field has a duplicate value.");
                }
            }

            for (var index = 0; index < command.Transitions.Count; index++)
            {
                var transition = command.Transitions[index];
                var prefix = string.Create(CultureInfo.InvariantCulture, $"transitions.{index}.");
                WorkflowTransitionRules.Check(failures, transition, Presence.Required, prefix);
                foreach (var (end, key) in new[] { ("from", transition.From), ("to", transition.To) })
                {
                    if (string.IsNullOrEmpty(key))
                    {
                        ContractRules.Add(failures, prefix + end, $"The {end} field is required.");
                    }
                    else if (!keys.Contains(key))
                    {
                        ContractRules.Add(failures, prefix + end, $"Unknown node_key [{key}].");
                    }
                }
            }
        });
    }

    [GeneratedRegex("^[A-Z][A-Z0-9_]*$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CodePattern { get; }
}
