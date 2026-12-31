// <copyright file="OutboxRelayHealthCheckTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Outbox;
using FatturaFacile.Domain.Outbox;
using FatturaFacile.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Outbox;

/// <summary>The health check tells a relay that stopped, dead letters and an unreadable outbox apart.</summary>
public sealed class OutboxRelayHealthCheckTests
{
    [Fact]
    public async Task Check_ReportsTheRelayAndTheBacklog()
    {
        await using var host = await OutboxTestHost.CreateAsync();
        var state = new OutboxRelayState(host.Clock);

        var started = await CheckAsync(host, state, relayEnabled: true);
        host.Clock.Advance(TimeSpan.FromHours(1));
        var stale = await CheckAsync(host, state, relayEnabled: true);
        var switchedOff = await CheckAsync(host, state, relayEnabled: false);
        _ = await host.SaveEventsAsync(host.Invoice());
        _ = await host.InTenantAsync(host.Tenant, (context, _) =>
            context.OutboxMessages.ExecuteUpdateAsync(set => set.SetProperty(m => m.Status, OutboxMessageStatus.DeadLetter)));
        var deadLettered = await CheckAsync(host, state, relayEnabled: false);

        Assert.Equal(
            (HealthStatus.Healthy, HealthStatus.Degraded, HealthStatus.Healthy, HealthStatus.Degraded),
            (started.Status, stale.Status, switchedOff.Status, deadLettered.Status));
        Assert.Equal(1, Convert.ToInt32(deadLettered.Data["dead_lettered"], System.Globalization.CultureInfo.InvariantCulture));
    }

    [Fact]
    public async Task Check_IsUnhealthyWhenTheOutboxCannotBeRead()
    {
        await using var host = await OutboxTestHost.CreateAsync();
        _ = await host.InTenantAsync(host.Tenant, (context, _) => context.Database.ExecuteSqlRawAsync("DROP TABLE outbox_messages"));

        var result = await CheckAsync(host, new OutboxRelayState(host.Clock), relayEnabled: true);

        Assert.Equal(HealthStatus.Unhealthy, result.Status);
        Assert.NotNull(result.Exception);
    }

    private static Task<HealthCheckResult> CheckAsync(OutboxTestHost host, OutboxRelayState state, bool relayEnabled) =>
        host.InTenantAsync(host.Tenant, (_, services) => new OutboxRelayHealthCheck(
                services.GetRequiredService<IOutboxStore>(),
                state,
                Options.Create(new OutboxOptions { RelayEnabled = relayEnabled }),
                host.Clock)
            .CheckHealthAsync(new HealthCheckContext()));
}
