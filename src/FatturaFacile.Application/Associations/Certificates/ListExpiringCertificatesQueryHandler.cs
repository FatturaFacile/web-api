// <copyright file="ListExpiringCertificatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Certificates;

/// <summary>Handles <see cref="ListExpiringCertificatesQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="listing">The certificate listing.</param>
/// <param name="settings">The settings.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class ListExpiringCertificatesQueryHandler(AssociationCapabilityGate gate, CertificateListing listing, IRepository<AssociationSetting> settings, TimeProvider timeProvider) : IRequestHandler<ListExpiringCertificatesQuery, GridResult<CertificateDto>>
{
    private const int DefaultAlertDays = 30;

    private const int MaximumDays = 3650;

    /// <inheritdoc/>
    public Task<GridResult<CertificateDto>> Handle(ListExpiringCertificatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CertificateDto>> HandleCoreAsync(ListExpiringCertificatesQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireHealthAsync(cancellationToken).ConfigureAwait(false);
        var days = request.Days ?? (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault()?.CertificateAlertDays ?? DefaultAlertDays;
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var until = today.AddDays(Math.Clamp(days, 0, MaximumDays));
        var source = listing.Current().Where(c => c.ExpiresOn >= today && c.ExpiresOn <= until);
        return await listing.PageAsync(source, request.Grid, today, cancellationToken).ConfigureAwait(false);
    }
}
