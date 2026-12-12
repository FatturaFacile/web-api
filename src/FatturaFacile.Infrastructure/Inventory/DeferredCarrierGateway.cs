// <copyright file="DeferredCarrierGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Inventory.Carriers;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Infrastructure.Inventory;

/// <summary>
/// Placeholder gateway used until the HTTP drivers of the carriers (DPD Switzerland, Swiss Post, DHL Express, UPS, FedEx, BRT, GLS, SDA)
/// are ported: no carrier can be reached, so a connection test, a rate request, a booking, a tracking refresh or a cancellation fails with
/// a 502. The "local" driver does not use the gateway.
/// </summary>
public sealed class DeferredCarrierGateway : ICarrierGateway
{
    /// <inheritdoc/>
    public Task TestConnectionAsync(ShippingCarrier carrier, JsonObject credentials, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(carrier);
        return Task.FromException(InventoryErrors.CarrierDown(carrier.Code));
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<CarrierRateDto>> QuoteAsync(ShippingCarrier carrier, JsonObject credentials, CarrierRateRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(carrier);
        return Task.FromException<IReadOnlyList<CarrierRateDto>>(InventoryErrors.CarrierDown(carrier.Code));
    }

    /// <inheritdoc/>
    public Task<CarrierBooking> BookAsync(ShippingCarrier carrier, JsonObject credentials, CarrierBookingRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(carrier);
        return Task.FromException<CarrierBooking>(InventoryErrors.CarrierDown(carrier.Code));
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<CarrierTrackingEvent>> TrackAsync(ShippingCarrier carrier, JsonObject credentials, Shipment shipment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(carrier);
        return Task.FromException<IReadOnlyList<CarrierTrackingEvent>>(InventoryErrors.CarrierDown(carrier.Code));
    }

    /// <inheritdoc/>
    public Task CancelAsync(ShippingCarrier carrier, JsonObject credentials, Shipment shipment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(carrier);
        return Task.FromException(InventoryErrors.CarrierDown(carrier.Code));
    }
}
