// <copyright file="GetSignatureDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="GetSignatureDashboardQuery"/>.</summary>
/// <param name="envelopes">The envelopes.</param>
/// <param name="clock">The clock.</param>
public sealed class GetSignatureDashboardQueryHandler(IRepository<SignatureEnvelope> envelopes, TimeProvider clock)
    : IRequestHandler<GetSignatureDashboardQuery, SignatureDashboardDto>
{
    private const int SoonDays = 3;
    private const int RecentDays = 30;

    /// <inheritdoc/>
    public Task<SignatureDashboardDto> Handle(GetSignatureDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<SignatureDashboardDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var soon = now.AddDays(SoonDays);
        var recent = now.AddDays(-RecentDays);
        var pending = await envelopes.CountAsync(e => e.Status == SignatureEnvelopeStatuses.Pending || e.Status == SignatureEnvelopeStatuses.PartiallySigned, cancellationToken).ConfigureAwait(false);
        var completed = await envelopes.CountAsync(e => e.Status == SignatureEnvelopeStatuses.Completed && e.CompletedAt >= monthStart, cancellationToken).ConfigureAwait(false);
        var expiring = await envelopes.CountAsync(
            e => (e.Status == SignatureEnvelopeStatuses.Pending || e.Status == SignatureEnvelopeStatuses.PartiallySigned) && e.ExpiresAt >= now && e.ExpiresAt <= soon,
            cancellationToken).ConfigureAwait(false);
        var failed = await envelopes.CountAsync(
            e => (e.Status == SignatureEnvelopeStatuses.Declined || e.Status == SignatureEnvelopeStatuses.Expired) && e.UpdatedAt >= recent,
            cancellationToken).ConfigureAwait(false);
        return new SignatureDashboardDto { Pending = pending, CompletedThisMonth = completed, ExpiringSoon = expiring, DeclinedOrFailed = failed };
    }
}
