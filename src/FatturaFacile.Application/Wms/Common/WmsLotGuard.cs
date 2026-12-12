// <copyright file="WmsLotGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Wms.Common;

/// <summary>
/// Refuses the relocation of a restricted lot (Laravel "ComplianceStatusGuard"): a quarantined, blocked, expired or recalled lot
/// may only be moved into a quarantine or scrap area.
/// </summary>
/// <param name="lots">The lots.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="clock">The clock.</param>
public sealed class WmsLotGuard(IRepository<StockLot> lots, BinLocator locator, IDateTimeProvider clock)
{
    private static readonly string[] QuarantineAreas = ["quarantine", "scrap_expired"];

    /// <summary>Checks that a lot may be moved into a bin.</summary>
    /// <param name="lotId">The lot moved, if any.</param>
    /// <param name="destination">The destination bin.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The lot is restricted.</exception>
    public Task EnsureMovableAsync(Guid? lotId, WarehouseBin destination, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(destination);
        return EnsureMovableCoreAsync(lotId, destination, cancellationToken);
    }

    /// <summary>Refuses to ship a quarantined or restricted lot.</summary>
    /// <param name="lotId">The lot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The lot is restricted.</exception>
    public async Task EnsureIssuableAsync(Guid? lotId, CancellationToken cancellationToken)
    {
        if (lotId is not { } id || await lots.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is not { } lot)
        {
            return;
        }

        var status = lot.EffectiveComplianceStatus(DateOnly.FromDateTime(clock.UtcNow));
        if (lot.IsQuarantined || StockLot.RestrictedStatuses.Contains(status, StringComparer.Ordinal))
        {
            throw InventoryErrors.RestrictedLot(lot.LotNumber, status);
        }
    }

    private async Task EnsureMovableCoreAsync(Guid? lotId, WarehouseBin destination, CancellationToken cancellationToken)
    {
        if (lotId is not { } id || await lots.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is not { } lot)
        {
            return;
        }

        var status = lot.EffectiveComplianceStatus(DateOnly.FromDateTime(clock.UtcNow));
        if (!lot.IsQuarantined && !StockLot.RestrictedStatuses.Contains(status, StringComparer.Ordinal))
        {
            return;
        }

        var located = await locator.LocateAsync([destination.Id], cancellationToken).ConfigureAwait(false);
        var zoneType = located.TryGetValue(destination.Id, out var location) ? location.ZoneType : null;
        if (!QuarantineAreas.Contains(zoneType, StringComparer.Ordinal) && !QuarantineAreas.Contains(destination.BinType, StringComparer.Ordinal))
        {
            throw InventoryErrors.RestrictedLot(lot.LotNumber, status);
        }
    }
}
