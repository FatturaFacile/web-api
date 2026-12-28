// <copyright file="TrackEnrolmentApplicationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>Handles <see cref="TrackEnrolmentApplicationQuery"/>.</summary>
/// <param name="resolver">The form resolver.</param>
/// <param name="applications">The applications.</param>
public sealed class TrackEnrolmentApplicationQueryHandler(
    EnrolmentFormResolver resolver,
    IRepository<AssociationEnrolmentApplication> applications)
    : IRequestHandler<TrackEnrolmentApplicationQuery, EnrolmentTrackingDto>
{
    /// <inheritdoc/>
    public Task<EnrolmentTrackingDto> Handle(TrackEnrolmentApplicationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EnrolmentTrackingDto> HandleCoreAsync(TrackEnrolmentApplicationQuery request, CancellationToken cancellationToken)
    {
        var (form, _) = await resolver.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var hash = PortalTokenService.HashToken(request.TrackingCode);
        var found = await applications.ListAsync(a => a.FormId == form.Id && a.TrackingHash == hash, cancellationToken).ConfigureAwait(false);
        var application = found.Count > 0 ? found[0] : throw AssociationErrors.NotFound("Application not found.");
        return new EnrolmentTrackingDto(
            string.Equals(application.Status, AssociationEnrolmentApplication.PendingBoardStatus, StringComparison.Ordinal)
                ? AssociationEnrolmentApplication.SubmittedStatus
                : application.Status);
    }
}
