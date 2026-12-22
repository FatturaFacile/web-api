// <copyright file="GetPublicGelatoShowcaseBookQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Showcase;

/// <summary>
/// Retrieves the latest published allergen book for a tenant's showcase via a signed public QR link.
/// </summary>
/// <param name="TenantId">The tenant identifier.</param>
/// <param name="LocationKey">The showcase location key.</param>
/// <param name="Locale">Optional locale filter ("it", "de", "fr", "en").</param>
public sealed record GetPublicGelatoShowcaseBookQuery(
    Guid TenantId,
    string LocationKey,
    string? Locale) : IRequest<GelatoShowcaseBookViewDto>;
