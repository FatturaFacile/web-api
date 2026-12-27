// <copyright file="OpenApiInvoiceInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.OpenApiInvoice;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Infrastructure.OpenApiInvoice;

/// <summary>Registers the clients and the file store of the OpenAPI.com Invoice integration.</summary>
public static class OpenApiInvoiceInfrastructureRegistration
{
    private const long MaxResponseBytes = 26_214_400;
    private const long MaxAttachmentBytes = 26_214_400;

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
        _ = services.AddHttpClient<IOaiAttachmentDownloader, HttpOaiAttachmentDownloader>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(60);
            client.MaxResponseContentBufferSize = MaxAttachmentBytes;
        })
            .RemoveAllLoggers()
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false, ConnectTimeout = TimeSpan.FromSeconds(10) });
        services.TryAddScoped<IOaiAttachmentStore, FileSystemOaiAttachmentStore>();
        return services;
    }
}
