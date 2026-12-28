// <copyright file="ListCustomsPortalDossiersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs.Portal;

/// <summary>Handles <see cref="ListCustomsPortalDossiersQuery"/>.</summary>
/// <param name="access">The magic link.</param>
/// <param name="tokens">The audit of the portal.</param>
/// <param name="dossiers">The dossiers.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCustomsPortalDossiersQueryHandler(
    CustomsPortalAccess access,
    PortalTokenService tokens,
    IRepository<CustomsDossier> dossiers,
    IGridQuery gridQuery,
    IMapper mapper)
    : IRequestHandler<ListCustomsPortalDossiersQuery, GridResult<CustomsPortalDossierDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CustomsPortalDossierDto>> Handle(ListCustomsPortalDossiersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CustomsPortalDossierDto>> HandleCoreAsync(ListCustomsPortalDossiersQuery request, CancellationToken cancellationToken)
    {
        var link = await access.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        _ = await tokens.LogActivityAsync(link, "customs_dossiers_viewed", client: request.Client, cancellationToken: cancellationToken).ConfigureAwait(false);
        var contact = link.ContactId;
        var ordered = dossiers.Query().Where(d => d.CustomerContactId == contact).OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id);
        var page = await gridQuery.ExecuteAsync(ordered, CustomsListings.Dossiers, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(mapper.Map<CustomsPortalDossierDto>);
    }
}
