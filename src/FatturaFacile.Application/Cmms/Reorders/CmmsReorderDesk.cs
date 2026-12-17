// <copyright file="CmmsReorderDesk.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Application.Cmms.SpareParts;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>Raises and describes the reorder requests of the spare parts.</summary>
/// <param name="requests">The requests.</param>
/// <param name="spareParts">The spare parts.</param>
/// <param name="products">The catalogue products.</param>
/// <param name="stock">The stock reader.</param>
/// <param name="notifier">Delivers the notifications.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class CmmsReorderDesk(
    IRepository<CmmsReorderRequest> requests,
    IRepository<CmmsSparePart> spareParts,
    IRepository<CatalogProduct> products,
    CmmsStockReader stock,
    ICmmsReorderNotifier notifier,
    IMapper mapper,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Loads a request.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The request.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">It does not exist.</exception>
    public async Task<CmmsReorderRequest> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await requests.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CmmsErrors.ReorderNotFound();

    /// <summary>Raises the request a person asks for.</summary>
    /// <param name="part">The spare part.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="notes">The notes.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The request.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A request of the product is already pending.</exception>
    public Task<CmmsReorderRequest> RequestAsync(CmmsSparePart part, decimal quantity, string? notes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(part);
        return RequestCoreAsync(part, quantity, notes, cancellationToken);
    }

    /// <summary>Raises the missing requests of the spare parts under their threshold: one per product and warehouse.</summary>
    /// <param name="productId">The product, or all when absent.</param>
    /// <param name="workOrderId">The work order whose consumption triggers the check.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The new requests.</returns>
    public async Task<IReadOnlyList<CmmsReorderRequest>> EvaluateAsync(Guid? productId, Guid? workOrderId, CancellationToken cancellationToken)
    {
        var parts = await spareParts.ListAsync(
            x => (productId == null || x.ProductId == productId) && x.ReorderPoint + x.MinStock + x.SafetyStock > 0m,
            cancellationToken).ConfigureAwait(false);
        var trigger = workOrderId is null ? CmmsReorderVocabulary.ThresholdTrigger : CmmsReorderVocabulary.WorkOrderTrigger;
        var created = new List<CmmsReorderRequest>();
        foreach (var group in parts.GroupBy(x => (x.ProductId, x.WarehouseId)))
        {
            var (product, warehouse) = group.Key;
            var onHand = await OnHandAsync(product, warehouse, cancellationToken).ConfigureAwait(false);
            var due = group
                .Where(x => !string.Equals(CmmsPlanVocabulary.StockHealth(onHand, x.ReorderPoint, x.MinStock, x.SafetyStock), CmmsPlanVocabulary.StockOk, StringComparison.Ordinal))
                .OrderByDescending(x => x.ReorderQuantity)
                .ThenBy(x => x.CreatedAt)
                .ToList();
            if (due.Count == 0 || await IsPendingAsync(product, warehouse, cancellationToken).ConfigureAwait(false))
            {
                continue;
            }

            var request = New(due[0], Quantity(due, onHand), trigger);
            request.WorkOrderId = workOrderId;
            await StoreAsync(request, onHand, cancellationToken).ConfigureAwait(false);
            created.Add(request);
        }

        return created;
    }

    /// <summary>Describes one request.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The description.</returns>
    public async Task<CmmsReorderRequestDto> DescribeAsync(CmmsReorderRequest request, CancellationToken cancellationToken) =>
        (await DescribeAsync([request], cancellationToken).ConfigureAwait(false))[0];

    /// <summary>Describes requests with their products.</summary>
    /// <param name="rows">The requests.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The descriptions, in the same order.</returns>
    public Task<IReadOnlyList<CmmsReorderRequestDto>> DescribeAsync(IReadOnlyList<CmmsReorderRequest> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return DescribeCoreAsync(rows, cancellationToken);
    }

    private static decimal Quantity(IReadOnlyList<CmmsSparePart> due, decimal onHand)
    {
        var fixedQuantity = due.Max(x => x.ReorderQuantity);
        if (fixedQuantity > 0m)
        {
            return fixedQuantity;
        }

        var target = due.Max(x => Math.Max(x.ReorderPoint, Math.Max(x.MinStock, x.RecommendedQuantity)));
        return Math.Max(1m, Math.Round(target - onHand, 4, MidpointRounding.AwayFromZero));
    }

    private CmmsReorderRequest New(CmmsSparePart part, decimal quantity, string trigger)
    {
        var request = new CmmsReorderRequest
        {
            Number = AssetNumbering.Dated("RR", clock.UtcNow),
            SparePartId = part.Id,
            ProductId = part.ProductId,
            WarehouseId = part.WarehouseId,
            Quantity = quantity,
            Trigger = trigger,
        };
        request.EnsureIdentity();
        return request;
    }

    private async Task<decimal> OnHandAsync(Guid productId, Guid? warehouseId, CancellationToken cancellationToken) =>
        (await stock.OnHandAsync([productId], warehouseId, cancellationToken).ConfigureAwait(false)).GetValueOrDefault(productId);

    private Task<bool> IsPendingAsync(Guid productId, Guid? warehouseId, CancellationToken cancellationToken) =>
        requests.AnyAsync(
            x => x.ProductId == productId && x.Status == CmmsReorderVocabulary.Pending && (warehouseId == null || x.WarehouseId == warehouseId),
            cancellationToken);

    private async Task StoreAsync(CmmsReorderRequest request, decimal onHand, CancellationToken cancellationToken)
    {
        await requests.AddAsync(request, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var notice = new CmmsReorderNotice(request.Id, request.Number, request.ProductId, request.Quantity, onHand, request.Trigger);
        await notifier.NotifyAsync(notice, cancellationToken).ConfigureAwait(false);
    }

    private async Task<CmmsReorderRequest> RequestCoreAsync(CmmsSparePart part, decimal quantity, string? notes, CancellationToken cancellationToken)
    {
        if (await IsPendingAsync(part.ProductId, part.WarehouseId, cancellationToken).ConfigureAwait(false))
        {
            throw CmmsErrors.ReorderAlreadyPending();
        }

        var request = New(part, quantity, CmmsReorderVocabulary.ManualTrigger);
        request.RequestedBy = currentUser.UserId;
        request.Notes = notes;
        var onHand = await OnHandAsync(part.ProductId, part.WarehouseId, cancellationToken).ConfigureAwait(false);
        await StoreAsync(request, onHand, cancellationToken).ConfigureAwait(false);
        return request;
    }

    private async Task<IReadOnlyList<CmmsReorderRequestDto>> DescribeCoreAsync(IReadOnlyList<CmmsReorderRequest> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(x => x.ProductId).Distinct().ToList();
        var byId = (await products.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return
        [
            .. rows.Select(x => mapper.Map<CmmsReorderRequestDto>(x) with
            {
                Product = byId.GetValueOrDefault(x.ProductId) is { } product ? new CmmsReorderProductDto(product.Id, product.Sku, product.Name) : null,
            }),
        ];
    }
}
