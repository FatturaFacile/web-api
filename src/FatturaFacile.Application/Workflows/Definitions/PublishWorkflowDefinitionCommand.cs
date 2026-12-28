// <copyright file="PublishWorkflowDefinitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Definitions;

/// <summary>Validates the graph and makes the definition the active version of its code.</summary>
/// <param name="Id">The definition.</param>
public sealed record PublishWorkflowDefinitionCommand(Guid Id) : ICommand<WorkflowDefinitionDto>, ITransactionalRequest;
