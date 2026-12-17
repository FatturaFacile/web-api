// <copyright file="GetSpcCharacteristicQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>Shows an SPC characteristic.</summary>
/// <param name="Id">The characteristic.</param>
public sealed record GetSpcCharacteristicQuery(Guid Id) : IRequest<SpcCharacteristicDto>;
