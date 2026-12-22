// <copyright file="GetPublicGelatoShowcaseBookQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Showcase;

/// <summary>
/// Handles <see cref="GetPublicGelatoShowcaseBookQuery"/>.
/// </summary>
/// <param name="tenants">The tenants repository.</param>
/// <param name="books">The cross-tenant showcase books reader.</param>
public sealed class GetPublicGelatoShowcaseBookQueryHandler(
    IRepository<Tenant> tenants,
    ICrossTenantReader<GelatoShowcaseIngredientBook> books)
    : IRequestHandler<GetPublicGelatoShowcaseBookQuery, GelatoShowcaseBookViewDto>
{
    /// <inheritdoc/>
    public Task<GelatoShowcaseBookViewDto> Handle(GetPublicGelatoShowcaseBookQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GelatoShowcaseBookViewDto> HandleCoreAsync(GetPublicGelatoShowcaseBookQuery request, CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(request.TenantId, cancellationToken).ConfigureAwait(false);
        if (tenant?.Status != TenantStatus.Active)
        {
            throw ArtisanalGelatoErrors.ShowcaseBookNotFound();
        }

        var all = await books.ListAsync(
            b => b.TenantId == request.TenantId && b.LocationKey == request.LocationKey,
            cancellationToken).ConfigureAwait(false);

        var latest = all.OrderByDescending(b => b.Version).FirstOrDefault()
            ?? throw ArtisanalGelatoErrors.ShowcaseBookNotFound();

        return GelatoShowcaseBookFormatter.Format(latest, request.Locale);
    }
}
