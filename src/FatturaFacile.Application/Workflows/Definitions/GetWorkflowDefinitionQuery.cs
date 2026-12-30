// <copyright file="GetWorkflowDefinitionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Definitions;

/// <summary>Gets a definition with its graph.</summary>
/// <param name="Id">The definition.</param>
public sealed record GetWorkflowDefinitionQuery(Guid Id) : IQuery<WorkflowDefinitionDto>;
