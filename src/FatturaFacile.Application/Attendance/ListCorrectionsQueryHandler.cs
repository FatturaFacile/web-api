// <copyright file="ListCorrectionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="ListCorrectionsQuery"/>: the own requests, or every one for the personnel office.</summary>
/// <param name="actors">The caller.</param>
/// <param name="directory">The employees.</param>
/// <param name="corrections">The correction requests.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="views">The views.</param>
public sealed class ListCorrectionsQueryHandler(TimeActors actors, AttendanceDirectory directory, IRepository<AttCorrection> corrections, IGridQuery gridQuery, AttendanceViews views)
    : IRequestHandler<ListCorrectionsQuery, GridResult<AttCorrectionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<AttCorrectionDto>> Handle(ListCorrectionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<AttCorrectionDto>> HandleCoreAsync(ListCorrectionsQuery request, CancellationToken cancellationToken)
    {
        var manager = await actors.IsManagerAsync(cancellationToken).ConfigureAwait(false);
        var userId = manager ? request.EmployeeId : actors.RequireUserId();
        var query = corrections.Query();
        if (userId is { } person)
        {
            query = query.Where(c => c.UserId == person);
        }

        if (request.Status is { } status)
        {
            query = query.Where(c => c.Status == status);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(c => c.WorkDate).ThenByDescending(c => c.CreatedAt).ThenBy(c => c.Id), AttListing.Corrections, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        List<Guid> people = result.Page is { } current ? [.. current.Items.Select(c => c.UserId).Distinct()] : [];
        var summaries = await directory.SummariesAsync(people, cancellationToken).ConfigureAwait(false);
        return result.Map(c => views.Correction(c, summaries.GetValueOrDefault(c.UserId)));
    }
}
