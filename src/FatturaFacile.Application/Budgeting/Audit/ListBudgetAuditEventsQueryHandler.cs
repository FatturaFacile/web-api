// <copyright file="ListBudgetAuditEventsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Audit;

/// <summary>Handles <see cref="ListBudgetAuditEventsQuery"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="events">The events.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBudgetAuditEventsQueryHandler(IRepository<BudgetVersion> versions, IRepository<BudgetAuditEvent> events, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListBudgetAuditEventsQuery, GridResult<BudgetAuditEventDto>>
{
    private static readonly GridColumnMap<BudgetAuditEvent> Columns = new GridColumnMap<BudgetAuditEvent>()
        .Add("action", e => e.Action)
        .Add("user_id", e => e.UserId);

    /// <inheritdoc/>
    public Task<GridResult<BudgetAuditEventDto>> Handle(ListBudgetAuditEventsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BudgetAuditEventDto>> HandleCoreAsync(ListBudgetAuditEventsQuery request, CancellationToken cancellationToken)
    {
        var versionId = request.VersionId;
        if (!await versions.AnyAsync(v => v.Id == versionId, cancellationToken).ConfigureAwait(false))
        {
            throw BudgetErrors.VersionNotFound();
        }

        // The identifiers are UUIDv7, so ordering by them is ordering by creation.
        var selection = events.Query().Where(e => e.SubjectType == BudgetAuditSubjects.Version && e.SubjectId == versionId).OrderByDescending(e => e.Id);
        var result = await gridQuery.ExecuteAsync(selection, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<BudgetAuditEventDto>);
    }
}
