// <copyright file="AcademyCertificateIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Academy.Missions;

/// <summary>
/// Issues the certificate of a user when every mission of a track is completed; a track has one certificate per user.
/// </summary>
/// <param name="missions">The missions.</param>
/// <param name="progress">The progress rows.</param>
/// <param name="certificates">The certificates.</param>
/// <param name="users">The user directory.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AcademyCertificateIssuer(
    IRepository<InteractiveMission> missions,
    IRepository<UserAcademyProgress> progress,
    IRepository<AcademyCertificate> certificates,
    IUserDirectory users,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Issues the certificate when it is due.</summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="completed">The progress row just completed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the certificate, if due, is saved.</returns>
    public Task IssueWhenTrackIsCompleteAsync(Guid tenantId, UserAcademyProgress completed, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(completed);
        return IssueCoreAsync(tenantId, completed.UserId, completed.TrackId, cancellationToken);
    }

    private async Task IssueCoreAsync(Guid tenantId, Guid userId, Guid trackId, CancellationToken cancellationToken)
    {
        var total = await missions.CountAsync(m => m.TrackId == trackId, cancellationToken).ConfigureAwait(false);
        var done = await progress
            .ListAsync(p => p.TenantId == tenantId && p.UserId == userId && p.TrackId == trackId && p.Status == AcademyProgressStatuses.Completed, cancellationToken)
            .ConfigureAwait(false);
        if (total == 0 || done.Count < total
            || await certificates.AnyAsync(c => c.TenantId == tenantId && c.UserId == userId && c.TrackId == trackId, cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        var holder = await users.FindAsync(userId, cancellationToken).ConfigureAwait(false);
        var certificate = new AcademyCertificate(userId, trackId, AcademyCodes.CertificateCode(), holder?.Name ?? string.Empty, done.Sum(p => p.XpAwarded), clock.UtcNow);
        certificate.AssignTenant(tenantId);
        await certificates.AddAsync(certificate, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
