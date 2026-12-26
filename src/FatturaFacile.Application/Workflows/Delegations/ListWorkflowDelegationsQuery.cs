// <copyright file="ListWorkflowDelegationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Delegations;

/// <summary>The delegations given or received by the caller, newest start first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListWorkflowDelegationsQuery(GridRequest Grid) : IQuery<GridResult<WorkflowDelegationDto>>;
