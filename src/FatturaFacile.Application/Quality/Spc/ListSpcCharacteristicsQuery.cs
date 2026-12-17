// <copyright file="ListSpcCharacteristicsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Lists the SPC characteristics by code.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status filter.</param>
public sealed record ListSpcCharacteristicsQuery(GridRequest Grid, string? Status) : IRequest<GridResult<SpcCharacteristicDto>>;
