// <copyright file="GetInstrumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Shows an instrument.</summary>
/// <param name="Id">The instrument.</param>
public sealed record GetInstrumentQuery(Guid Id) : IRequest<InstrumentDto>;
