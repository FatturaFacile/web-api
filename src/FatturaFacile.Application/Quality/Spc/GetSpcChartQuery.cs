// <copyright file="GetSpcChartQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Gets the control chart of a characteristic.</summary>
/// <param name="CharacteristicId">The characteristic.</param>
/// <param name="Limit">The number of latest subgroups; 100 when not sent.</param>
public sealed record GetSpcChartQuery(Guid CharacteristicId, int? Limit) : IRequest<SpcChartDto>;
