// <copyright file="ToleranceResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GoodsReceiving.Common;

/// <summary>
/// The delivery tolerance of an order line (Laravel "ToleranceResolver"): the most specific setting wins - purchase order line,
/// item, supplier, tenant default. Without a tenant default row the receipt tolerances of the procurement settings apply, in
/// "warn" mode. One instance reads the settings of the tenant once.
/// </summary>
/// <param name="settings">The tolerance settings.</param>
/// <param name="procurementSettings">The procurement settings.</param>
public sealed class ToleranceResolver(
    IRepository<GoodsReceivingToleranceSetting> settings,
    IRepository<ProcurementSetting> procurementSettings)
{
    private IReadOnlyList<GoodsReceivingToleranceSetting>? _rows;

    /// <summary>
    /// Resolves the tolerance of an order line.
    /// </summary>
    /// <param name="purchaseOrderLineId">The order line.</param>
    /// <param name="itemId">The stock item of the line, if any.</param>
    /// <param name="supplierId">The supplier of the order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tolerance.</returns>
    public Task<EffectiveTolerance> ResolveAsync(Guid purchaseOrderLineId, Guid? itemId, Guid supplierId, CancellationToken cancellationToken) =>
        ResolveCoreAsync(purchaseOrderLineId, itemId, supplierId, cancellationToken);

    /// <summary>
    /// Gets the tenant default as it applies when nothing more specific is set.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tolerance.</returns>
    public Task<EffectiveTolerance> DefaultAsync(CancellationToken cancellationToken) => DefaultCoreAsync(cancellationToken);

    private static EffectiveTolerance From(GoodsReceivingToleranceSetting setting) =>
        new(Round2(setting.OverDeliveryTolerancePct), Round2(setting.UnderDeliveryTolerancePct), setting.EnforcementMode, setting.ScopeType);

    private static decimal Round2(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private async Task<IReadOnlyList<GoodsReceivingToleranceSetting>> RowsAsync(CancellationToken cancellationToken) =>
        _rows ??= await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);

    private async Task<EffectiveTolerance> ResolveCoreAsync(Guid purchaseOrderLineId, Guid? itemId, Guid supplierId, CancellationToken cancellationToken)
    {
        var rows = await RowsAsync(cancellationToken).ConfigureAwait(false);
        (string Scope, Guid? Id)[] candidates =
        [
            (DeliveryToleranceScopes.PurchaseOrderLine, purchaseOrderLineId),
            (DeliveryToleranceScopes.Item, itemId),
            (DeliveryToleranceScopes.Supplier, supplierId),
        ];
        foreach (var (scope, id) in candidates)
        {
            if (id is null)
            {
                continue;
            }

            var found = rows.FirstOrDefault(r => string.Equals(r.ScopeType, scope, StringComparison.Ordinal) && r.ScopeId == id);
            if (found is not null)
            {
                return From(found);
            }
        }

        return await DefaultCoreAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<EffectiveTolerance> DefaultCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await RowsAsync(cancellationToken).ConfigureAwait(false);
        var tenant = rows.FirstOrDefault(r => string.Equals(r.ScopeType, DeliveryToleranceScopes.Tenant, StringComparison.Ordinal));
        if (tenant is not null)
        {
            return From(tenant);
        }

        var procurement = (await procurementSettings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return new EffectiveTolerance(
            Round2(procurement?.OverReceiptTolerancePercent ?? 0m),
            Round2(procurement?.UnderReceiptTolerancePercent ?? 0m),
            EnforcementModes.Warn,
            "procurement_settings");
    }
}
