// <copyright file="GetGelatoShowcaseBookQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Reports.Links;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Showcase;

/// <summary>
/// Handles <see cref="GetGelatoShowcaseBookQuery"/>.
/// </summary>
/// <param name="books">The showcase ingredient books repository.</param>
/// <param name="tenantProvider">The active tenant provider.</param>
/// <param name="signer">The signed URL generator.</param>
public sealed class GetGelatoShowcaseBookQueryHandler(
    IRepository<GelatoShowcaseIngredientBook> books,
    ITenantProvider tenantProvider,
    ReportLinkSigner signer)
    : IRequestHandler<GetGelatoShowcaseBookQuery, GelatoShowcaseBookViewDto>
{
    private static readonly string[] Locales = ["it", "de", "fr", "en"];

    /// <inheritdoc/>
    public Task<GelatoShowcaseBookViewDto> Handle(GetGelatoShowcaseBookQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GelatoShowcaseBookViewDto> HandleCoreAsync(GetGelatoShowcaseBookQuery request, CancellationToken cancellationToken)
    {
        var all = await books.ListAsync(b => b.LocationKey == request.LocationKey, cancellationToken).ConfigureAwait(false);
        var latest = all.OrderByDescending(b => b.Version).FirstOrDefault()
            ?? throw ArtisanalGelatoErrors.ShowcaseBookNotFound();

        var tenantId = tenantProvider.TenantId
            ?? throw new InvalidOperationException("Tenant context is required.");
        var basePath = $"/api/v1/public/gelato/{tenantId}/showcase/{request.LocationKey}/book";

        var publicUrls = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var loc in Locales)
        {
            publicUrls[loc] = signer.Sign(
                basePath,
                new Dictionary<string, string>(StringComparer.Ordinal) { ["locale"] = loc });
        }

        return GelatoShowcaseBookFormatter.Format(latest, request.Locale, publicUrls);
    }
}
