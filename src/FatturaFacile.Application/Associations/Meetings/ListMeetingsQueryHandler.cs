// <copyright file="ListMeetingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="ListMeetingsQuery"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="grid">The grid.</param>
public sealed class ListMeetingsQueryHandler(AssociationCapabilityGate gate, IRepository<AssociationMeeting> meetings, IGridQuery grid)
    : IRequestHandler<ListMeetingsQuery, GridResult<MeetingDto>>
{
    private static readonly GridColumnMap<AssociationMeeting> Columns = new GridColumnMap<AssociationMeeting>()
        .Add("scheduled_at", x => x.ScheduledAt)
        .Add("title", x => x.Title)
        .Add("body", x => x.Body)
        .Add("status", x => x.Status);

    /// <inheritdoc/>
    public Task<GridResult<MeetingDto>> Handle(ListMeetingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MeetingDto>> HandleCoreAsync(ListMeetingsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var query = meetings.Query();
        if (!string.IsNullOrWhiteSpace(request.Body))
        {
            query = query.Where(m => m.Body == request.Body);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(m => m.Status == request.Status);
        }

        var result = await grid.ExecuteAsync(
            query.OrderByDescending(m => m.ScheduledAt).ThenByDescending(m => m.Id),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        return result.Map(MeetingMapping.ToDto);
    }
}
