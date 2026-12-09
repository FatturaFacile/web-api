// <copyright file="ProcurementSettingsService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Settings;

/// <summary>
/// Reads the procurement settings of the active tenant (Laravel "ProcurementSettingsService"): the row is created with the
/// defaults on first use, and the tolerances of a supplier override the tenant ones. Shared by every procurement slice that
/// reads a tolerance (receipts, invoice matching, landed costs).
/// </summary>
/// <param name="settings">The settings.</param>
/// <param name="tenants">The active tenant.</param>
public sealed class ProcurementSettingsService(IRepository<ProcurementSetting> settings, ITenantProvider tenants)
{
    private ProcurementSetting? _added;

    /// <summary>
    /// Gets the settings of the tenant, adding the default row (without saving) when it does not exist.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked settings.</returns>
    public Task<ProcurementSetting> ForTenantAsync(CancellationToken cancellationToken) => ForTenantCoreAsync(cancellationToken);

    /// <summary>
    /// Gets the over-receipt tolerance that applies to a supplier.
    /// </summary>
    /// <param name="supplier">The supplier, or <see langword="null"/> for the tenant figure.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tolerance in percent.</returns>
    public Task<decimal> OverReceiptToleranceAsync(Supplier? supplier, CancellationToken cancellationToken) =>
        OverReceiptToleranceCoreAsync(supplier, cancellationToken);

    /// <summary>
    /// Gets the invoice price tolerance that applies to a supplier.
    /// </summary>
    /// <param name="supplier">The supplier, or <see langword="null"/> for the tenant figures.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tolerance in percent and as an amount.</returns>
    public Task<PriceTolerance> PriceToleranceAsync(Supplier? supplier, CancellationToken cancellationToken) =>
        PriceToleranceCoreAsync(supplier, cancellationToken);

    private async Task<ProcurementSetting> ForTenantCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenants.TenantId;

        // A default row added earlier in this request is not in the database yet: a second one would break the unique index.
        if (_added is not null && _added.TenantId == tenantId)
        {
            return _added;
        }

        var existing = (await settings.ListAsync(s => s.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null)
        {
            // The list is untracked: reload the row so that a change to it is saved.
            return await settings.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false) ?? existing;
        }

        var created = new ProcurementSetting();
        created.AssignTenant(tenantId);
        await settings.AddAsync(created, cancellationToken).ConfigureAwait(false);
        _added = created;
        return created;
    }

    private async Task<decimal> OverReceiptToleranceCoreAsync(Supplier? supplier, CancellationToken cancellationToken)
    {
        if (supplier?.OverReceiptTolerancePercent is { } own)
        {
            return ProcurementDecimal.Round(own);
        }

        var tenant = await ForTenantCoreAsync(cancellationToken).ConfigureAwait(false);
        return ProcurementDecimal.Round(tenant.OverReceiptTolerancePercent);
    }

    private async Task<PriceTolerance> PriceToleranceCoreAsync(Supplier? supplier, CancellationToken cancellationToken)
    {
        var tenant = await ForTenantCoreAsync(cancellationToken).ConfigureAwait(false);
        return new PriceTolerance(
            ProcurementDecimal.Round(supplier?.PriceTolerancePercent ?? tenant.PriceTolerancePercent),
            ProcurementDecimal.Round(tenant.PriceToleranceAmount));
    }
}
