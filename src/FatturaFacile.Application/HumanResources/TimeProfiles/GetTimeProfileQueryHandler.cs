// <copyright file="GetTimeProfileQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeProfiles;

/// <summary>Handles <see cref="GetTimeProfileQuery"/>: everyone reads the own profile, the owners and administrators that of any user.</summary>
/// <param name="actors">The actors.</param>
/// <param name="profiles">The recording profiles.</param>
public sealed class GetTimeProfileQueryHandler(TimeActors actors, IRepository<TimeProfile> profiles)
    : IRequestHandler<GetTimeProfileQuery, TimeProfileDto>
{
    /// <inheritdoc/>
    public Task<TimeProfileDto> Handle(GetTimeProfileQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeProfileDto> HandleCoreAsync(GetTimeProfileQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureCanReachAsync(request.UserId, cancellationToken).ConfigureAwait(false);
        await actors.EnsureMemberAsync(request.UserId, cancellationToken).ConfigureAwait(false);
        var profile = (await profiles.ListAsync(x => x.UserId == request.UserId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return TimeProfileViews.View(request.UserId, profile);
    }
}
