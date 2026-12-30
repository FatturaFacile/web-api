// <copyright file="OutboxRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Outbox.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.Application.Outbox;

/// <summary>Registers the services of the event platform. Calling it more than once has no further effect.</summary>
public static class OutboxRegistration
{
    /// <summary>Adds the collector, the publisher, the idempotent consumer helper and the relay engine.</summary>
    /// <param name="services">The services.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddOutbox(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.TryAddSingleton(TimeProvider.System);
        services.TryAddScoped<IDomainEventCollector, DomainEventCollector>();
        services.TryAddScoped<ICorrelationIdProvider, ActivityCorrelationIdProvider>();
        services.TryAddScoped<IdempotentEventExecutor>();
        services.TryAddSingleton<IEventContractRegistry>(provider => new EventContractRegistry(EventContracts.All.Concat(provider.GetServices<EventContract>())));
        services.TryAddSingleton<IEventPublisher, EventPublisher>();
        services.TryAddSingleton<OutboxRelayState>();
        services.TryAddSingleton<OutboxRelay>();
        return services;
    }
}
