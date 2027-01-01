// <copyright file="ListConsignmentLotsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="ListConsignmentLotsQuery"/>.
/// </summary>
/// <param name="lots">The lots.</param>
/// <param name="agreements">The agreements.</param>
/// <param name="executor">The executor.</param>
/// <param name="views">The views.</param>
/// <param name="calendar">The calendar.</param>
public sealed class ListConsignmentLotsQueryHandler(
    IRepository<ConsignmentLotPosition> lots,
    IRepository<ConsignmentAgreement> agreements,
    IQueryExecutor executor,
    ConsignmentViews views,
    ITenantCalendar calendar)
    : IRequestHandler<ListConsignmentLotsQuery, GridPagedResult<ConsignmentLotDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<ConsignmentLotDto>> Handle(ListConsignmentLotsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<ConsignmentLotPosition> Filter(IQueryable<ConsignmentLotPosition> query, ListConsignmentLotsQuery request)
    {
        if (request.AgreementId is { } agreement)
        {
            query = query.Where(l => l.AgreementId == agreement);
        }

        if (request.ProductId is { } product)
        {
            query = query.Where(l => l.ProductId == product);
        }

        return string.IsNullOrEmpty(request.Status) ? query : query.Where(l => l.Status == request.Status);
    }

    private static IQueryable<ConsignmentLotPosition> OfLight(IQueryable<ConsignmentLotPosition> query, string light, DateOnly today)
    {
        string[] open = [.. ConsignmentVocabulary.OpenLotStatuses];
        var red = today.AddDays(ConsignmentRules.RedDays);
        var amber = today.AddDays(ConsignmentRules.AmberDays);
        query = query.Where(l => open.Contains(l.Status));
        return light switch
        {
            ConsignmentVocabulary.Red => query.Where(l => l.DeadlineDate <= red),
            ConsignmentVocabulary.Amber => query.Where(l => l.DeadlineDate > red && l.DeadlineDate <= amber),
            _ => query.Where(l => l.DeadlineDate > amber),
        };
    }

    private async Task<GridPagedResult<ConsignmentLotDto>> HandleCoreAsync(ListConsignmentLotsQuery request, CancellationToken cancellationToken)
    {
        var query = Filter(lots.Query(), request);
        if (!string.IsNullOrEmpty(request.Direction))
        {
            var owners = agreements.Query().Where(a => a.Direction == request.Direction).Select(a => a.Id);
            query = query.Where(l => owners.Contains(l.AgreementId));
        }

        if (!string.IsNullOrEmpty(request.TrafficLight))
        {
            var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            query = OfLight(query, request.TrafficLight, today);
        }

        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(
            query.OrderBy(l => l.DeadlineDate).ThenBy(l => l.Id).Skip((request.Page - 1) * request.PerPage).Take(request.PerPage),
            cancellationToken).ConfigureAwait(false);
        var items = await views.LotsAsync(rows, cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<ConsignmentLotDto>(items, total, request.Page, request.PerPage);
    }
}
