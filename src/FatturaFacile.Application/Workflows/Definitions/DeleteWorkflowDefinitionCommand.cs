// <copyright file="DeleteWorkflowDefinitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Definitions;

/// <summary>Archives a definition.</summary>
/// <param name="Id">The definition.</param>
public sealed record DeleteWorkflowDefinitionCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
