// <copyright file="CommunicationRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Communication;

/// <summary>Registers the services of communication.</summary>
public static class CommunicationRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddCommunication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services
            .AddScoped<CommunicationTemplates>()
            .AddScoped<CommunicationChannelSettings>()
            .AddScoped<CommunicationPlaceholders>()
            .AddScoped<CommunicationPreviews>()
            .AddScoped<CommunicationDispatcher>()
            .AddScoped<ContactPreferences>()
            .AddScoped<CampaignLists>()
            .AddScoped<CampaignAudience>()
            .AddScoped<CampaignListMessages>()
            .AddScoped<CommunicationCampaigns>()
            .AddScoped<CampaignRunner>()
            .AddScoped<CommunicationConversations>();
    }
}
