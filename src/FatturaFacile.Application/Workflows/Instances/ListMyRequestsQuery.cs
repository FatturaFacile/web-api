// <copyright file="ListMyRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>The approvals the caller asked for.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">An optional status.</param>
/// <param name="PerPage">The page size as sent.</param>
public sealed record ListMyRequestsQuery(GridRequest Grid, string? Status, string? PerPage) : IQuery<GridResult<WorkflowInstanceDto>>;
