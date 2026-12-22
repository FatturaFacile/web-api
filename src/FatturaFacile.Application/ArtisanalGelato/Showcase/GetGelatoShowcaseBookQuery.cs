// <copyright file="GetGelatoShowcaseBookQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Showcase;

/// <summary>
/// Retrieves the latest published allergen book for a showcase location with signed public QR URLs.
/// </summary>
/// <param name="LocationKey">The showcase location key.</param>
/// <param name="Locale">Optional locale filter ("it", "de", "fr", "en").</param>
public sealed record GetGelatoShowcaseBookQuery(string LocationKey, string? Locale) : IRequest<GelatoShowcaseBookViewDto>;
