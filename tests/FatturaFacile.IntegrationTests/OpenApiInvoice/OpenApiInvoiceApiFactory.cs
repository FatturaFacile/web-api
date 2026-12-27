// <copyright file="OpenApiInvoiceApiFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Infrastructure.OpenApiInvoice;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.OpenApiInvoice;

/// <summary>The API with the provider replaced by <see cref="FakeOpenApiProvider"/>.</summary>
public sealed class OpenApiInvoiceApiFactory : ApiFactory
{
    /// <summary>Gets the fake provider.</summary>
    public FakeOpenApiProvider Provider { get; } = new();

    /// <inheritdoc/>
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["OpenApiInvoice:SandboxBaseUrl"] = "https://openapi.invalid";
        settings["OpenApiInvoice:ProductionBaseUrl"] = "https://openapi-live.invalid";
        settings["OpenApiInvoice:RetryBaseMilliseconds"] = "0";
        settings["OpenApiInvoice:Worker:Enabled"] = "false";
    }

    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services =>
            services.AddHttpClient<IOpenApiInvoiceTransport, HttpOpenApiInvoiceTransport>().ConfigurePrimaryHttpMessageHandler(() => Provider));
    }
}
