// <copyright file="ListProfilesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="ListProfilesQuery"/>: the saved working time profiles with the attendance rules of their employees.</summary>
/// <param name="profiles">The working time profiles.</param>
/// <param name="rules">The labour rules.</param>
/// <param name="directory">The employees.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListProfilesQueryHandler(IRepository<TimeProfile> profiles, AttendanceProfiles rules, AttendanceDirectory directory, IGridQuery gridQuery)
    : IRequestHandler<ListProfilesQuery, GridResult<AttProfileDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<AttProfileDto>> Handle(ListProfilesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<AttProfileDto>> HandleCoreAsync(ListProfilesQuery request, CancellationToken cancellationToken)
    {
        var query = profiles.Query();
        if (request.Jurisdiction is { } jurisdiction)
        {
            var law = jurisdiction.Trim().ToUpperInvariant();
            query = query.Where(p => p.Jurisdiction == law);
        }

        if (request.SecoRegime is { } regime)
        {
            var mode = AttTrackingModes.ModeOfRegime(regime);
            query = query.Where(p => p.Mode == mode);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderBy(p => p.CreatedAt).ThenBy(p => p.Id), AttListing.Profiles, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        List<TimeProfile> rows = result.Page is { } current ? [.. current.Items] : [];
        var computed = (await rules.RulesOfAsync(rows, cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.UserId);
        var summaries = await directory.SummariesAsync([.. rows.Select(p => p.UserId)], cancellationToken).ConfigureAwait(false);
        return result.Map(p => AttendanceViews.Profile(computed[p.UserId]) with { Employee = summaries.GetValueOrDefault(p.UserId) });
    }
}
