// <copyright file="DeleteWorkflowEscalationRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Escalations;

/// <summary>Deletes a rule that no node uses.</summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteWorkflowEscalationRuleCommand(Guid Id) : ICommand<bool>;
