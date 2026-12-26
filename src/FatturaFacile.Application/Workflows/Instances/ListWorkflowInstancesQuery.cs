// <copyright file="ListWorkflowInstancesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The instances the caller sees.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">An optional status.</param>
/// <param name="ApprovableType">An optional subject type.</param>
/// <param name="ApprovableId">An optional document.</param>
/// <param name="DefinitionId">An optional definition.</param>
public sealed record ListWorkflowInstancesQuery(GridRequest Grid, string? Status, string? ApprovableType, Guid? ApprovableId, Guid? DefinitionId)
    : IQuery<GridResult<WorkflowInstanceDto>>;
