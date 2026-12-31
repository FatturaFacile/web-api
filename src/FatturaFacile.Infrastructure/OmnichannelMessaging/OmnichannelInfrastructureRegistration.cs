// <copyright file="OmnichannelInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.OmnichannelMessaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Infrastructure.OmnichannelMessaging;

/// <summary>Registers the clients of the messaging providers.</summary>
public static class OmnichannelInfrastructureRegistration
{
    private const long MaxResponseBytes = 1_048_576;

    /// <summary>
    /// Adds the client. Its request logging is removed because a Telegram address carries the bot token, and redirects
    /// are refused so a token never leaves the configured host.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddOmnichannelInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddOptions<OmnichannelOptions>().Bind(configuration.GetSection(OmnichannelOptions.SectionName));
        _ = services.AddHttpClient(HttpOmniProviderProbe.ClientName, client =>
        {
            client.Timeout = TimeSpan.FromSeconds(15);
            client.MaxResponseContentBufferSize = MaxResponseBytes;
        })
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false, UseCookies = false })
            .RemoveAllLoggers();
        _ = services.AddSingleton<IOmniProviderProbe, HttpOmniProviderProbe>();
        _ = services.AddSingleton<IOmniMessageSender, HttpOmniMessageSender>();
        return services;
    }
}
