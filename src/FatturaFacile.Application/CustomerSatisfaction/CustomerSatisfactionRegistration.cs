// <copyright file="CustomerSatisfactionRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Dependency injection registration for the customer satisfaction services.
/// </summary>
public static class CustomerSatisfactionRegistration
{
    /// <summary>Adds the customer satisfaction services to the container.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddCustomerSatisfaction(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddOptions<CustomerSatisfactionOptions>();
        _ = services.AddScoped<SurveyViews>();
        _ = services.AddScoped<SurveyScheduler>();
        _ = services.AddScoped<SurveyMessageComposer>();
        _ = services.AddScoped<SurveyPublicAccess>();
        _ = services.AddScoped<DetractorFollowUp>();
        _ = services.AddScoped<DetractorRecovery>();
        _ = services.AddScoped<SurveyAnswerViews>();
        _ = services.AddScoped<SurveyPrivacyEraser>();
        return services;
    }
}
