// <copyright file="ListIntercompanyPartyLinksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="ListIntercompanyPartyLinksQuery"/>.
/// </summary>
/// <param name="scope">The group access.</param>
/// <param name="links">The party links.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListIntercompanyPartyLinksQueryHandler(
    IntercompanyGroupScope scope,
    IRepository<IntercompanyPartyLink> links,
    IntercompanyPresenter presenter)
    : IRequestHandler<ListIntercompanyPartyLinksQuery, IReadOnlyList<IntercompanyPartyLinkDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<IntercompanyPartyLinkDto>> Handle(ListIntercompanyPartyLinksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<IntercompanyPartyLinkDto>> HandleCoreAsync(ListIntercompanyPartyLinksQuery request, CancellationToken cancellationToken)
    {
        var group = await scope.GetAsync(request.GroupId, cancellationToken).ConfigureAwait(false);
        var rows = await links.ListAsync(p => p.GroupId == group.Id, cancellationToken).ConfigureAwait(false);
        return await presenter.PartyLinksAsync([.. rows.OrderBy(p => p.CreatedAt).ThenBy(p => p.Id)], cancellationToken).ConfigureAwait(false);
    }
}
