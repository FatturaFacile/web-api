// <copyright file="ListPositionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Lists the positions of the tenant by code.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListPositionsQuery(GridRequest Grid) : IRequest<GridResult<PositionDto>>;
