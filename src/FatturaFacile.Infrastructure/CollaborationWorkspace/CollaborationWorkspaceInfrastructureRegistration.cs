// <copyright file="CollaborationWorkspaceInfrastructureRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollaborationWorkspace;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Infrastructure.CollaborationWorkspace;

/// <summary>Registers the provider clients of the collaboration workspace.</summary>
public static class CollaborationWorkspaceInfrastructureRegistration
{
    private const long MaxResponseBytes = 1_048_576;

    /// <summary>
    /// Adds the clients and the state store. Request logging is removed and redirects are refused, so a code, secret or token
    /// never leaves the configured hosts.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddCollaborationWorkspaceInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        _ = services.AddMemoryCache();
        _ = services.AddOptions<CollaborationWorkspaceOptions>().Bind(configuration.GetSection(CollaborationWorkspaceOptions.SectionName));
        _ = services.AddHttpClient(WorkspaceProviderHttp.ClientName, client =>
        {
            client.Timeout = TimeSpan.FromSeconds(15);
            client.MaxResponseContentBufferSize = MaxResponseBytes;
        })
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false, UseCookies = false })
            .RemoveAllLoggers();
        _ = services.AddSingleton<IWorkspaceOAuthStateStore, MemoryWorkspaceOAuthStateStore>();
        _ = services.AddScoped<WorkspaceProviderHttp>();
        _ = services.AddScoped<IWorkspaceOAuthGateway, WorkspaceOAuthGateway>();
        _ = services.AddScoped<IWorkspaceChatGateway, WorkspaceChatGateway>();
        _ = services.AddScoped<ICalendarGateway, CalendarGateway>();
        _ = services.AddScoped<IChatMessenger, ChatMessenger>();
        _ = services.AddScoped<IWorkspaceWebhookSecurity, WorkspaceWebhookSecurity>();
        return services;
    }
}
