// <copyright file="ListExpiredCertificatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Certificates;

/// <summary>Handles <see cref="ListExpiredCertificatesQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="listing">The certificate listing.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class ListExpiredCertificatesQueryHandler(AssociationCapabilityGate gate, CertificateListing listing, TimeProvider timeProvider) : IRequestHandler<ListExpiredCertificatesQuery, GridResult<CertificateDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CertificateDto>> Handle(ListExpiredCertificatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CertificateDto>> HandleCoreAsync(ListExpiredCertificatesQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireHealthAsync(cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var source = listing.Current().Where(c => c.ExpiresOn < today);
        return await listing.PageAsync(source, request.Grid, today, cancellationToken).ConfigureAwait(false);
    }
}
