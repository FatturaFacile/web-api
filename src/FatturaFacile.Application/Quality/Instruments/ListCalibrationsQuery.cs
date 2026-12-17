// <copyright file="ListCalibrationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Lists the calibrations of an instrument, newest first.</summary>
/// <param name="InstrumentId">The instrument.</param>
public sealed record ListCalibrationsQuery(Guid InstrumentId) : IRequest<IReadOnlyList<CalibrationDto>>;
