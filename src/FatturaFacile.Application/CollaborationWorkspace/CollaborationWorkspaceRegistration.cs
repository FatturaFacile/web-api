// <copyright file="CollaborationWorkspaceRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Registers the services of the collaboration workspace.</summary>
public static class CollaborationWorkspaceRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddCollaborationWorkspace(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services
            .AddScoped<WorkspaceAuthorizeUrls>()
            .AddScoped<WorkspaceCaller>()
            .AddScoped<WorkspaceTokenVault>()
            .AddScoped<WorkspaceIntegrations>()
            .AddScoped<WorkspaceStates>()
            .AddScoped<WorkspaceIdentityLinker>()
            .AddScoped<WorkspaceConnector>()
            .AddScoped<CalendarTokens>()
            .AddScoped<ErpCalendarItems>()
            .AddScoped<CalendarSyncEngine>()
            .AddScoped<CalendarBindings>()
            .AddScoped<ApprovalCards>()
            .AddScoped<ChatActors>()
            .AddScoped<ChatConversations>();
    }
}
