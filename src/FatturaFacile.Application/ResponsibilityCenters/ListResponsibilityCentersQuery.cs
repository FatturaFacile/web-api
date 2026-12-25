// <copyright file="ListResponsibilityCentersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Lists the centers by code.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Search">A part of the code or name.</param>
/// <param name="CenterType">Only this type.</param>
/// <param name="IsActive">Only active or inactive centers.</param>
/// <param name="ParentId">Only the children of this center.</param>
public sealed record ListResponsibilityCentersQuery(GridRequest Grid, string? Search, string? CenterType, bool? IsActive, Guid? ParentId)
    : IQuery<GridResult<ResponsibilityCenterDto>>;
