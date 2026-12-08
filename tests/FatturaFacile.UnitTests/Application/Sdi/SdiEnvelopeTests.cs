// <copyright file="SdiEnvelopeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sdi;

public sealed class SdiEnvelopeTests
{
    private static readonly DateTime Now = new(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc);

    private readonly InMemoryRepository<FpaDocument> _documents = new();
    private readonly InMemoryRepository<SdiReceiptNotification> _notifications = new();
    private readonly InMemorySdiFileStore _files = new();
    private readonly Mock<IDateTimeProvider> _clock = new();

    public SdiEnvelopeTests()
    {
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
    }

    [Theory]
    [InlineData(SdiNotificationTypes.Rc, null, FpaStatuses.Delivered)]
    [InlineData(SdiNotificationTypes.Mc, null, FpaStatuses.Undelivered)]
    [InlineData(SdiNotificationTypes.Ne, "EC01", FpaStatuses.PaAccepted)]
    [InlineData(SdiNotificationTypes.Ne, "EC02", FpaStatuses.PaRejected)]
    [InlineData(SdiNotificationTypes.Dt, null, FpaStatuses.DeadlinePassed)]
    [InlineData(SdiNotificationTypes.At, null, FpaStatuses.TransmittedAttested)]
    [InlineData(SdiNotificationTypes.Ns, null, FpaStatuses.Rejected)]
    public async Task Process_MovesTheEnvelopeAccordingToTheReceipt(string type, string? outcome, string expected)
    {
        var document = Transmitted();
        var xml = $"<R><MessageId>m</MessageId><Esito>{outcome}</Esito></R>";
        var processor = new SdiNotificationProcessor(_notifications, _files, _clock.Object);

        await processor.ProcessAsync(document, type, xml, CancellationToken.None);
        await processor.ProcessAsync(document, type, xml, CancellationToken.None);

        Assert.Equal(expected, document.Status);
        Assert.Single(_notifications.Items);
        Assert.Single(_files.Files);
    }

    [Fact]
    public async Task RejectedRule_AcceptsOnlyARejectedEnvelopeInsideTheWindow()
    {
        var document = Transmitted();
        await _documents.AddAsync(document);

        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => RejectedEnvelopeRule.LoadAsync(_documents, document.Id, Now, CancellationToken.None));
        document.Reject(Now, Now.AddDays(5), "[]");
        var loaded = await RejectedEnvelopeRule.LoadAsync(_documents, document.Id, Now.AddDays(5), CancellationToken.None);
        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => RejectedEnvelopeRule.LoadAsync(_documents, document.Id, Now.AddDays(6), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => RejectedEnvelopeRule.LoadAsync(_documents, Guid.CreateVersion7(), Now, CancellationToken.None));

        Assert.Same(document, loaded);
    }

    [Theory]
    [InlineData("../../etc/pass wd.xml", "pass_wd.xml")]
    [InlineData("<FatturaElettronica>", "_FatturaElettronica_")]
    public async Task RecordInbound_KeepsOnlyASafeFileName(string uploaded, string expected)
    {
        var invoice = new PassiveInvoice(Guid.CreateVersion7(), "FT-1", new DateOnly(2026, 3, 1));
        var recorder = new FpaEnvelopeRecorder(_documents, _files, _clock.Object);

        await recorder.RecordInboundAsync(invoice, uploaded, "<FatturaElettronica versione=\"FPA12\"/>", CancellationToken.None);

        var document = Assert.Single(_documents.Items);
        Assert.Equal(expected, document.FileName);
        Assert.Equal("FPA12", document.FormatTransmission);
        Assert.Equal(FpaStatuses.InboundProcessed, document.Status);
        Assert.Single(_files.Files);
    }

    [Fact]
    public async Task RecordInbound_NamesAnUnnamedFileAfterItsContent()
    {
        var invoice = new PassiveInvoice(Guid.CreateVersion7(), "FT-1", new DateOnly(2026, 3, 1));

        await new FpaEnvelopeRecorder(_documents, _files, _clock.Object).RecordInboundAsync(invoice, null, "not xml", CancellationToken.None);

        var document = Assert.Single(_documents.Items);
        Assert.StartsWith("inbound_", document.FileName, StringComparison.Ordinal);
        Assert.Equal("FPR12", document.FormatTransmission);
    }

    private static FpaDocument Transmitted()
    {
        var document = new FpaDocument(FpaDirections.Outbound, "FPR12", "TD01");
        document.Record(FpaStatuses.Transmitted, null);
        return document;
    }
}
