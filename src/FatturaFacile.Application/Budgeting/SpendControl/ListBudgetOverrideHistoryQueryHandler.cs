// <copyright file="ListBudgetOverrideHistoryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Budgeting.Audit;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Handles <see cref="ListBudgetOverrideHistoryQuery"/>.</summary>
/// <param name="overrides">The overrides.</param>
/// <param name="events">The events.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListBudgetOverrideHistoryQueryHandler(
    IRepository<BudgetOverride> overrides,
    IRepository<BudgetAuditEvent> events,
    IGridQuery gridQuery,
    IMapper mapper) : IRequestHandler<ListBudgetOverrideHistoryQuery, GridResult<BudgetAuditEventDto>>
{
    private static readonly GridColumnMap<BudgetAuditEvent> Columns = new GridColumnMap<BudgetAuditEvent>()
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<BudgetAuditEventDto>> Handle(ListBudgetOverrideHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<BudgetAuditEventDto>> HandleCoreAsync(ListBudgetOverrideHistoryQuery request, CancellationToken cancellationToken)
    {
        var id = request.Id;
        if (!await overrides.AnyAsync(o => o.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw BudgetErrors.OverrideNotFound();
        }

        var ordered = events.Query()
            .Where(e => e.SubjectType == BudgetAuditSubjects.Override && e.SubjectId == id)
            .OrderBy(e => e.CreatedAt).ThenBy(e => e.Id);
        var result = await gridQuery.ExecuteAsync(ordered, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<BudgetAuditEventDto>);
    }
}
