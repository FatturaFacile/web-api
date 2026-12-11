// <copyright file="ScopeDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// Checks that the record of a tolerance or quality-control scope exists in the company and builds its display label (Laravel
/// "GoodsReceivingSettingsService::scopeExists" and "labels").
/// </summary>
/// <param name="suppliers">The suppliers.</param>
/// <param name="items">The stock items.</param>
/// <param name="categories">The stock item categories.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="orderLines">The purchase order lines.</param>
public sealed class ScopeDirectory(
    IRepository<Supplier> suppliers,
    IRepository<StockItem> items,
    IRepository<StockItemCategory> categories,
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderLine> orderLines)
{
    /// <summary>
    /// Builds the key of a scoped record in the dictionary returned by <see cref="LabelsAsync"/>.
    /// </summary>
    /// <param name="type">The scope type.</param>
    /// <param name="id">The record.</param>
    /// <returns>The key.</returns>
    public static string Key(string type, Guid id) => type + ":" + id.ToString("D");

    /// <summary>
    /// Determines whether the record of a scope exists.
    /// </summary>
    /// <param name="scopeType">The scope type.</param>
    /// <param name="scopeId">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the record exists in the company.</returns>
    public Task<bool> ExistsAsync(string scopeType, Guid scopeId, CancellationToken cancellationToken) => scopeType switch
    {
        DeliveryToleranceScopes.Supplier => suppliers.AnyAsync(s => s.Id == scopeId, cancellationToken),
        DeliveryToleranceScopes.Item => items.AnyAsync(i => i.Id == scopeId, cancellationToken),
        QcScopes.ItemCategory => categories.AnyAsync(c => c.Id == scopeId, cancellationToken),
        DeliveryToleranceScopes.PurchaseOrderLine => orderLines.AnyAsync(l => l.Id == scopeId, cancellationToken),
        _ => Task.FromResult(false),
    };

    /// <summary>
    /// Builds the display labels of scoped records.
    /// </summary>
    /// <param name="scopes">The scope types and records.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The label by "type:id"; a record without a label is missing.</returns>
    public Task<IReadOnlyDictionary<string, string>> LabelsAsync(IReadOnlyCollection<(string Type, Guid? Id)> scopes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(scopes);
        return LabelsCoreAsync(scopes, cancellationToken);
    }

    private static List<Guid> Ids(IReadOnlyCollection<(string Type, Guid? Id)> scopes, string type) =>
        [.. scopes.Where(s => string.Equals(s.Type, type, StringComparison.Ordinal) && s.Id is not null).Select(s => s.Id!.Value).Distinct()];

    private async Task<IReadOnlyDictionary<string, string>> LabelsCoreAsync(IReadOnlyCollection<(string Type, Guid? Id)> scopes, CancellationToken cancellationToken)
    {
        var labels = new Dictionary<string, string>(StringComparer.Ordinal);
        var supplierIds = Ids(scopes, DeliveryToleranceScopes.Supplier);
        foreach (var supplier in supplierIds.Count == 0 ? [] : await suppliers.ListAsync(s => supplierIds.Contains(s.Id), cancellationToken).ConfigureAwait(false))
        {
            labels[Key(DeliveryToleranceScopes.Supplier, supplier.Id)] = (supplier.SupplierCode + " " + supplier.CompanyName).Trim();
        }

        var itemIds = Ids(scopes, DeliveryToleranceScopes.Item);
        foreach (var item in itemIds.Count == 0 ? [] : await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false))
        {
            labels[Key(DeliveryToleranceScopes.Item, item.Id)] = (item.Sku + " " + item.Name).Trim();
        }

        var categoryIds = Ids(scopes, QcScopes.ItemCategory);
        foreach (var category in categoryIds.Count == 0 ? [] : await categories.ListAsync(c => categoryIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
        {
            labels[Key(QcScopes.ItemCategory, category.Id)] = (category.Code + " " + category.Name).Trim();
        }

        await AddOrderLineLabelsAsync(labels, Ids(scopes, DeliveryToleranceScopes.PurchaseOrderLine), cancellationToken).ConfigureAwait(false);
        return labels;
    }

    private async Task AddOrderLineLabelsAsync(Dictionary<string, string> labels, List<Guid> lineIds, CancellationToken cancellationToken)
    {
        if (lineIds.Count == 0)
        {
            return;
        }

        var lines = await orderLines.ListAsync(l => lineIds.Contains(l.Id), cancellationToken).ConfigureAwait(false);
        var orderIds = lines.Select(l => l.PurchaseOrderId).Distinct().ToList();
        var numbers = (await orders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id, o => o.PoNumber ?? o.OrderNumber);
        foreach (var line in lines)
        {
            if (numbers.TryGetValue(line.PurchaseOrderId, out var number))
            {
                labels[Key(DeliveryToleranceScopes.PurchaseOrderLine, line.Id)] = number + " #" + line.LineNumber.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
        }
    }
}
