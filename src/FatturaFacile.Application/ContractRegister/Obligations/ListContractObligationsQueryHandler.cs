// <copyright file="ListContractObligationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Obligations;

/// <summary>
/// Handles <see cref="ListContractObligationsQuery"/> (Laravel "ContractObligationService::query"): soonest due first, then the
/// oldest entered.
/// </summary>
/// <param name="obligations">The obligations.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListContractObligationsQueryHandler(IRepository<ContractObligation> obligations, ITenantCalendar calendar, IGridQuery gridQuery)
    : IRequestHandler<ListContractObligationsQuery, GridResult<ContractObligationDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ContractObligationDto>> Handle(ListContractObligationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<ContractObligation> Narrow(IQueryable<ContractObligation> query, ContractObligationFilter filter, DateOnly today)
    {
        if (!string.IsNullOrEmpty(filter.ContractKind))
        {
            var kind = filter.ContractKind;
            query = query.Where(o => o.ContractKind == kind);
        }

        if (filter.ContractGuid() is { } contract)
        {
            query = query.Where(o => o.ContractId == contract);
        }

        if (!string.IsNullOrEmpty(filter.Type))
        {
            var type = filter.Type;
            query = query.Where(o => o.Type == type);
        }

        if (!string.IsNullOrEmpty(filter.Status))
        {
            var status = filter.Status;
            query = query.Where(o => o.Status == status);
        }

        if (filter.OwnerGuid() is { } owner)
        {
            query = query.Where(o => o.OwnerUserId == owner);
        }

        // A window of 0 days is "falsy" in the legacy "when": it keeps everything, like a missing filter.
        if (filter.DueDays() is > 0 and var days)
        {
            var last = today.AddDays(days);
            query = query.Where(o => o.Status == ContractObligationStatuses.Open && o.DueDate >= today && o.DueDate <= last);
        }

        return filter.OverdueOnly() ? query.Where(o => o.Status == ContractObligationStatuses.Open && o.DueDate < today) : query;
    }

    private async Task<GridResult<ContractObligationDto>> HandleCoreAsync(ListContractObligationsQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var source = Narrow(obligations.Query(), request.Filter, today).OrderBy(o => o.DueDate).ThenBy(o => o.CreatedAt);
        var result = await gridQuery.ExecuteAsync(source, ContractObligationGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ContractObligationDto>(values);
        }

        var page = result.Page!;
        var items = page.Items.Select(o => ContractRegisterPresenter.PresentObligation(o, today)).ToArray();
        return GridResult.FromPage(new GridPagedResult<ContractObligationDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
