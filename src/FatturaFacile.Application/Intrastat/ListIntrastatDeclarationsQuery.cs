// <copyright file="ListIntrastatDeclarationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Lists the declarations, newest period first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Flow">Only the declarations of this flow, when set.</param>
/// <param name="Year">Only the declarations of this year, when set.</param>
/// <param name="Status">Only the declarations in this status, when set.</param>
public sealed record ListIntrastatDeclarationsQuery(GridRequest Grid, string? Flow, int? Year, string? Status)
    : IRequest<GridResult<IntrastatDeclarationDto>>;
