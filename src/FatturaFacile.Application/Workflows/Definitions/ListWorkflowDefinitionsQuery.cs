// <copyright file="ListWorkflowDefinitionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Definitions;

/// <summary>Lists the definitions of the company, by code and then newest version.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="TargetEntityType">The kind of document.</param>
/// <param name="IsActive">Only active or only inactive definitions.</param>
/// <param name="Search">Matches the code or the name.</param>
public sealed record ListWorkflowDefinitionsQuery(GridRequest Grid, string? TargetEntityType, bool? IsActive, string? Search)
    : IQuery<GridResult<WorkflowDefinitionDto>>;
