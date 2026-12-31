// <copyright file="DomainEventTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.Outbox.Contracts;
using FatturaFacile.Domain.Outbox;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Outbox;

public sealed class DomainEventTests
{
    [Fact]
    public void NewEvent_HasAUuidV7IdentifierAndAUtcTimestamp()
    {
        var domainEvent = OutboxSamples.Invoice();

        Assert.Equal(7, domainEvent.EventId.Version);
        Assert.Equal(TimeSpan.Zero, domainEvent.OccurredAt.Offset);
        Assert.Equal((InvoiceIssued.Name, 1), (domainEvent.EventType, domainEvent.Version));
        Assert.Empty(DomainEventInvariants.FindViolations(domainEvent));
    }

    [Fact]
    public void Invariants_NameEveryBrokenMember()
    {
        var domainEvent = OutboxSamples.Invoice() with
        {
            EventId = Guid.NewGuid(),
            AggregateId = Guid.Empty,
            TenantId = Guid.Empty,
            OccurredAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.FromHours(1)),
        };

        Assert.Equal(["EventId", "AggregateId", "TenantId", "OccurredAt"], DomainEventInvariants.FindViolations(domainEvent));
    }

    [Theory]
    [InlineData("", 1)]
    [InlineData("a.b.c", 0)]
    public void Invariants_RejectAnEmptyTypeAndANonPositiveVersion(string type, int version) =>
        Assert.Single(DomainEventInvariants.FindViolations(new Unbound(type, version)));

    [Fact]
    public void Invariants_RejectATooLongTypeAndADefaultTimestamp()
    {
        var domainEvent = new Unbound(new string('a', DomainEventInvariants.MaxEventTypeLength + 1), 1) { OccurredAt = default };

        Assert.Equal(["OccurredAt", "EventType"], DomainEventInvariants.FindViolations(domainEvent));
    }

    [Fact]
    public void Collector_KeepsValidEventsInOrderAndDiscardsFromAPoint()
    {
        var collector = Collector();
        var first = OutboxSamples.Invoice();
        collector.Collect(first);
        collector.Collect(OutboxSamples.Stock());

        collector.DiscardSince(1);
        collector.DiscardSince(5);

        Assert.Same(first, Assert.Single(collector.Pending));
        Assert.Throws<ArgumentOutOfRangeException>(() => collector.DiscardSince(-1));
    }

    [Fact]
    public void Collector_RefusesABrokenInvariant()
    {
        var collector = Collector();

        var error = Assert.Throws<OutboxProblemException>(() => collector.Collect(OutboxSamples.Invoice() with { TenantId = Guid.Empty }));

        Assert.Equal((422, OutboxErrors.InvalidEventKey), (error.Status, error.Code));
        Assert.Empty(collector.Pending);
    }

    [Fact]
    public void Collector_RunsTheValidatorOfThePayloadContract()
    {
        var collector = Collector();

        var error = Assert.Throws<OutboxProblemException>(() => collector.Collect(OutboxSamples.Invoice() with { Currency = "chf", InvoiceNumber = string.Empty }));

        Assert.Contains("Currency", error.Message, StringComparison.Ordinal);
        Assert.Contains("InvoiceNumber", error.Message, StringComparison.Ordinal);
        Assert.Empty(collector.Pending);
    }

    [Fact]
    public void Collector_AcceptsAContractWithoutValidator()
    {
        var collector = new DomainEventCollector(new ServiceCollection().BuildServiceProvider());

        collector.Collect(OutboxSamples.Lead());

        Assert.Single(collector.Pending);
    }

    private static DomainEventCollector Collector() => new(new ServiceCollection()
        .AddSingleton<IValidator<InvoiceIssued>, InvoiceIssuedValidator>()
        .AddSingleton<IValidator<StockBelowMinimum>, StockBelowMinimumValidator>()
        .BuildServiceProvider());

    private sealed record Unbound(string Type, int Contract) : IDomainEvent
    {
        public Guid EventId { get; init; } = Guid.CreateVersion7();

        public Guid AggregateId { get; init; } = Guid.CreateVersion7();

        public Guid TenantId { get; init; } = Guid.CreateVersion7();

        public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;

        public string EventType => Type;

        public int Version => Contract;
    }
}
