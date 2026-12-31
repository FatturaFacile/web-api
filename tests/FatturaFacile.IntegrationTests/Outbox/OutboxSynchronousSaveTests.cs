// <copyright file="OutboxSynchronousSaveTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Outbox;

/// <summary>The synchronous save writes the collected events as the asynchronous one does.</summary>
public sealed class OutboxSynchronousSaveTests
{
    [Fact]
    public async Task SaveChanges_WritesTheEventsInOrderWithABoundedCorrelationId()
    {
        var correlation = new string('c', 1000);
        await using var host = await OutboxTestHost.CreateAsync(services =>
            _ = services.AddSingleton<ICorrelationIdProvider>(new FixedCorrelationId(correlation)));
        var aggregate = Guid.CreateVersion7();
        var first = host.Invoice(aggregate);
        var second = host.Invoice(aggregate);

        _ = await host.InTenantAsync(host.Tenant, (context, services) =>
        {
            var collector = services.GetRequiredService<IDomainEventCollector>();
            collector.Collect(first);
            collector.Collect(second);

            // Nothing is pending after the first save: the second one writes no event.
            return Task.FromResult(SaveNow(context) + SaveNow(context));
        });

        var messages = await host.MessagesAsync();
        Assert.Equal([first.EventId, second.EventId], messages.Select(m => m.Id));
        Assert.All(messages, m => Assert.StartsWith(m.CorrelationId, correlation, StringComparison.Ordinal));
        Assert.All(messages, m => Assert.True(m.CorrelationId!.Length < correlation.Length));
    }

    /// <summary>Saves synchronously: that is the path under test.</summary>
    /// <param name="context">The context to save.</param>
    /// <returns>The number of rows saved.</returns>
    private static int SaveNow(DbContext context) => context.SaveChanges();

    private sealed class FixedCorrelationId(string value) : ICorrelationIdProvider
    {
        public string? CorrelationId => value;
    }
}
