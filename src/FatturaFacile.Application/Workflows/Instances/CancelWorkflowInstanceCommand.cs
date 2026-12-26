// <copyright file="CancelWorkflowInstanceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Cancels a pending instance, by its initiator or by a workflow administrator with a reason.</summary>
/// <param name="Id">The instance.</param>
/// <param name="Reason">Why.</param>
public sealed record CancelWorkflowInstanceCommand(Guid Id, string? Reason) : ICommand<WorkflowInstanceActionDto>, ITransactionalRequest;
