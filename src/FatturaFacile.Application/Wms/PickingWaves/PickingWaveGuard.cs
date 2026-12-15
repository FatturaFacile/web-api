// <copyright file="PickingWaveGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>The rules shared by the steps of a picking wave.</summary>
/// <param name="waves">The waves.</param>
/// <param name="waveOrders">The orders of the waves.</param>
/// <param name="lines">The stops.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenants">The active company.</param>
public sealed class PickingWaveGuard(
    IRepository<PickingWave> waves,
    IRepository<PickingWaveOrder> waveOrders,
    IRepository<PickingTaskLine> lines,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenants)
{
    /// <summary>Checks the status of a wave.</summary>
    /// <param name="wave">The wave.</param>
    /// <param name="allowed">The statuses the step is possible in.</param>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The status does not allow the step.</exception>
    public static void Require(PickingWave wave, params IReadOnlyList<string> allowed)
    {
        ArgumentNullException.ThrowIfNull(wave);
        ArgumentNullException.ThrowIfNull(allowed);
        if (!allowed.Contains(wave.Status, StringComparer.Ordinal))
        {
            throw WmsErrors.PickingWaveInvalidTransition(wave.Status);
        }
    }

    /// <summary>Loads a wave.</summary>
    /// <param name="waveId">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored wave.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The wave does not exist.</exception>
    public async Task<PickingWave> LoadAsync(Guid waveId, CancellationToken cancellationToken) =>
        await waves.GetByIdAsync(waveId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.PickingWaveNotFound();

    /// <summary>Refuses a change after goods were touched.</summary>
    /// <param name="waveId">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">Goods were picked.</exception>
    public async Task EnsureNothingPickedAsync(Guid waveId, CancellationToken cancellationToken)
    {
        var touched = WmsPickingItemStatuses.Touched.ToList();
        if (await lines.AnyAsync(l => l.PickingWaveId == waveId && touched.Contains(l.Status), cancellationToken).ConfigureAwait(false))
        {
            throw WmsErrors.PickingWaveWorkStarted();
        }
    }

    /// <summary>Checks that an operator is an active member of the company.</summary>
    /// <param name="userId">The operator.</param>
    /// <param name="field">The field of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The operator is not an active member.</exception>
    public async Task EnsureMemberAsync(Guid userId, string field, CancellationToken cancellationToken)
    {
        var tenantId = tenants.TenantId;
        if (!await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false))
        {
            throw WmsErrors.PickingWaveNotAMember(field);
        }
    }

    /// <summary>Refuses orders that another active wave holds.</summary>
    /// <param name="salesOrderIds">The orders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task EnsureFreeAsync(IReadOnlyCollection<Guid> salesOrderIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(salesOrderIds);
        return EnsureFreeCoreAsync(salesOrderIds, cancellationToken);
    }

    private async Task EnsureFreeCoreAsync(IReadOnlyCollection<Guid> salesOrderIds, CancellationToken cancellationToken)
    {
        var ids = salesOrderIds.ToList();
        var rows = ids.Count == 0 ? [] : await waveOrders.ListAsync(o => ids.Contains(o.SalesOrderId), cancellationToken).ConfigureAwait(false);
        var waveIds = rows.Select(o => o.PickingWaveId).Distinct().ToList();
        var statuses = WmsPickingWaveStatuses.Active.ToList();
        var active = waveIds.Count == 0 ? [] : await waves.ListAsync(w => waveIds.Contains(w.Id) && statuses.Contains(w.Status), cancellationToken).ConfigureAwait(false);
        if (active.Count > 0)
        {
            throw WmsErrors.PickingWaveOrdersInActiveWave(string.Join(", ", active.Select(w => w.WaveNumber).Order(StringComparer.Ordinal)));
        }
    }
}
