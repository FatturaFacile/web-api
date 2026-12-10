// <copyright file="EcommerceFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The API host with a scripted shop driver and a host checker that accepts every host, so no test leaves the machine.
/// </summary>
public sealed class EcommerceFactory : ApiFactory
{
    /// <summary>Gets the scripted shop.</summary>
    public ScriptedShop Shop { get; } = new();

    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services =>
        {
            _ = services.AddSingleton(Shop);
            _ = services.AddScoped<IEcommerceDriverFactory, ScriptedShopDriverFactory>();
            _ = services.AddScoped<IOutboundHostChecker, AnyHostChecker>();
        });
    }

    public sealed class ScriptedShopDriverFactory(ScriptedShop shop) : IEcommerceDriverFactory
    {
        public IEcommerceDriver Create(EcommerceChannelContext context) => new ScriptedShopDriver(shop);
    }

    public sealed class AnyHostChecker : IOutboundHostChecker
    {
        public Task<bool> IsPublicHostAsync(string host, CancellationToken cancellationToken) => Task.FromResult(true);
    }
}
