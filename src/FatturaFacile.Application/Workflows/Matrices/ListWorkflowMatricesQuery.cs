// <copyright file="ListWorkflowMatricesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>The matrices by priority and code.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="SubjectType">An optional subject type.</param>
public sealed record ListWorkflowMatricesQuery(GridRequest Grid, string? SubjectType) : IQuery<GridResult<WorkflowMatrixDto>>;
