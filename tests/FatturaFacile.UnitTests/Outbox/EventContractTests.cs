// <copyright file="EventContractTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.Outbox.Contracts;
using FatturaFacile.Domain.Outbox;
using FatturaFacile.Infrastructure.Persistence.Seeding;

namespace FatturaFacile.UnitTests.Outbox;

public sealed class EventContractTests
{
    [Fact]
    public void Validators_AcceptTheSamples()
    {
        Assert.True(new InvoiceIssuedValidator().Validate(OutboxSamples.Invoice()).IsValid);
        Assert.True(new StockBelowMinimumValidator().Validate(OutboxSamples.Stock()).IsValid);
        Assert.True(new CrmLeadCreatedValidator().Validate(OutboxSamples.Lead()).IsValid);
        Assert.True(new CrmLeadCreatedValidator().Validate(OutboxSamples.Lead() with { ContactEmail = null }).IsValid);
    }

    [Theory]
    [InlineData("CH")]
    [InlineData("chf")]
    [InlineData(null)]
    public void InvoiceValidator_RejectsABadCurrency(string? currency) =>
        Assert.False(new InvoiceIssuedValidator().Validate(OutboxSamples.Invoice() with { Currency = currency! }).IsValid);

    [Fact]
    public void Validators_RejectMissingData()
    {
        Assert.False(new InvoiceIssuedValidator().Validate(OutboxSamples.Invoice() with { CustomerId = Guid.Empty }).IsValid);
        Assert.False(new StockBelowMinimumValidator().Validate(OutboxSamples.Stock() with { QuantityOnHand = 5m }).IsValid);
        Assert.False(new StockBelowMinimumValidator().Validate(OutboxSamples.Stock() with { WarehouseId = Guid.Empty }).IsValid);
        Assert.False(new CrmLeadCreatedValidator().Validate(OutboxSamples.Lead() with { Source = "fax" }).IsValid);
        Assert.False(new CrmLeadCreatedValidator().Validate(OutboxSamples.Lead() with { ContactEmail = "nobody" }).IsValid);
    }

    [Fact]
    public void EveryContractHasASchemaThatMatchesItsPayload()
    {
        var schemas = EventSchemaDocument.ReadEmbedded().ToDictionary(s => (s.EventType, s.Version));
        IDomainEvent[] samples = [OutboxSamples.Invoice(), OutboxSamples.Stock(), OutboxSamples.Lead()];

        Assert.Equal(EventContracts.All.Count, schemas.Count);
        foreach (var sample in samples)
        {
            var schema = schemas[(sample.EventType, sample.Version)];
            using var document = JsonDocument.Parse(schema.Json);
            using var payload = JsonDocument.Parse(EventSerialization.Serialize(sample));
            var declared = document.RootElement.GetProperty("properties").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal);
            var sent = payload.RootElement.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal);

            Assert.Equal(declared, sent);
            Assert.All(document.RootElement.GetProperty("required").EnumerateArray(), r => Assert.True(payload.RootElement.TryGetProperty(r.GetString()!, out _)));
        }
    }

    [Fact]
    public void Registry_ReadsKnownVersionsAndIgnoresUnknownMembers()
    {
        var registry = new EventContractRegistry(EventContracts.All);
        var sent = OutboxSamples.Invoice();
        var payload = EventSerialization.Serialize(sent)[..^1] + ",\"added_later\":true}";

        var read = registry.Read(Envelope(InvoiceIssued.Name, 1, payload));

        Assert.Equal(sent, read);
        Assert.Null(registry.Read(Envelope(InvoiceIssued.Name, 2, payload)));
        Assert.Equal(EventContracts.All.Count, registry.Contracts.Count);
    }

    [Fact]
    public void Registry_RefusesABindingGivenTwice() =>
        Assert.Throws<ArgumentException>(() => new EventContractRegistry(EventContracts.All.Concat(EventContracts.All)));

    [Fact]
    public void Envelope_CarriesTheMetadataOfTheStoredMessage()
    {
        var message = OutboxSamples.Message();
        message.CorrelationId = "abc";

        var envelope = EventEnvelope.From(message);

        Assert.Equal(
            (message.Id, message.AggregateId, message.TenantId!.Value, message.EventType, 1, "abc"),
            (envelope.EventId, envelope.AggregateId, envelope.TenantId, envelope.EventType, envelope.Version, envelope.CorrelationId));
        Assert.Equal(TimeSpan.Zero, envelope.OccurredAt.Offset);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("[]")]
    [InlineData("{}")]
    [InlineData("{\"x-event-type\":\"a.b\",\"x-event-version\":0}")]
    public void SchemaDocument_NeedsATypeAndAPositiveVersion(string json) =>
        Assert.Throws<FormatException>(() => EventSchemaDocument.Parse(json));

    [Fact]
    public void SchemaIdentifiers_AreStableUuidV7Values()
    {
        var id = EventSchemaSeeder.DeterministicId(InvoiceIssued.Name, 1);

        Assert.Equal(id, EventSchemaSeeder.DeterministicId(InvoiceIssued.Name, 1));
        Assert.NotEqual(id, EventSchemaSeeder.DeterministicId(InvoiceIssued.Name, 2));
        Assert.Equal(7, id.Version);
    }

    private static EventEnvelope Envelope(string type, int version, string payload) =>
        new(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), type, version, DateTimeOffset.UtcNow, null, payload);
}
