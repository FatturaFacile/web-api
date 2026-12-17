// <copyright file="ListChangeOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>The change orders of a project.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status.</param>
public sealed record ListChangeOrdersQuery(Guid ProjectId, GridRequest Grid, string? Status) : IQuery<GridResult<ChangeOrderDto>>;
