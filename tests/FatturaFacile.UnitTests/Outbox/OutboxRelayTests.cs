// <copyright file="OutboxRelayTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Outbox;
using FatturaFacile.Domain.Outbox;
using FatturaFacile.Infrastructure.Outbox;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Outbox;

public sealed class OutboxRelayTests : IDisposable
{
    private readonly FakeOutboxStore _store = new();

    private readonly InMemoryEventPublisher _publisher = new();

    private readonly ManualTimeProvider _time = new();

    private readonly OutboxOptions _options = new() { MaxRetries = 1 };

    private readonly ServiceProvider _services;

    public OutboxRelayTests()
    {
        _services = new ServiceCollection()
            .AddSingleton<IOutboxStore>(_store)
            .AddSingleton(Mock.Of<ITenantProvider>())
            .BuildServiceProvider();
    }

    public void Dispose() => _services.Dispose();

    [Fact]
    public async Task Run_DeliversTheEventsOfAnAggregateInOrder()
    {
        var aggregate = Guid.CreateVersion7();
        var second = OutboxSamples.Message(aggregate, sequence: 2);
        var first = OutboxSamples.Message(aggregate, sequence: 1);
        _store.Messages.AddRange([second, first]);
        var relay = Relay(out var state);

        var result = await relay.RunAsync();

        Assert.Equal(new OutboxRelayResult(Dispatched: 2), result);
        Assert.Equal([first.Id, second.Id], _publisher.Published.Select(e => e.EventId));
        Assert.Equal(ManualTimeProvider.Start, state.LastRunAt);
    }

    [Fact]
    public async Task Run_RetriesAPoisonMessageWithBackoffAndThenDeadLettersIt()
    {
        var message = OutboxSamples.Message();
        _store.Messages.Add(message);
        _publisher.OnPublish = (_, _) => throw new AggregateException(new InvalidOperationException("first"), new FormatException("second"));
        var relay = Relay(out _);

        Assert.Equal(new OutboxRelayResult(Failed: 1), await relay.RunAsync());
        Assert.Equal((OutboxMessageStatus.Failed, "InvalidOperationException: first | FormatException: second"), (message.Status, message.LastError));
        Assert.Equal(new OutboxRelayResult(), await relay.RunAsync());

        _time.Now += _options.BaseRetryDelay;
        Assert.Equal(new OutboxRelayResult(DeadLettered: 1), await relay.RunAsync());
        Assert.Equal((OutboxMessageStatus.DeadLetter, 2), (message.Status, message.Attempts));
    }

    [Fact]
    public async Task Run_LeavesAMessageThatAnotherRelayClaimed()
    {
        _store.Messages.Add(OutboxSamples.Message());
        _store.RefuseClaims = true;

        var result = await Relay(out _).RunAsync();

        Assert.Equal(new OutboxRelayResult(), result);
        Assert.Empty(_publisher.Published);
        Assert.Equal(0, _store.Saved);
    }

    [Fact]
    public async Task Run_SurvivesALostLease()
    {
        _store.Messages.Add(OutboxSamples.Message());
        _store.LoseLeases = true;

        var result = await Relay(out _).RunAsync();

        Assert.Equal(1, result.Dispatched);
    }

    [Fact]
    public async Task Run_StopsAfterTheConfiguredPasses()
    {
        var aggregate = Guid.CreateVersion7();
        _store.Messages.AddRange(Enumerable.Range(1, 5).Select(i => OutboxSamples.Message(aggregate, i)));
        _options.MaxPassesPerRun = 2;

        var result = await Relay(out _).RunAsync();

        Assert.Equal(2, result.Dispatched);
    }

    [Fact]
    public async Task Run_LetsACancellationThrough()
    {
        var message = OutboxSamples.Message();
        _store.Messages.Add(message);
        using var cancellation = new CancellationTokenSource();
        _publisher.OnPublish = async (_, token) =>
        {
            await cancellation.CancelAsync();
            token.ThrowIfCancellationRequested();
        };

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Relay(out _).RunAsync(cancellation.Token));

        Assert.Equal(OutboxMessageStatus.Pending, message.Status);
        Assert.Equal(0, _store.Saved);
    }

    [Theory]
    [InlineData(0, 0, true, "Healthy")]
    [InlineData(3, 1, true, "Degraded")]
    [InlineData(0, 0, false, "Healthy")]
    public async Task HealthCheck_DegradesForDeadLetters(int pending, int dead, bool relayEnabled, string expected)
    {
        _store.Backlog = new OutboxBacklog(pending, 0, dead);
        _options.RelayEnabled = relayEnabled;

        var result = await HealthCheck(new OutboxRelayState(_time)).CheckHealthAsync(new HealthCheckContext());

        Assert.Equal(expected, result.Status.ToString());
        Assert.Equal(dead, result.Data["dead_lettered"]);
    }

    [Fact]
    public async Task HealthCheck_DegradesWhenTheRelayStopsRunning()
    {
        var state = new OutboxRelayState(_time);
        Assert.Null(state.LastRunAt);
        _time.Now += TimeSpan.FromHours(1);

        Assert.Equal(HealthStatus.Degraded, (await HealthCheck(state).CheckHealthAsync(new HealthCheckContext())).Status);

        state.RecordRun();
        Assert.Equal(HealthStatus.Healthy, (await HealthCheck(state).CheckHealthAsync(new HealthCheckContext())).Status);
    }

    [Fact]
    public async Task HealthCheck_IsUnhealthyWhenTheOutboxCannotBeRead()
    {
        _store.BacklogFailure = new InvalidOperationException("no table");

        var result = await HealthCheck(new OutboxRelayState(_time)).CheckHealthAsync(new HealthCheckContext());

        Assert.Equal(HealthStatus.Unhealthy, result.Status);
        Assert.Same(_store.BacklogFailure, result.Exception);
    }

    private OutboxRelayHealthCheck HealthCheck(OutboxRelayState state) => new(_store, state, Options.Create(_options), _time);

    private OutboxRelay Relay(out OutboxRelayState state)
    {
        state = new OutboxRelayState(_time);
        return new OutboxRelay(_services.GetRequiredService<IServiceScopeFactory>(), _publisher, Options.Create(_options), state, _time, NullLogger<OutboxRelay>.Instance);
    }
}
