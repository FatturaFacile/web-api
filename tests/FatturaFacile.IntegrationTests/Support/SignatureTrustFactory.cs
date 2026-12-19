// <copyright file="SignatureTrustFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ElectronicSignature;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>A signature host whose trusted lists come from a fake publisher the test controls.</summary>
public sealed class SignatureTrustFactory : SignatureFactory
{
    /// <summary>Gets the publisher of the trusted lists.</summary>
    public FakeTrustListFetcher Lists { get; } = new();

    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services => services.AddSingleton<ITrustListFetcher>(Lists));
    }
}
