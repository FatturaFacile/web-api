// <copyright file="ICarrierGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// The calls to the APIs of the carriers (the legacy carrier drivers): proving the stored credentials and pricing a parcel. A
/// carrier that cannot be reached, or refuses the credentials, fails with a 502.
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
}
