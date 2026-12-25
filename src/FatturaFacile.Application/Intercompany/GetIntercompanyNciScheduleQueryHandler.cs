// <copyright file="GetIntercompanyNciScheduleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="GetIntercompanyNciScheduleQuery"/>.
/// </summary>
/// <param name="access">The run access.</param>
/// <param name="schedules">The schedules.</param>
public sealed class GetIntercompanyNciScheduleQueryHandler(
    IntercompanyRunAccess access,
    IntercompanyRunSchedules schedules)
    : IRequestHandler<GetIntercompanyNciScheduleQuery, IntercompanyNciScheduleDto>
{
    /// <inheritdoc />
    public Task<IntercompanyNciScheduleDto> Handle(GetIntercompanyNciScheduleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntercompanyNciScheduleDto> HandleCoreAsync(GetIntercompanyNciScheduleQuery request, CancellationToken cancellationToken)
    {
        var (run, group) = await access.GetAsync(request.RunId, cancellationToken).ConfigureAwait(false);
        return await schedules.NciAsync(run, group, cancellationToken).ConfigureAwait(false);
    }
}
