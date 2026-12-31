// <copyright file="EventPublisher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Outbox;

/// <summary>
/// The default publisher: every <see cref="IDomainEventConsumer"/> of the type (idempotent, each in its own scope), then
/// the MediatR notification, then the registered broker adapters. One failing consumer does not starve the others.
/// </summary>
/// <param name="scopes">The scope factory.</param>
/// <param name="contracts">The contracts this build can read.</param>
public sealed class EventPublisher(IServiceScopeFactory scopes, IEventContractRegistry contracts) : IEventPublisher
{
    /// <inheritdoc/>
    public Task PublishAsync(EventEnvelope envelope, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        return PublishCoreAsync(envelope, cancellationToken);
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Every consumer gets the event; the failures are rethrown together.")]
    private static async Task CaptureAsync(List<Exception> failures, Func<Task> step)
    {
        try
        {
            await step().ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            failures.Add(exception);
        }
    }

    private async Task PublishCoreAsync(EventEnvelope envelope, CancellationToken cancellationToken)
    {
        var failures = new List<Exception>();
        foreach (var name in await ConsumerNamesAsync(envelope.EventType).ConfigureAwait(false))
        {
            await CaptureAsync(failures, () => ConsumeAsync(name, envelope, cancellationToken)).ConfigureAwait(false);
        }

        await CaptureAsync(failures, () => NotifyAsync(envelope, cancellationToken)).ConfigureAwait(false);
        await CaptureAsync(failures, () => ForwardAsync(envelope, cancellationToken)).ConfigureAwait(false);
        if (failures.Count > 0)
        {
            throw new AggregateException($"Event {envelope.EventId} could not be delivered to every consumer.", failures);
        }
    }

    private async Task<List<string>> ConsumerNamesAsync(string eventType)
    {
        var scope = scopes.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            return [.. scope.ServiceProvider.GetServices<IDomainEventConsumer>().Where(c => c.Handles(eventType)).Select(c => c.Name)];
        }
    }

    private async Task ConsumeAsync(string name, EventEnvelope envelope, CancellationToken cancellationToken)
    {
        var scope = scopes.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            var services = scope.ServiceProvider;
            services.GetRequiredService<ITenantProvider>().SetTenant(envelope.TenantId);
            var consumer = services.GetServices<IDomainEventConsumer>().First(c => string.Equals(c.Name, name, StringComparison.Ordinal));
            _ = await services.GetRequiredService<IdempotentEventExecutor>()
                .ExecuteOnceAsync(envelope.EventId, envelope.TenantId, name, token => consumer.ConsumeAsync(envelope, token), cancellationToken)
                .ConfigureAwait(false);
        }
    }

    private async Task NotifyAsync(EventEnvelope envelope, CancellationToken cancellationToken)
    {
        if (contracts.Read(envelope) is not { } domainEvent)
        {
            return;
        }

        var scope = scopes.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            var services = scope.ServiceProvider;
            if (services.GetService<IPublisher>() is { } mediator)
            {
                services.GetRequiredService<ITenantProvider>().SetTenant(envelope.TenantId);
                var notification = Activator.CreateInstance(typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType()), domainEvent)!;
                await mediator.Publish(notification, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private async Task ForwardAsync(EventEnvelope envelope, CancellationToken cancellationToken)
    {
        var scope = scopes.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            foreach (var broker in scope.ServiceProvider.GetServices<IEventBrokerAdapter>())
            {
                await broker.SendAsync(envelope, cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
