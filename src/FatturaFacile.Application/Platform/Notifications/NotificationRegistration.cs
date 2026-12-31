// <copyright file="NotificationRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Registers the services of the notification centre.</summary>
public static class NotificationRegistration
{
    /// <summary>Adds the services.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection, for chaining.</returns>
    public static IServiceCollection AddPlatformNotifications(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddOptions<TelegramBotOptions>();
        return services
            .AddScoped<NotificationUser>()
            .AddScoped<UserNotificationInbox>()
            .AddScoped<NotificationMarker>()
            .AddScoped<NotificationPreferenceMatrix>()
            .AddScoped<NotificationSettingStore>()
            .AddScoped<NotificationEmailRenderer>()
            .AddScoped<NotificationChannelSender>()
            .AddScoped<NotificationWebhookSender>()
            .AddScoped<NotificationDispatcher>()
            .AddScoped<NotificationDeliveryFlusher>()
            .AddScoped<NotificationOpenTracker>()
            .AddScoped<NotificationThresholdEvaluator>()
            .AddScoped<NotificationWorkFinder>();
    }
}
