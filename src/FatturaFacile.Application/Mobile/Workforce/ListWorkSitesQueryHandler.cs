// <copyright file="ListWorkSitesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// Handles <see cref="ListWorkSitesQuery"/>.
/// </summary>
/// <param name="sites">The work sites.</param>
public sealed class ListWorkSitesQueryHandler(IRepository<WorkSite> sites) : IRequestHandler<ListWorkSitesQuery, IReadOnlyList<WorkSiteDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<WorkSiteDto>> Handle(ListWorkSitesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<WorkSiteDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var active = await sites.ListAsync(s => s.IsActive, cancellationToken).ConfigureAwait(false);
        return [.. active.OrderBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase).ThenBy(s => s.Id).Select(WorkSiteDto.From)];
    }
}
