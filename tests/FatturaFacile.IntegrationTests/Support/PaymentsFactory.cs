// <copyright file="PaymentsFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Infrastructure.Integrations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The API with a Stripe that calls nothing.</summary>
public sealed class PaymentsFactory : ApiFactory
{
    /// <summary>Gets the stub.</summary>
    public StripeStub Stripe { get; } = new();

    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services => services.AddHttpClient(StripePaymentLinkGateway.ClientName).ConfigurePrimaryHttpMessageHandler(() => Stripe));
    }
}
