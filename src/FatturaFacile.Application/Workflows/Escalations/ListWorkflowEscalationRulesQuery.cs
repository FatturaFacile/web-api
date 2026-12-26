// <copyright file="ListWorkflowEscalationRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Escalations;

/// <summary>The rules by name.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListWorkflowEscalationRulesQuery(GridRequest Grid) : IQuery<GridResult<WorkflowEscalationRuleDto>>;
