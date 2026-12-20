// <copyright file="ArubaInvoiceServicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Xml.Linq;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The services behind the invoice routes of the Aruba module, and their validators, with a mocked gateway and stores.</summary>
public sealed class ArubaInvoiceServicesTests
{
    private static readonly DateTime Now = new(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc);
    private readonly Mock<IArubaGateway> _gateway = new(MockBehavior.Strict);
    private readonly Mock<IArubaFileStore> _store = new(MockBehavior.Strict);
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Mock<IRepository<ArubaNotification>> _notifications = new();

    /// <summary>Initializes a new instance of the <see cref="ArubaInvoiceServicesTests"/> class.</summary>
    public ArubaInvoiceServicesTests()
    {
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _tenants.SetupGet(t => t.TenantId).Returns(Guid.NewGuid());
        _store.Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
    }

    /// <summary>Each type of notification leads to its state, and the others to none.</summary>
    /// <param name="type">The type.</param>
    /// <param name="outcome">The outcome code.</param>
    /// <param name="expected">The state, or <see langword="null"/>.</param>
    [Theory]
    [InlineData("NS", null, "rejected")]
    [InlineData("RC", null, "delivered")]
    [InlineData("MC", null, "not_delivered")]
    [InlineData("AT", null, "undeliverable_address")]
    [InlineData("DT", null, "deadline_expired")]
    [InlineData("NE", "EC01", "accepted")]
    [InlineData("NE", "EC02", "refused")]
    [InlineData("NE", null, null)]
    [InlineData("MT", null, null)]
    [InlineData("??", null, null)]
    public void NotificationTypes_MapToTheStateOfTheInvoice(string type, string? outcome, string? expected)
    {
        Assert.Equal(expected, ArubaNotificationTypes.StatusFor(type, outcome));
        Assert.Contains("MT", ArubaNotificationTypes.All);
        Assert.DoesNotContain("MT", ArubaNotificationTypes.Simulable);
        Assert.Equal(6, ArubaNotificationTypes.Simulable.Count);
    }

    /// <summary>A simulated notification is named after the invoice, carries its outcome and a document that can be read.</summary>
    [Fact]
    public void SimulatedNotification_IsBuiltFromTheInvoice()
    {
        var invoice = new ArubaTransmission { Filename = "IT01_00001.xml.p7m", SdiId = "SDI-1" };
        var plain = new ArubaTransmission { Filename = "IT01_00002.xml", SdiId = null };

        var outcome = ArubaSimulatedNotifications.Build(invoice, "NE", 2, Now);
        var delivery = ArubaSimulatedNotifications.Build(plain, "RC", 1, Now);
        var other = ArubaSimulatedNotifications.Build(plain, "AT", 1, Now);

        Assert.Equal("IT01_00001_NE_002.xml", outcome.Filename);
        Assert.Equal("EC01", outcome.OutcomeCode);
        Assert.Equal("accepted", outcome.Result);
        Assert.Equal("SDI-1", outcome.SdiId);
        Assert.Equal("IT01_00001.xml.p7m", outcome.InvoiceFilename);
        Assert.Equal("NE", XDocument.Parse(outcome.Xml!).Root!.Attribute("tipo")!.Value);
        Assert.Null(delivery.OutcomeCode);
        Assert.Equal("delivered", delivery.Result);
        Assert.Equal("undeliverable_address", other.Result);
        Assert.Equal("not_delivered", ArubaSimulatedNotifications.Build(plain, "MC", 1, Now).Result);
        Assert.Equal("rejected", ArubaSimulatedNotifications.Build(plain, "NS", 1, Now).Result);
        Assert.Equal("deadline_expired", ArubaSimulatedNotifications.Build(plain, "DT", 1, Now).Result);
        Assert.Throws<ArgumentNullException>(() => ArubaSimulatedNotifications.Build(null!, "RC", 1, Now));
        Assert.Throws<ArgumentNullException>(() => ArubaSimulatedNotifications.Build(plain, null!, 1, Now));
    }

