// <copyright file="OpenApiInvoiceInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.OpenApiInvoice;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Infrastructure.OpenApiInvoice;

/// <summary>Registers the client of the OpenAPI.com Invoice API.</summary>
public static class OpenApiInvoiceInfrastructureRegistration
{
    private const long MaxResponseBytes = 5_242_880;

    /// <summary>
    /// Adds the typed client. Its built-in request logging is removed because the addresses carry fiscal identifiers,
    /// and redirects are refused so the token never leaves the configured host.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddOpenApiInvoiceInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<OpenApiInvoiceOptions>().Bind(configuration.GetSection(OpenApiInvoiceOptions.SectionName));
        _ = services.AddHttpClient<IOpenApiInvoiceTransport, HttpOpenApiInvoiceTransport>(client =>
        {
            client.Timeout = Timeout.InfiniteTimeSpan;
            client.MaxResponseContentBufferSize = MaxResponseBytes;
        })
            .RemoveAllLoggers()
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false, ConnectTimeout = TimeSpan.FromSeconds(10) });
        return services;
    }
}
