// <copyright file="CancelCustomsCertificateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Customs;
using MediatR;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Handles <see cref="CancelCustomsCertificateCommand"/>.</summary>
/// <param name="store">The certificates.</param>
/// <param name="tenantLock">The lock that keeps two changes apart.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="clock">The clock.</param>
public sealed class CancelCustomsCertificateCommandHandler(CustomsCertificateStore store, ISdiProgressiveSequence tenantLock, ITenantProvider tenantProvider, IDateTimeProvider clock)
    : IRequestHandler<CancelCustomsCertificateCommand, CustomsCertificateDto>
{
    /// <inheritdoc/>
    public Task<CustomsCertificateDto> Handle(CancelCustomsCertificateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsCertificateDto> HandleCoreAsync(CancelCustomsCertificateCommand request, CancellationToken cancellationToken)
    {
        await tenantLock.LockAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        var certificate = await store.RequireIssuedAsync(request.Id, cancellationToken).ConfigureAwait(false);
        certificate.Status = CustomsOriginCertificateStatuses.Cancelled;
        certificate.CancelledAt = clock.UtcNow;
        certificate.CancellationReason = request.Reason.Value;
        var lines = await store.LinesAsync(certificate.Id, cancellationToken).ConfigureAwait(false);
        return store.Present(certificate, lines);
    }
}
