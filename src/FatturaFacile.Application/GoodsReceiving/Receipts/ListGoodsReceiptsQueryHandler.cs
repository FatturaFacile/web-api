// <copyright file="ListGoodsReceiptsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Handles <see cref="ListGoodsReceiptsQuery"/> (Laravel "GoodsReceiptService::paginate"): the receipts of the tenant, latest
/// arrival first, narrowed by the filters.
/// </summary>
/// <param name="receipts">The receipts.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="views">The view builder.</param>
public sealed class ListGoodsReceiptsQueryHandler(
    IRepository<GoodsReceivingReceipt> receipts,
    IRepository<PurchaseOrder> orders,
    IGridQuery gridQuery,
    GoodsReceiptViewBuilder views) : IRequestHandler<ListGoodsReceiptsQuery, GridResult<GoodsReceiptDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<GoodsReceiptDto>> Handle(ListGoodsReceiptsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateOnly? ParseDay(string? value) =>
        DateOnly.TryParseExact(value?.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;

    private static Guid? ParseId(string? value) => Guid.TryParse(value, out var id) ? id : null;

    private IQueryable<GoodsReceivingReceipt> Narrow(ListGoodsReceiptsQuery request)
    {
        var source = receipts.Query();
        if (!string.IsNullOrWhiteSpace(request.ReceiptNumber))
        {
            var number = request.ReceiptNumber.Trim().ToLowerInvariant();
            source = source.Where(r => r.ReceiptNumber.ToLowerInvariant().Contains(number));
        }

        if (!string.IsNullOrWhiteSpace(request.SupplierDdtNumber))
        {
            var ddt = request.SupplierDdtNumber.Trim().ToLowerInvariant();
            source = source.Where(r => r.SupplierDdtNumber.ToLowerInvariant().Contains(ddt));
        }

        if (!string.IsNullOrWhiteSpace(request.PoNumber))
        {
            var po = request.PoNumber.Trim().ToLowerInvariant();
            var matching = orders.Query().Where(o => o.OrderNumber.ToLowerInvariant().Contains(po) || (o.PoNumber != null && o.PoNumber.ToLowerInvariant().Contains(po))).Select(o => o.Id);
            source = source.Where(r => matching.Contains(r.PurchaseOrderId));
        }

        if (!string.IsNullOrWhiteSpace(request.SupplierId))
        {
            var supplier = ParseId(request.SupplierId);
            source = source.Where(r => r.SupplierId == supplier);
        }

        if (!string.IsNullOrWhiteSpace(request.WarehouseId))
        {
            var warehouse = ParseId(request.WarehouseId);
            source = source.Where(r => r.WarehouseId == warehouse);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status;
            source = source.Where(r => r.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(request.PackageCondition))
        {
            var condition = request.PackageCondition;
            source = source.Where(r => r.PackageCondition == condition);
        }

        if (ParseDay(request.ArrivalFrom) is { } from)
        {
            source = source.Where(r => r.PhysicalArrivalDate >= from);
        }

        if (ParseDay(request.ArrivalTo) is { } to)
        {
            source = source.Where(r => r.PhysicalArrivalDate <= to);
        }

        return source;
    }

    private async Task<GridResult<GoodsReceiptDto>> HandleCoreAsync(ListGoodsReceiptsQuery request, CancellationToken cancellationToken)
    {
        var ordered = Narrow(request).OrderByDescending(r => r.PhysicalArrivalDate).ThenBy(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, GoodsReceiptGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<GoodsReceiptDto>(values);
        }

        var page = result.Page!;
        var built = await views.BuildAsync([.. page.Items], withLines: false, cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<GoodsReceiptDto>([.. built], page.Total, page.CurrentPage, page.PerPage));
    }
}
