// <copyright file="InProcessArubaGatewayInvoicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Infrastructure.Aruba;

namespace FatturaFacile.UnitTests.Infrastructure;

/// <summary>The invoices, the notifications and the simulator hooks of the in-process Aruba service.</summary>
public sealed class InProcessArubaGatewayInvoicesTests
{
    private static readonly DateTimeOffset Start = new(2026, 3, 1, 8, 0, 0, TimeSpan.Zero);
    private readonly InProcessArubaGateway _gateway = new(new FixedTimeProvider(Start));

    /// <summary>An uploaded invoice gets an identifier, is listed as issued, keeps its file and starts as sent.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Upload_RegistersTheIssuedInvoice()
    {
        var receipt = await _gateway.UploadInvoiceAsync(new ArubaUploadRequest("IT01_00001.xml.p7m", "<a/>"u8.ToArray()), CancellationToken.None);
        var state = await _gateway.GetInvoiceStateAsync(receipt.ArubaId, "out", CancellationToken.None);
        var page = await _gateway.FindInvoicesAsync(Search("out"), CancellationToken.None);
        var file = await _gateway.GetInvoiceFileAsync(receipt.ArubaId, "out", "xml", CancellationToken.None);

        Assert.Equal("SIM-OUT-000001", receipt.ArubaId);
        Assert.Equal("IT01_00001.xml.p7m", receipt.Filename);
        Assert.Equal("sent", state!.Status);
        Assert.Equal("SIM-SDI-000001", state.SdiId);
        var listed = Assert.Single(page.Content);
        Assert.True(listed.IsSigned);
        Assert.Equal(Start.UtcDateTime, listed.CreatedAt);
        Assert.Equal("<a/>"u8.ToArray(), file);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _gateway.UploadInvoiceAsync(null!, CancellationToken.None));
    }

    /// <summary>The search filters by direction, dates, parties, state and document, and pages its result.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Find_FiltersAndPages()
    {
        var first = _gateway.PublishReceivedInvoice(Invoice("A-1", "11111111111", "ABC"));
        var second = _gateway.PublishReceivedInvoice(Invoice("A-2", "22222222222", "DEF"));
        _ = await _gateway.UploadInvoiceAsync(new ArubaUploadRequest("out.xml", "<o/>"u8.ToArray()), CancellationToken.None);
        var day = new DateOnly(2026, 3, 1);

        var received = await _gateway.FindInvoicesAsync(Search("in"), CancellationToken.None);
        var paged = await _gateway.FindInvoicesAsync(Search("in") with { Size = 1, Page = 2 }, CancellationToken.None);
        var bySender = await _gateway.FindInvoicesAsync(Search("in") with { SenderVatCode = "11111111111" }, CancellationToken.None);
        var bySenderFiscal = await _gateway.FindInvoicesAsync(Search("in") with { SenderFiscalCode = "abc" }, CancellationToken.None);
        var byReceiver = await _gateway.FindInvoicesAsync(Search("in") with { ReceiverVatCode = "99999999999", ReceiverFiscalCode = "RCV" }, CancellationToken.None);
        var byStatus = await _gateway.FindInvoicesAsync(Search("in") with { Status = "sent", DocumentType = "FPR12" }, CancellationToken.None);
        var tooEarly = await _gateway.FindInvoicesAsync(Search("in") with { CreationEndDate = day.AddDays(-1) }, CancellationToken.None);
        var tooLate = await _gateway.FindInvoicesAsync(Search("in") with { CreationStartDate = day.AddDays(1) }, CancellationToken.None);
        var modified = await _gateway.FindInvoicesAsync(Search("in") with { ModifiedStartDate = day, ModifiedEndDate = day }, CancellationToken.None);
        var notModified = await _gateway.FindInvoicesAsync(Search("in") with { ModifiedStartDate = day.AddDays(1) }, CancellationToken.None);
        var issued = await _gateway.FindInvoicesAsync(Search("out"), CancellationToken.None);

        Assert.Equal([second.Id, first.Id], received.Content.Select(i => i.Id).OrderDescending(StringComparer.Ordinal));
        Assert.Equal(2, received.TotalElements);
        Assert.Equal(10, received.Size);
        Assert.Equal(1, received.TotalPages);
        var secondPage = Assert.Single(paged.Content);
        Assert.Equal(2, paged.Page);
        Assert.Equal(2, paged.TotalPages);
        Assert.Equal(received.Content[1].Id, secondPage.Id);
        Assert.Equal([first.Id], bySender.Content.Select(i => i.Id));
        Assert.Equal([first.Id], bySenderFiscal.Content.Select(i => i.Id));
        Assert.Equal(2, byReceiver.TotalElements);
        Assert.Empty(byStatus.Content);
        Assert.Empty(tooEarly.Content);
        Assert.Empty(tooLate.Content);
        Assert.Equal(2, modified.TotalElements);
        Assert.Empty(notModified.Content);
        Assert.Single(issued.Content);
        await Assert.ThrowsAsync<ArgumentNullException>(() => _gateway.FindInvoicesAsync(null!, CancellationToken.None));
    }

    /// <summary>A received invoice is published with its file and a state, which can be scripted; an unknown invoice has none.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PublishReceivedInvoice_KeepsTheFileAndTheState()
    {
        var invoice = _gateway.PublishReceivedInvoice(Invoice("A-1", "11111111111", "ABC"));
        var file = await _gateway.GetInvoiceFileAsync(invoice.Id, "in", "xml", CancellationToken.None);
        var state = (await _gateway.GetInvoiceStateAsync(invoice.Id, "in", CancellationToken.None))!;
        _gateway.SetInvoiceState("in", invoice.Id, state with { Status = "accepted" });

        Assert.Equal("SIM-IN-000001", invoice.Id);
        Assert.False(invoice.IsSigned);
        Assert.Equal("<xml/>"u8.ToArray(), file);
        Assert.Equal("received", state.Status);
        Assert.Equal("accepted", (await _gateway.GetInvoiceStateAsync(invoice.Id, "in", CancellationToken.None))!.Status);
        Assert.Null(await _gateway.GetInvoiceStateAsync("unknown", "in", CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => _gateway.PublishReceivedInvoice(null!));
        Assert.Throws<ArgumentNullException>(() => _gateway.SetInvoiceState("in", "x", null!));
    }

    /// <summary>A published notification is listed oldest first, replaced when published again and followed by the state of the invoice.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PublishNotification_IsListedAndMovesTheState()
    {
        var receipt = await _gateway.UploadInvoiceAsync(new ArubaUploadRequest("out.xml", "<o/>"u8.ToArray()), CancellationToken.None);
        var later = Notification("B_NE_001.xml", "NE", "EC02", new DateTime(2026, 3, 3, 0, 0, 0, DateTimeKind.Utc));
        var earlier = Notification("A_RC_001.xml", "RC", null, new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Utc));
        var metadata = Notification("C_MT_001.xml", "MT", null, new DateTime(2026, 3, 4, 0, 0, 0, DateTimeKind.Utc));

        _gateway.PublishNotification("out", receipt.ArubaId, earlier);
        _gateway.PublishNotification("out", receipt.ArubaId, earlier with { Result = "again" });
        var afterEarlier = await _gateway.GetInvoiceStateAsync(receipt.ArubaId, "out", CancellationToken.None);
        _gateway.PublishNotification("out", receipt.ArubaId, later);
        _gateway.PublishNotification("out", receipt.ArubaId, metadata);
        _gateway.PublishNotification("out", "unknown", earlier with { Filename = "X_RC_001.xml" });
        var listed = await _gateway.ListNotificationsAsync(receipt.ArubaId, "out", CancellationToken.None);
        var found = await _gateway.GetNotificationAsync("out", "A_RC_001.xml", CancellationToken.None);
        var page = await _gateway.FindInvoicesAsync(Search("out"), CancellationToken.None);

        Assert.Equal(["A_RC_001.xml", "B_NE_001.xml", "C_MT_001.xml"], listed.Select(n => n.Filename));
        Assert.Equal("again", found!.Result);
        Assert.Equal("delivered", afterEarlier!.Status);
        Assert.Equal("refused", (await _gateway.GetInvoiceStateAsync(receipt.ArubaId, "out", CancellationToken.None))!.Status);
        Assert.Equal("refused", Assert.Single(page.Content).Status);
        Assert.Empty(await _gateway.ListNotificationsAsync("none", "out", CancellationToken.None));
        Assert.Null(await _gateway.GetNotificationAsync("out", "missing.xml", CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => _gateway.PublishNotification(null!, "x", earlier));
        Assert.Throws<ArgumentNullException>(() => _gateway.PublishNotification("out", null!, earlier));
        Assert.Throws<ArgumentNullException>(() => _gateway.PublishNotification("out", "x", null!));
    }

    /// <summary>An outage makes the new calls fail as an upstream failure.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Outage_FailsTheInvoiceCalls()
    {
        _gateway.Outage = "down";

        await Assert.ThrowsAsync<UpstreamFailureException>(() => _gateway.FindInvoicesAsync(Search("in"), CancellationToken.None));
        await Assert.ThrowsAsync<UpstreamFailureException>(() => _gateway.GetInvoiceStateAsync("x", "in", CancellationToken.None));
        await Assert.ThrowsAsync<UpstreamFailureException>(() => _gateway.ListNotificationsAsync("x", "in", CancellationToken.None));
        await Assert.ThrowsAsync<UpstreamFailureException>(() => _gateway.GetNotificationAsync("in", "x", CancellationToken.None));
        await Assert.ThrowsAsync<UpstreamFailureException>(() => _gateway.UploadInvoiceAsync(new ArubaUploadRequest("x.xml", new byte[] { 1 }), CancellationToken.None));
    }

    private static ArubaInvoiceSearch Search(string direction) =>
        new(direction, CreationStartDate: null, CreationEndDate: null, Page: null, Size: null, SenderCountry: null, SenderVatCode: null, SenderFiscalCode: null, ReceiverCountry: null, ReceiverVatCode: null, ReceiverFiscalCode: null, Status: null, DocumentType: null, ModifiedStartDate: null, ModifiedEndDate: null);

    private static ArubaSimulatedInvoice Invoice(string number, string senderVat, string senderFiscal) =>
        new(
            $"IT{senderVat}_{number}.xml",
            "SDI-" + number,
            "<xml/>"u8.ToArray(),
            new ArubaPartyDto("Supplier", senderVat, senderFiscal),
            new ArubaPartyDto("Buyer", "99999999999", "RCV"),
            number,
            new DateOnly(2026, 3, 1),
            122m);

    private static ArubaNotificationFile Notification(string filename, string type, string? outcome, DateTime at) =>
        new(filename, type, "out.xml", "SDI-1", Result: null, outcome, at, "<n/>");

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
