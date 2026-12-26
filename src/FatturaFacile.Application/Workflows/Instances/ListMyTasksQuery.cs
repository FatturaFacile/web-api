// <copyright file="ListMyTasksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The open approvals of the caller.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="State">An optional state.</param>
/// <param name="DefinitionCode">An optional definition code.</param>
/// <param name="ApprovableType">An optional subject type.</param>
/// <param name="PerPage">The page size as sent.</param>
public sealed record ListMyTasksQuery(GridRequest Grid, string? State, string? DefinitionCode, string? ApprovableType, string? PerPage)
    : IQuery<WorkflowTaskPage>;
