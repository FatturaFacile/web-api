// <copyright file="GetGelatoShowcaseQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Showcase;

/// <summary>
/// Retrieves the active showcase wells for a location.
/// </summary>
/// <param name="LocationKey">The showcase location key.</param>
public sealed record GetGelatoShowcaseQuery(string LocationKey) : IRequest<GelatoShowcaseDto>;
