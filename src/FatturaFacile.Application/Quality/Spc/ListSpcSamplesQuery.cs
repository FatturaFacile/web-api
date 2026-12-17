// <copyright file="ListSpcSamplesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Lists the samples of a characteristic, newest first.</summary>
/// <param name="CharacteristicId">The characteristic.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListSpcSamplesQuery(Guid CharacteristicId, GridRequest Grid) : IRequest<GridResult<SpcSampleDto>>;
