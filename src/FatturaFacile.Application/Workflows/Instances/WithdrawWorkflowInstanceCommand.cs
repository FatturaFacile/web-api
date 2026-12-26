// <copyright file="WithdrawWorkflowInstanceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Takes back an own request.</summary>
/// <param name="Id">The instance.</param>
public sealed record WithdrawWorkflowInstanceCommand(Guid Id) : ICommand<WorkflowInstanceActionDto>, ITransactionalRequest;
