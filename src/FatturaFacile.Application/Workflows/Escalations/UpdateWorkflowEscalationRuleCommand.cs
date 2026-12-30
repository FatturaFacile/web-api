// <copyright file="UpdateWorkflowEscalationRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Escalations;

/// <summary>Replaces a rule.</summary>
/// <param name="Id">The rule.</param>
/// <param name="Fields">The new content.</param>
public sealed record UpdateWorkflowEscalationRuleCommand(Guid Id, WorkflowEscalationRuleFields Fields) : ICommand<WorkflowEscalationRuleDto>;
