// <copyright file="CreateWorkflowEscalationRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Escalations;

/// <summary>Creates a rule.</summary>
/// <param name="Fields">The rule.</param>
public sealed record CreateWorkflowEscalationRuleCommand(WorkflowEscalationRuleFields Fields) : ICommand<WorkflowEscalationRuleDto>;
