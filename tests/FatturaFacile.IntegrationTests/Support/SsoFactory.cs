// <copyright file="SsoFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Saml;
using FatturaFacile.Application.Iam.Sso;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The API with the identity provider clients replaced by stand-ins.
/// </summary>
public sealed class SsoFactory : ApiFactory
{
    public StubOidcTokenClient Tokens { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services =>
        {
            _ = services.AddSingleton<IOidcDiscoveryClient, StubOidcDiscoveryClient>();
            _ = services.AddSingleton<IOidcTokenClient>(Tokens);
            _ = services.AddSingleton<ISamlMetadataClient, StubSamlMetadataClient>();
        });
    }
}
