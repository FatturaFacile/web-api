// <copyright file="AcceptGpsConsentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.SelfService;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="AcceptGpsConsentCommand"/>.</summary>
/// <param name="own">The employee of the caller.</param>
/// <param name="actors">The caller.</param>
/// <param name="profiles">The regime of the employees.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AcceptGpsConsentCommandHandler(OwnEmployee own, TimeActors actors, AttendanceProfiles profiles, IUnitOfWork unitOfWork)
    : IRequestHandler<AcceptGpsConsentCommand, ClockSettingsDto>
{
    /// <inheritdoc/>
    public Task<ClockSettingsDto> Handle(AcceptGpsConsentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ClockSettingsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        _ = await own.GetAsync(cancellationToken).ConfigureAwait(false);
        var regime = await profiles.AcceptConsentAsync(actors.RequireUserId(), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ClockSettingsDto(regime.GeolocationEnabled, PrivacyNoticeAcknowledged: regime.PrivacyNoticeAcknowledgedAt is not null);
    }
}
