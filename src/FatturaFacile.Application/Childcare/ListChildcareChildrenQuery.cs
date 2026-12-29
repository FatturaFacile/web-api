// <copyright file="ListChildcareChildrenQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Lists the children.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="GroupId">Only this group.</param>
/// <param name="Status">The status, active by default.</param>
/// <param name="Search">Text in the reference code.</param>
public sealed record ListChildcareChildrenQuery(GridRequest Grid, Guid? GroupId, string? Status, string? Search) : IRequest<GridResult<ChildcareChildDto>>;
