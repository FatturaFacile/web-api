// <copyright file="CarrierServiceReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// Presents carrier services with the summary of their carrier.
/// </summary>
/// <param name="carriers">The shipping carriers.</param>
public sealed class CarrierServiceReader(IRepository<ShippingCarrier> carriers)
{
    /// <summary>Presents the services.</summary>
    /// <param name="services">The services.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The services, in the same order.</returns>
    public Task<IReadOnlyList<CarrierServiceDto>> PresentAsync(IReadOnlyList<CarrierService> services, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(services);
        return PresentCoreAsync(services, cancellationToken);
    }

    private async Task<IReadOnlyList<CarrierServiceDto>> PresentCoreAsync(IReadOnlyList<CarrierService> services, CancellationToken cancellationToken)
    {
        var ids = services.Select(s => s.ShippingCarrierId).Distinct().ToList();
        var rows = ids.Count == 0
            ? []
            : await carriers.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        var byId = rows.ToDictionary(c => c.Id, c => new WmsRefDto(c.Id, c.Code, c.Name));
        return
        [
            .. services.Select(s => new CarrierServiceDto(
                s.Id,
                s.ShippingCarrierId,
                s.Code,
                s.Name,
                s.CutoffTime?.ToString("HH:mm", CultureInfo.InvariantCulture),
                s.VolumetricDivisor,
                s.MaxWeightKg,
                s.TransitDays,
                s.TrackingUrlTemplate,
                s.Currency,
                s.RateCard,
                s.IsActive,
                byId.GetValueOrDefault(s.ShippingCarrierId),
                s.CreatedAt)),
        ];
    }
}
