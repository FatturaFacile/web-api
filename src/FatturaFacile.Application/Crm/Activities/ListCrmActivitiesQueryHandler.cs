// <copyright file="ListCrmActivitiesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Handles <see cref="ListCrmActivitiesQuery"/>.</summary>
/// <param name="activities">The activities.</param>
/// <param name="grid">The grid.</param>
/// <param name="references">The references.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCrmActivitiesQueryHandler(
    IRepository<CrmActivity> activities,
    IGridQuery grid,
    CrmReferences references,
    IDateTimeProvider clock,
    IMapper mapper)
    : IRequestHandler<ListCrmActivitiesQuery, GridResult<CrmActivityDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CrmActivityDto>> Handle(ListCrmActivitiesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CrmActivityDto>> HandleCoreAsync(ListCrmActivitiesQuery request, CancellationToken cancellationToken)
    {
        var query = activities.Query();
        if (!string.IsNullOrEmpty(request.Type))
        {
            query = query.Where(a => a.Type == request.Type);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(a => a.Status == request.Status);
        }

        Guid? assignee = Guid.TryParse(request.AssignedUserId, out var parsed) ? parsed : null;
        if (string.Equals(request.AssignedUserId, "me", StringComparison.Ordinal))
        {
            assignee = references.ActorId;
        }

        if (assignee is not null)
        {
            query = query.Where(a => a.AssignedUserId == assignee);
        }

        if (!string.IsNullOrEmpty(request.RelatedType) && request.RelatedId is { } relatedId)
        {
            query = query.Where(a => a.RelatedType == request.RelatedType && a.RelatedId == relatedId);
        }

        if (request.Overdue)
        {
            var today = clock.UtcNow.Date;
            query = query.Where(a => (a.Status == CrmActivityStatuses.Pending || a.Status == CrmActivityStatuses.InProgress) && a.DueDate < today);
        }

        var columns = new GridColumnMap<CrmActivity>()
            .Add("subject", a => a.Subject)
            .Add("type", a => a.Type)
            .Add("status", a => a.Status)
            .Add("priority", a => a.Priority)
            .Add("due_date", a => a.DueDate)
            .Add("created_at", a => a.CreatedAt);
        var page = await grid.ExecuteAsync(query.OrderBy(a => a.DueDate).ThenBy(a => a.Id), columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(mapper.Map<CrmActivityDto>);
    }
}
