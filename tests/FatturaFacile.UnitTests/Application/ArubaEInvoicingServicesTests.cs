// <copyright file="ArubaEInvoicingServicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Domain.ArubaEInvoicing;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The services behind the handlers of the Aruba e-invoicing module, with a mocked gateway and file store.</summary>
public sealed class ArubaEInvoicingServicesTests
{
    private static readonly DateTime Now = new(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc);
    private readonly Mock<IArubaGateway> _gateway = new(MockBehavior.Strict);
    private readonly Mock<IArubaFileStore> _store = new(MockBehavior.Strict);
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<IDateTimeProvider> _clock = new();

    /// <summary>Initializes a new instance of the <see cref="ArubaEInvoicingServicesTests"/> class.</summary>
    public ArubaEInvoicingServicesTests()
    {
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
    }

    /// <summary>A file is stored in the folder of the company and read back from the store.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Storage_KeepsTheFilesInTheFolderOfTheCompany()
    {
        var tenant = Guid.NewGuid();
        _tenants.SetupGet(t => t.TenantId).Returns(tenant);
        _store.Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _store.Setup(s => s.ReadAsync("some/path", It.IsAny<CancellationToken>())).ReturnsAsync([7]);
        var storage = new ArubaFileStorage(_store.Object, _tenants.Object);

        var path = await storage.SaveAsync("downloads", "a.zip", new byte[] { 1 }, CancellationToken.None);
        var read = await storage.ReadAsync("some/path", CancellationToken.None);

        Assert.Equal($"{tenant:N}/downloads/a.zip", path);
        Assert.Equal(new byte[] { 7 }, read);
    }

    /// <summary>Without a company the files go to the empty folder.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Storage_WithoutACompanyUsesTheEmptyFolder()
    {
        _store.Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var storage = new ArubaFileStorage(_store.Object, _tenants.Object);

        Assert.Equal($"{Guid.Empty:N}/x/y.bin", await storage.SaveAsync("x", "y.bin", new byte[] { 1 }, CancellationToken.None));
    }

    /// <summary>The stored copy is read first; Aruba is asked only when there is none, and what it returns is kept.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DocumentReader_PrefersTheStoredCopyThenAsksAruba()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Guid.NewGuid());
        _store.Setup(s => s.ReadAsync("stored.xml", It.IsAny<CancellationToken>())).ReturnsAsync([1]);
        _store.Setup(s => s.ReadAsync("gone.xml", It.IsAny<CancellationToken>())).ReturnsAsync((byte[]?)null);
        _store.Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _gateway.Setup(g => g.GetInvoiceFileAsync("A1", "in", "xml", It.IsAny<CancellationToken>())).ReturnsAsync([2]);
        _gateway.Setup(g => g.GetInvoiceFileAsync("A2", "in", "xml", It.IsAny<CancellationToken>())).ReturnsAsync((byte[]?)null);
        var reader = new ArubaDocumentReader(new ArubaFileStorage(_store.Object, _tenants.Object), _gateway.Object);

        Assert.Equal(new byte[] { 1 }, await reader.XmlAsync(new ArubaTransmission { XmlPath = "stored.xml" }, CancellationToken.None));
        Assert.Null(await reader.XmlAsync(new ArubaTransmission { Direction = "in" }, CancellationToken.None));
        var fetched = new ArubaTransmission { Direction = "in", ArubaId = "A1", XmlPath = "gone.xml" };
        Assert.Equal(new byte[] { 2 }, await reader.XmlAsync(fetched, CancellationToken.None));
        Assert.EndsWith($"{fetched.Id:N}.xml", fetched.XmlPath, StringComparison.Ordinal);
        Assert.Null(await reader.XmlAsync(new ArubaTransmission { Direction = "in", ArubaId = "A2" }, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => reader.XmlAsync(null!, CancellationToken.None));
    }

