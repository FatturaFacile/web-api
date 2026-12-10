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
    /// A gateway that answers with one fixed rate.
    /// </summary>
    public sealed class ScriptedCarrierGateway : ICarrierGateway
    {
        /// <inheritdoc/>
        public Task TestConnectionAsync(ShippingCarrier carrier, JsonObject credentials, CancellationToken cancellationToken) => Task.CompletedTask;

        /// <inheritdoc/>
        public Task<IReadOnlyList<CarrierRateDto>> QuoteAsync(ShippingCarrier carrier, JsonObject credentials, CarrierRateRequest request, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<CarrierRateDto>>([new CarrierRateDto("EXP", "Express", "12.50", "EUR", 2, null)]);
    }
}
