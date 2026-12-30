// <copyright file="CommunicationInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Communication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Infrastructure.Communication;

/// <summary>Registers the drivers of communication.</summary>
public static class CommunicationInfrastructureRegistration
{
    private const long MaxResponseBytes = 1_048_576;

    /// <summary>
    /// Adds the transport. Its request logging is removed because a Telegram address carries the bot token, and redirects
    /// are refused so a token never leaves the configured host.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddCommunicationInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<CommunicationOptions>().Bind(configuration.GetSection(CommunicationOptions.SectionName));
        _ = services.AddHttpClient(CommunicationTransport.ClientName, client =>
        {
            client.Timeout = TimeSpan.FromSeconds(15);
            client.MaxResponseContentBufferSize = MaxResponseBytes;
        })
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false, UseCookies = false })
            .RemoveAllLoggers();
        _ = services.AddScoped<ICommunicationTransport, CommunicationTransport>();
        return services;
    }
}