    /// <summary>A waiting download follows its job: ready stores the archive, a failure keeps the reason, a running job waits.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DownloadPoller_FollowsTheJob()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Guid.NewGuid());
        _store.Setup(s => s.SaveAsync(It.IsAny<string>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _gateway.Setup(g => g.PollDownloadAsync("done", It.IsAny<CancellationToken>())).ReturnsAsync(ArubaDownloadPoll.Done(new byte[] { 1 }));
        _gateway.Setup(g => g.PollDownloadAsync("broken", It.IsAny<CancellationToken>())).ReturnsAsync(ArubaDownloadPoll.Broken("Nope"));
        _gateway.Setup(g => g.PollDownloadAsync("empty", It.IsAny<CancellationToken>())).ReturnsAsync(new ArubaDownloadPoll("ready", null, null));
        _gateway.Setup(g => g.PollDownloadAsync("busy", It.IsAny<CancellationToken>())).ReturnsAsync(ArubaDownloadPoll.Working);
        var poller = new ArubaDownloadPoller(_gateway.Object, new ArubaFileStorage(_store.Object, _tenants.Object), _clock.Object);
        var ready = new ArubaDownload { JobId = "done" };
        var failed = new ArubaDownload { JobId = "broken" };
        var empty = new ArubaDownload { JobId = "empty" };
        var busy = new ArubaDownload { JobId = "busy" };
        var noJob = new ArubaDownload();
        var finished = new ArubaDownload { Status = ArubaDownloadStatuses.Ready, JobId = "never" };

        foreach (var download in new[] { ready, failed, empty, busy, noJob, finished })
        {
            await poller.PollAsync(download, CancellationToken.None);
        }

        Assert.Equal("ready", ready.Status);
        Assert.Equal(Now, ready.CompletedAt);
        Assert.NotNull(ready.StoragePath);
        Assert.Equal("failed", failed.Status);
        Assert.Equal("Nope", failed.Error);
        Assert.Equal("Aruba could not prepare the archive.", empty.Error);
        Assert.Equal("requested", busy.Status);
        Assert.Null(busy.CompletedAt);
        Assert.Equal("The request has no job at Aruba.", noJob.Error);
        Assert.Equal("ready", finished.Status);
        await Assert.ThrowsAsync<ArgumentNullException>(() => poller.PollAsync(null!, CancellationToken.None));
    }

    /// <summary>An answer that is not settled reads its state; a settled one or one without a message does not.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task EsitoRefresher_ReadsOnlyWhatIsNotSettled()
    {
        _gateway.Setup(g => g.GetEsitoStateAsync("M1", It.IsAny<CancellationToken>())).ReturnsAsync(new ArubaEsitoState("error", "E1", "Broken"));
        var refresher = new ArubaEsitoRefresher(_gateway.Object, _clock.Object);
        var open = new ArubaEsitoCommittente { MessageId = "M1" };
        var settled = new ArubaEsitoCommittente { MessageId = "M2", Status = ArubaEsitoStatuses.Accepted };
        var noMessage = new ArubaEsitoCommittente();

        await refresher.RefreshAsync(open, CancellationToken.None);
        await refresher.RefreshAsync(settled, CancellationToken.None);
        await refresher.RefreshAsync(noMessage, CancellationToken.None);

        Assert.Equal("error", open.Status);
        Assert.Equal("E1", open.ErrorCode);
        Assert.Equal("Broken", open.ErrorDescription);
        Assert.Equal(Now, open.LastCheckedAt);
        Assert.Null(settled.LastCheckedAt);
        Assert.Null(noMessage.LastCheckedAt);
        await Assert.ThrowsAsync<ArgumentNullException>(() => refresher.RefreshAsync(null!, CancellationToken.None));
    }

    /// <summary>A communication that is not settled reads its state; a settled one or one without a request does not.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task FinancialRefresher_ReadsOnlyWhatIsNotSettled()
    {
        var receipt = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc);
        _gateway.Setup(g => g.GetFinancialCommunicationStateAsync("R1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ArubaFinancialState("completed", "OK", "N", "E", receipt, PddAvailable: true, Error: null));
        var refresher = new ArubaFinancialCommunicationRefresher(_gateway.Object, _clock.Object);
        var open = new ArubaFinancialCommunication { RequestId = "R1", Status = ArubaFinancialCommunicationStatuses.Submitted };
        var settled = new ArubaFinancialCommunication { RequestId = "R2", Status = ArubaFinancialCommunicationStatuses.Error };
        var noRequest = new ArubaFinancialCommunication();

        await refresher.RefreshAsync(open, CancellationToken.None);
        await refresher.RefreshAsync(settled, CancellationToken.None);
        await refresher.RefreshAsync(noRequest, CancellationToken.None);

        Assert.Equal("completed", open.Status);
        Assert.Equal("OK", open.Result);
        Assert.Equal("N", open.NotifyResult);
        Assert.Equal("E", open.ElaboratedResult);
        Assert.Equal(receipt, open.ReceiptAt);
        Assert.True(open.PddAvailable);
        Assert.Equal(Now, open.LastCheckedAt);
        Assert.Null(settled.LastCheckedAt);
        Assert.Null(noRequest.LastCheckedAt);
        await Assert.ThrowsAsync<ArgumentNullException>(() => refresher.RefreshAsync(null!, CancellationToken.None));
    }
}
