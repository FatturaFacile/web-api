// <copyright file="ListCostsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>The costs of a project.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="Grid">The grid request.</param>
/// <param name="CostCategory">The category.</param>
/// <param name="TaskId">The task.</param>
/// <param name="ApprovalStatus">The approval status.</param>
public sealed record ListCostsQuery(Guid ProjectId, GridRequest Grid, string? CostCategory, Guid? TaskId, string? ApprovalStatus) : IQuery<GridResult<CostEntryDto>>;
