// <copyright file="NetworkFiscalApiFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalPrinters;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The API with the network transport and a fake printer.</summary>
public sealed class NetworkFiscalApiFactory : ApiFactory
{
    /// <summary>Gets the fake printer.</summary>
    public FakeFiscalConnection Printer { get; } = new();

    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        _ = builder.UseSetting("FiscalPrinters:Transport", "network");
        _ = builder.ConfigureTestServices(services => services.AddSingleton<IFiscalDeviceConnection>(Printer));
    }
}
