// <copyright file="DeleteWorkflowTransitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Graph;

/// <summary>Removes a transition from a draft definition.</summary>
/// <param name="DefinitionId">The definition.</param>
/// <param name="TransitionId">The transition.</param>
public sealed record DeleteWorkflowTransitionCommand(Guid DefinitionId, Guid TransitionId) : ICommand<bool>, ITransactionalRequest;
