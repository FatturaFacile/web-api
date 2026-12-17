// <copyright file="GetMpsReleaseValidationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Common;
using MediatR;

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>Handles <see cref="GetMpsReleaseValidationQuery"/>.</summary>
/// <param name="store">The schedule reader.</param>
/// <param name="validator">The checks.</param>
public sealed class GetMpsReleaseValidationQueryHandler(MpsStore store, MpsReleaseValidator validator)
    : IRequestHandler<GetMpsReleaseValidationQuery, MpsReleaseValidationDto>
{
    /// <inheritdoc/>
    public Task<MpsReleaseValidationDto> Handle(GetMpsReleaseValidationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MpsReleaseValidationDto> HandleCoreAsync(GetMpsReleaseValidationQuery request, CancellationToken cancellationToken)
    {
        var horizon = await store.HorizonAsync(request.HorizonId, cancellationToken).ConfigureAwait(false);
        return await validator.ValidateAsync(horizon, MpsIds.Parse(request.ScheduleIds), cancellationToken).ConfigureAwait(false);
    }
}
