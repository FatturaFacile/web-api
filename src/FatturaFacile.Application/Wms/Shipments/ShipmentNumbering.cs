// <copyright file="ShipmentNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Numbers shipments and tracking codes of the tenant. Unique indexes refuse a concurrent duplicate.
/// </summary>
/// <param name="shipments">The shipments.</param>
/// <param name="clock">The clock.</param>
public sealed class ShipmentNumbering(IRepository<WmsShipment> shipments, IDateTimeProvider clock)
{
    /// <summary>Gets the next shipment number.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public async Task<string> NextNumberAsync(CancellationToken cancellationToken)
    {
        var serial = await shipments.CountAsync(cancellationToken: cancellationToken).ConfigureAwait(false) + 1;
        return $"SHP-{clock.UtcNow.Year.ToString(CultureInfo.InvariantCulture)}-{serial.ToString("D6", CultureInfo.InvariantCulture)}";
    }

    /// <summary>Gets the next tracking number.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public async Task<string> NextTrackingAsync(CancellationToken cancellationToken)
    {
        var serial = await shipments.CountAsync(s => s.TrackingNumber != null, cancellationToken).ConfigureAwait(false) + 1;
        return clock.UtcNow.ToString("yyMMdd", CultureInfo.InvariantCulture) + serial.ToString("D8", CultureInfo.InvariantCulture);
    }
}
