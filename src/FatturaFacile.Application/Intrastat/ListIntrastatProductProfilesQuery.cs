// <copyright file="ListIntrastatProductProfilesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Lists the INTRASTAT profiles of the products, with the name of the product.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListIntrastatProductProfilesQuery(GridRequest Grid) : IRequest<GridResult<IntrastatProductProfileDto>>;
