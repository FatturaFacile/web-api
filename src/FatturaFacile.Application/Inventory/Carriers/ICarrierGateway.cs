// <copyright file="ICarrierGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// The calls to the APIs of the carriers (the legacy carrier drivers): proving the stored credentials, pricing, booking, tracking and
/// cancelling a parcel. A carrier that cannot be reached, or refuses the credentials, fails with a 502. The "local" driver has no API and
/// never reaches the gateway.
/// </summary>
public interface ICarrierGateway
{
    /// <summary>
    /// Proves that the stored credentials of a carrier are accepted (a login with the carrier).
    /// </summary>
    /// <param name="carrier">The carrier.</param>
    /// <param name="credentials">Its stored settings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the carrier accepted the login.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.UpstreamFailureException">The carrier cannot be reached or refused the login.</exception>
    public Task TestConnectionAsync(ShippingCarrier carrier, JsonObject credentials, CancellationToken cancellationToken);

    /// <summary>
    /// Prices a parcel with a carrier that has a rating API.
    /// </summary>
    /// <param name="carrier">The carrier.</param>
    /// <param name="credentials">Its stored settings.</param>
    /// <param name="request">The parcel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The services the carrier offers.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.UpstreamFailureException">The carrier cannot be reached or refused the request.</exception>
    public Task<IReadOnlyList<CarrierRateDto>> QuoteAsync(ShippingCarrier carrier, JsonObject credentials, CarrierRateRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Books a parcel with a carrier.
    /// </summary>
    /// <param name="carrier">The carrier.</param>
    /// <param name="credentials">Its stored settings.</param>
    /// <param name="request">The parcel and the label asked for.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracking number and the label.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.UpstreamFailureException">The carrier cannot be reached or refused the booking.</exception>
    public Task<CarrierBooking> BookAsync(ShippingCarrier carrier, JsonObject credentials, CarrierBookingRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Asks a carrier for the news on a parcel.
    /// </summary>
    /// <param name="carrier">The carrier.</param>
    /// <param name="credentials">Its stored settings.</param>
    /// <param name="shipment">The shipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracking events the carrier knows.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.UpstreamFailureException">The carrier cannot be reached.</exception>
    public Task<IReadOnlyList<CarrierTrackingEvent>> TrackAsync(ShippingCarrier carrier, JsonObject credentials, Shipment shipment, CancellationToken cancellationToken);

    /// <summary>
    /// Voids a parcel with a carrier whose API allows it.
    /// </summary>
    /// <param name="carrier">The carrier.</param>
    /// <param name="credentials">Its stored settings.</param>
    /// <param name="shipment">The shipment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the carrier voided the parcel.</returns>
    /// <exception cref="FatturaFacile.Application.Exceptions.UpstreamFailureException">The carrier cannot be reached or refused the cancellation.</exception>
    public Task CancelAsync(ShippingCarrier carrier, JsonObject credentials, Shipment shipment, CancellationToken cancellationToken);
}
