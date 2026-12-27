// <copyright file="OmnichannelRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Registers the services of omnichannel messaging.</summary>
public static class OmnichannelRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddOmnichannelMessaging(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services
            .AddScoped<OmniAccounts>()
            .AddScoped<OmniTemplates>()
            .AddScoped<OmniDefaultTemplates>()
            .AddScoped<OmniTenantCountry>()
            .AddScoped<OmniConsents>()
            .AddScoped<OmniCompliance>()
            .AddScoped<OmniEntityLabels>()
            .AddScoped<OmniThreads>()
            .AddScoped<OmniOperators>()
            .AddScoped<OmniOutbox>()
            .AddScoped<OmniSendRequests>()
            .AddScoped<OmniContactMatcher>()
            .AddScoped<OmniConversations>()
            .AddScoped<OmniSystemLines>()
            .AddScoped<OmniInbox>()
            .AddScoped<OmniButtonActions>()
            .AddScoped<OmniFallback>()
            .AddScoped<OmniMediaToken>()
            .AddScoped<OmniEntities>()
            .AddScoped<OmniPaymentLinks>()
            .AddScoped<OmniAttachments>();
    }
}
