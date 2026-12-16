// <copyright file="VlmFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Vlm;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The API host with a scripted vertical lift gateway, so that every answer of the hardware can be chosen by the test.
/// </summary>
public sealed class VlmFactory : ApiFactory
{
    /// <summary>Gets the scripted gateway shared by every request of the host.</summary>
    public ScriptedVlmGateway Gateway { get; } = new();

    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services => services.AddSingleton<IVlmGateway>(Gateway));
    }
}