    /// <summary>The simulated invoice is a FatturaPA document addressed to the party given, with or without VAT number and fiscal code.</summary>
    [Fact]
    public void SimulatedInvoice_IsAddressedToTheParty()
    {
        var both = XDocument.Parse(ArubaSimulatedInvoiceXml.Build("IT", "01234567890", "RSSMRA80A01H501U", "SIM-1", new DateOnly(2026, 3, 1)));
        var none = XDocument.Parse(ArubaSimulatedInvoiceXml.Build("IT", receiverVatCode: null, receiverFiscalCode: null, "SIM-2", new DateOnly(2026, 3, 1)));

        var recipient = both.Descendants("CessionarioCommittente").Single();
        Assert.Equal("01234567890", recipient.Descendants("IdCodice").Single().Value);
        Assert.Equal("RSSMRA80A01H501U", recipient.Descendants("CodiceFiscale").Single().Value);
        Assert.Equal("SIM-1", both.Descendants("Numero").Single().Value);
        Assert.Equal("122.00", both.Descendants("ImportoTotaleDocumento").Single().Value);
        Assert.Equal(122m, ArubaSimulatedInvoiceXml.Total);
        Assert.Empty(none.Descendants("CessionarioCommittente").Single().Descendants("IdCodice"));
        Assert.Empty(none.Descendants("CessionarioCommittente").Single().Descendants("CodiceFiscale"));
        Assert.Throws<ArgumentNullException>(() => ArubaSimulatedInvoiceXml.Build(null!, null, null, "N", new DateOnly(2026, 3, 1)));
        Assert.Throws<ArgumentNullException>(() => ArubaSimulatedInvoiceXml.Build("IT", null, null, null!, new DateOnly(2026, 3, 1)));
    }

