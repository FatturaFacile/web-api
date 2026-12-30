// <copyright file="CarrierFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Inventory.Carriers;
using FatturaFacile.Domain.Inventory;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The API host with a scripted carrier gateway, so that no test calls a real carrier.
/// </summary>
public sealed class CarrierFactory : ApiFactory
{
    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services =>
        {
            _ = services.AddScoped<ICarrierGateway, ScriptedCarrierGateway>();
            _ = services.AddScoped<IOutboundHostChecker, EcommerceFactory.AnyHostChecker>();
        });
    }

    /// <summary>
    /// A gateway that answers with one fixed rate, books every parcel with a fixed tracking number and label, and tells one tracking event.
    /// </summary>
    public sealed class ScriptedCarrierGateway : ICarrierGateway
    {
        /// <summary>Later than any booking of the run, so it is the last event of the history; fixed, so a second refresh knows it.</summary>
        private static readonly DateTime LeftTheHub = DateTime.UtcNow.Date.AddDays(1).AddHours(10);

        /// <inheritdoc/>
        public Task TestConnectionAsync(ShippingCarrier carrier, JsonObject credentials, CancellationToken cancellationToken) => Task.CompletedTask;

        /// <inheritdoc/>
        public Task<IReadOnlyList<CarrierRateDto>> QuoteAsync(ShippingCarrier carrier, JsonObject credentials, CarrierRateRequest request, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<CarrierRateDto>>([new CarrierRateDto("EXP", "Express", "12.50", "EUR", 2, null)]);

        /// <inheritdoc/>
        public Task<CarrierBooking> BookAsync(ShippingCarrier carrier, JsonObject credentials, CarrierBookingRequest request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);
            var booking = request.LabelFormat switch
            {
                "zpl" => new CarrierBooking("1Z999AA10123456784", "zpl", "^XA^FDLABEL^FS^XZ", "REF-1"),
                "png" => new CarrierBooking("1Z999AA10123456784", "png", Convert.ToBase64String("PNGDATA"u8), "REF-1"),
                _ => new CarrierBooking("1Z999AA10123456784", "pdf", Convert.ToBase64String("%PDF-1.4 label"u8), "REF-1"),
            };
            return Task.FromResult(booking);
        }

        /// <inheritdoc/>
        public Task<IReadOnlyList<CarrierTrackingEvent>> TrackAsync(ShippingCarrier carrier, JsonObject credentials, Shipment shipment, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<CarrierTrackingEvent>>([new CarrierTrackingEvent("in_transit", LeftTheHub, "Left the hub", "Milano")]);

        /// <inheritdoc/>
        public Task CancelAsync(ShippingCarrier carrier, JsonObject credentials, Shipment shipment, CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
