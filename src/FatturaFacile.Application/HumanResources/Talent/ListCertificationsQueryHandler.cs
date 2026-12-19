// <copyright file="ListCertificationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Handles <see cref="ListCertificationsQuery"/>.</summary>
/// <param name="certifications">The certifications.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListCertificationsQueryHandler(IRepository<Certification> certifications, IGridQuery gridQuery) : IRequestHandler<ListCertificationsQuery, GridResult<CertificationDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CertificationDto>> Handle(ListCertificationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CertificationDto>> HandleCoreAsync(ListCertificationsQuery request, CancellationToken cancellationToken)
    {
        var query = certifications.Query().OrderBy(x => x.ExpiryDate).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(query, TalentListing.Certifications, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(TalentViews.CertificationOf);
    }
}