    /// <summary>The ZIP archive and the proof of preservation come from the stored copy first and from Aruba when they are available there.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DocumentReader_ReadsTheZipAndTheProof()
    {
        _store.Setup(s => s.ReadAsync("stored.zip", It.IsAny<CancellationToken>())).ReturnsAsync([1]);
        _store.Setup(s => s.ReadAsync("stored.pdf", It.IsAny<CancellationToken>())).ReturnsAsync([2]);
        _gateway.Setup(g => g.GetInvoiceFileAsync("A1", "out", "zip", It.IsAny<CancellationToken>())).ReturnsAsync([3]);
        _gateway.Setup(g => g.GetInvoiceFileAsync("A1", "out", "pdd", It.IsAny<CancellationToken>())).ReturnsAsync([4]);
        var reader = new ArubaDocumentReader(new ArubaFileStorage(_store.Object, _tenants.Object), _gateway.Object);
        var fetched = new ArubaTransmission { Direction = "out", ArubaId = "A1", PddAvailable = true };

        Assert.Equal(new byte[] { 1 }, await reader.ZipAsync(new ArubaTransmission { ZipPath = "stored.zip" }, CancellationToken.None));
        Assert.Equal(new byte[] { 2 }, await reader.PddAsync(new ArubaTransmission { PddPath = "stored.pdf" }, CancellationToken.None));
        Assert.Equal(new byte[] { 3 }, await reader.ZipAsync(fetched, CancellationToken.None));
        Assert.Equal(new byte[] { 4 }, await reader.PddAsync(fetched, CancellationToken.None));
        Assert.EndsWith($"{fetched.Id:N}.zip", fetched.ZipPath, StringComparison.Ordinal);
        Assert.EndsWith($"{fetched.Id:N}.pdf", fetched.PddPath, StringComparison.Ordinal);
        Assert.Null(await reader.PddAsync(new ArubaTransmission { ArubaId = "A1" }, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => reader.ZipAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => reader.PddAsync(null!, CancellationToken.None));
    }

    /// <summary>New notifications are stored once, move the state of an issued invoice and give the SDI identifier to an invoice without one.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Recorder_StoresTheNewNotifications()
    {
        var invoice = new ArubaTransmission { Direction = "out", Status = "sent", SdiId = null };
        var stored = new ArubaNotification { Filename = "A_RC_001.xml" };
        var added = new List<ArubaNotification>();
        _notifications.Setup(r => r.ListAsync(It.IsAny<Expression<Func<ArubaNotification, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync([stored]);
        _notifications.Setup(r => r.AddAsync(It.IsAny<ArubaNotification>(), It.IsAny<CancellationToken>())).Callback<ArubaNotification, CancellationToken>((n, _) => added.Add(n)).Returns(Task.CompletedTask);
        var recorder = new ArubaNotificationRecorder(_notifications.Object, _clock.Object);
        ArubaNotificationFile[] files =
        [
            new("B_NE_001.xml", "NE", "f.xml", "SDI-5", "accepted", "EC01", Now.AddDays(1), "<ne/>"),
            new("A_RC_001.xml", "RC", "f.xml", "SDI-5", "delivered", OutcomeCode: null, Now, "<rc/>"),
            new("C_MT_001.xml", "MT", "f.xml", SdiId: null, Result: null, OutcomeCode: null, Now.AddDays(2), Xml: null),
        ];

        var count = await recorder.RecordAsync(invoice, files, CancellationToken.None);

        Assert.Equal(2, count);
        Assert.Equal(["B_NE_001.xml", "C_MT_001.xml"], added.Select(n => n.Filename));
        Assert.Equal("accepted", invoice.Status);
        Assert.Equal("SDI-5", invoice.SdiId);
        Assert.Equal(Now, invoice.LastSyncedAt);
        await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.RecordAsync(null!, files, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.RecordAsync(invoice, null!, CancellationToken.None));
    }

    /// <summary>A received invoice keeps its state and its SDI identifier when a notification arrives.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Recorder_LeavesAReceivedInvoiceAlone()
    {
        var invoice = new ArubaTransmission { Direction = "in", Status = "received", SdiId = "SDI-1" };
        _notifications.Setup(r => r.ListAsync(It.IsAny<Expression<Func<ArubaNotification, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
        _notifications.Setup(r => r.AddAsync(It.IsAny<ArubaNotification>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var recorder = new ArubaNotificationRecorder(_notifications.Object, _clock.Object);

        _ = await recorder.RecordAsync(invoice, [new ArubaNotificationFile("A_NS_001.xml", "NS", null, "SDI-9", null, null, Now, null)], CancellationToken.None);

        Assert.Equal("received", invoice.Status);
        Assert.Equal("SDI-1", invoice.SdiId);
    }

    /// <summary>A refresh copies the state of Aruba; a final state is kept against one that is not final, and an unknown invoice is left alone.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Refresher_CopiesTheState()
    {
        var state = new ArubaInvoiceState("sent", 7, "Sent", "SDI-3", PddAvailable: true, [new ArubaAsyncError("E", "Bad")], Now);
        _gateway.Setup(g => g.GetInvoiceStateAsync("A1", "out", It.IsAny<CancellationToken>())).ReturnsAsync(state);
        _gateway.Setup(g => g.GetInvoiceStateAsync("A2", "out", It.IsAny<CancellationToken>())).ReturnsAsync(state with { SdiId = null, Status = "accepted" });
        _gateway.Setup(g => g.GetInvoiceStateAsync("A3", "out", It.IsAny<CancellationToken>())).ReturnsAsync((ArubaInvoiceState?)null);
        var refresher = new ArubaTransmissionRefresher(_gateway.Object, _clock.Object);
        var processing = new ArubaTransmission { Direction = "out", ArubaId = "A1", Status = "processing" };
        var settled = new ArubaTransmission { Direction = "out", ArubaId = "A1", Status = "refused" };
        var keepsIdentifier = new ArubaTransmission { Direction = "out", ArubaId = "A2", Status = "sent", SdiId = "OLD" };
        var unknown = new ArubaTransmission { Direction = "out", ArubaId = "A3", Status = "sent" };
        var detached = new ArubaTransmission { Direction = "out", Status = "sent" };

        await refresher.RefreshAsync(processing, CancellationToken.None);
        await refresher.RefreshAsync(settled, CancellationToken.None);
        await refresher.RefreshAsync(keepsIdentifier, CancellationToken.None);
        await refresher.RefreshAsync(unknown, CancellationToken.None);
        await refresher.RefreshAsync(detached, CancellationToken.None);

        Assert.Equal("sent", processing.Status);
        Assert.Equal(7, processing.StatusCode);
        Assert.Equal("SDI-3", processing.SdiId);
        Assert.True(processing.PddAvailable);
        Assert.Single(processing.AsyncErrors);
        Assert.Equal(Now, processing.LastSyncedAt);
        Assert.Equal("refused", settled.Status);
        Assert.Equal("accepted", keepsIdentifier.Status);
        Assert.Equal("OLD", keepsIdentifier.SdiId);
        Assert.Null(unknown.LastSyncedAt);
        Assert.Null(detached.LastSyncedAt);
        await Assert.ThrowsAsync<ArgumentNullException>(() => refresher.RefreshAsync(null!, CancellationToken.None));
    }

    /// <summary>The search of the invoices Aruba keeps needs a window of creation, and bounds its other filters.</summary>
    [Fact]
    public void FindRemote_ChecksTheFilters()
    {
        var validator = new FindArubaRemoteInvoicesQueryValidator();
        var valid = Search() with { CreationStartDate = new DateOnly(2026, 3, 1), CreationEndDate = new DateOnly(2026, 3, 1), Page = 1, Size = 100, SenderCountry = "IT" };
        var wrong = Search() with
        {
            CreationStartDate = new DateOnly(2026, 3, 2),
            CreationEndDate = new DateOnly(2026, 3, 1),
            Page = 0,
            Size = 101,
            SenderCountry = "ITA",
            ReceiverCountry = "I",
            SenderVatCode = new string('1', 31),
            SenderFiscalCode = new string('1', 31),
            ReceiverVatCode = new string('1', 31),
            ReceiverFiscalCode = new string('1', 31),
            Status = new string('s', 31),
            DocumentType = new string('d', 11),
        };

        Assert.True(validator.Validate(new FindArubaRemoteInvoicesQuery(valid)).IsValid);
        Assert.Equal(["creation_start_date", "creation_end_date"], validator.Validate(new FindArubaRemoteInvoicesQuery(Search())).Errors.Select(e => e.PropertyName));
        Assert.Equal(
            ["creation_end_date", "page", "size", "sender_country", "receiver_country", "sender_vatcode", "sender_fiscalcode", "receiver_vatcode", "receiver_fiscalcode", "status", "document_type"],
            validator.Validate(new FindArubaRemoteInvoicesQuery(wrong)).Errors.Select(e => e.PropertyName));
        Assert.Equal("size", Assert.Single(validator.Validate(new FindArubaRemoteInvoicesQuery(valid with { Size = 0 })).Errors).PropertyName);
    }

    /// <summary>The list of the notifications bounds its filters.</summary>
    [Fact]
    public void ListNotifications_ChecksTheFilters()
    {
        var validator = new ListArubaNotificationsQueryValidator();

        Assert.True(validator.Validate(new ListArubaNotificationsQuery(new GridRequest(), "in", "RC", "text", WithXml: false)).IsValid);
        Assert.True(validator.Validate(new ListArubaNotificationsQuery(new GridRequest(), null, "MT", null, WithXml: true)).IsValid);
        Assert.Equal(
            ["direction", "type", "search", "per_page"],
            validator.Validate(new ListArubaNotificationsQuery(new GridRequest { PerPage = 101 }, "up", "XX", new string('a', 101), WithXml: false)).Errors.Select(e => e.PropertyName));
        Assert.Equal("per_page", Assert.Single(validator.Validate(new ListArubaNotificationsQuery(new GridRequest { PerPage = 0 }, null, null, null, WithXml: false)).Errors).PropertyName);
    }

    /// <summary>A simulated notification needs an invoice and a type the simulator can produce.</summary>
    [Fact]
    public void SimulateNotification_ChecksTheBody()
    {
        var validator = new SimulateArubaNotificationCommandValidator();

        Assert.True(validator.Validate(new SimulateArubaNotificationCommand(Guid.NewGuid(), "RC")).IsValid);
        Assert.Equal(["transmission_id", "notification_type"], validator.Validate(new SimulateArubaNotificationCommand(null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal("notification_type", Assert.Single(validator.Validate(new SimulateArubaNotificationCommand(Guid.NewGuid(), "MT")).Errors).PropertyName);
    }

    /// <summary>A simulated received invoice bounds the receiver it is addressed to.</summary>
    [Fact]
    public void SimulateReceivedInvoice_ChecksTheReceiver()
    {
        var validator = new SimulateArubaReceivedInvoiceCommandValidator();

        Assert.True(validator.Validate(new SimulateArubaReceivedInvoiceCommand(null, null, null)).IsValid);
        Assert.True(validator.Validate(new SimulateArubaReceivedInvoiceCommand("IT", "01234567890", "RSSMRA80A01H501U")).IsValid);
        Assert.Equal(
            ["country_receiver", "country_receiver", "vatcode_receiver", "fiscalcode_receiver"],
            validator.Validate(new SimulateArubaReceivedInvoiceCommand("1", new string('1', 21), new string('A', 21))).Errors.Select(e => e.PropertyName));
        Assert.Equal("country_receiver", Assert.Single(validator.Validate(new SimulateArubaReceivedInvoiceCommand("I1", null, null)).Errors).PropertyName);
    }

    /// <summary>The handlers of the invoice routes refuse a missing request.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Handlers_RefuseAMissingRequest()
    {
        var finder = new ArubaTransmissionFinder(Mock.Of<IRepository<ArubaTransmission>>());
        var presenter = new ArubaTransmissionPresenter(Mock.Of<AutoMapper.IMapper>(), _notifications.Object, Mock.Of<IRepository<ArubaEsitoCommittente>>());
        var storage = new ArubaFileStorage(_store.Object, _tenants.Object);

        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetArubaTransmissionQueryHandler(finder, presenter).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new FindArubaRemoteInvoicesQueryHandler(_gateway.Object).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListArubaTransmissionNotificationsQueryHandler(finder, _notifications.Object, presenter).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetArubaNotificationQueryHandler(_notifications.Object, presenter).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetArubaNotificationRemoteQueryHandler(_notifications.Object, _gateway.Object, Mock.Of<IUnitOfWork>()).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new GetArubaTransmissionFileQueryHandler(finder, Mock.Of<IRepository<ArubaTransmission>>(), new ArubaDocumentReader(storage, _gateway.Object), Mock.Of<IUnitOfWork>()).Handle(null!, CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => presenter.PresentNotification(null!, withXml: true));
        await Assert.ThrowsAsync<ArgumentNullException>(() => presenter.PresentDetailAsync(null!, withXml: true, CancellationToken.None));
    }

    private static ArubaInvoiceSearch Search() =>
        new("in", CreationStartDate: null, CreationEndDate: null, Page: null, Size: null, SenderCountry: null, SenderVatCode: null, SenderFiscalCode: null, ReceiverCountry: null, ReceiverVatCode: null, ReceiverFiscalCode: null, Status: null, DocumentType: null, ModifiedStartDate: null, ModifiedEndDate: null);
}
