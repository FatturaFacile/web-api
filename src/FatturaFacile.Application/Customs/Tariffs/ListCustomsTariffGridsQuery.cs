// <copyright file="ListCustomsTariffGridsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Lists the tariff grids of the company by name.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListCustomsTariffGridsQuery(GridRequest Grid) : IRequest<GridResult<CustomsTariffGridDto>>;
