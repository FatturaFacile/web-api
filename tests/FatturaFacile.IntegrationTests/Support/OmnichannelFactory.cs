// <copyright file="OmnichannelFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Infrastructure.OmnichannelMessaging;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The API with messaging providers that call nothing.</summary>
public sealed class OmnichannelFactory : ApiFactory
{
    /// <summary>Gets the stub.</summary>
    public OmniProviderStub Provider { get; } = new();

    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services => services.AddHttpClient(HttpOmniProviderProbe.ClientName).ConfigurePrimaryHttpMessageHandler(() => Provider));
    }
}
