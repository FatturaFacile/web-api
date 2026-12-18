// <copyright file="IssueKioskTokenCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="IssueKioskTokenCommand"/>: only the digest of the secret is stored.</summary>
/// <param name="book">The sites.</param>
/// <param name="sites">The geofence sites.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class IssueKioskTokenCommandHandler(GeofenceSiteBook book, IRepository<AttGeofenceSite> sites, AttendanceViews views, IUnitOfWork unitOfWork, TimeProvider clock)
    : IRequestHandler<IssueKioskTokenCommand, AttKioskTokenDto>
{
    /// <inheritdoc/>
    public Task<AttKioskTokenDto> Handle(IssueKioskTokenCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttKioskTokenDto> HandleCoreAsync(IssueKioskTokenCommand request, CancellationToken cancellationToken)
    {
        var site = await book.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var (token, hash) = KioskTokens.Issue(site.Id);
        site.KioskTokenHash = hash;
        site.KioskTokenIssuedAt = clock.GetUtcNow().UtcDateTime;
        sites.Update(site);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new AttKioskTokenDto { Site = views.Site(site), KioskToken = token };
    }
}
