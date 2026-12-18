// <copyright file="GetOwnClockSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.SelfService;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Handles <see cref="GetOwnClockSettingsQuery"/>.</summary>
/// <param name="own">The own employee.</param>
/// <param name="actors">The actors.</param>
/// <param name="profiles">The recording profiles.</param>
public sealed class GetOwnClockSettingsQueryHandler(OwnEmployee own, TimeActors actors, IRepository<TimeProfile> profiles)
    : IRequestHandler<GetOwnClockSettingsQuery, ClockSettingsDto>
{
    /// <inheritdoc/>
    public Task<ClockSettingsDto> Handle(GetOwnClockSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ClockSettingsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        _ = await own.GetAsync(cancellationToken).ConfigureAwait(false);
        var userId = actors.RequireUserId();
        var profile = (await profiles.ListAsync(x => x.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return new ClockSettingsDto(profile?.GeolocationEnabled ?? false, profile?.PrivacyNoticeAcknowledgedAt is not null);
    }
}
