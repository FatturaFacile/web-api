// <copyright file="ArubaInvoiceSynchronizerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The alignment of a company with Aruba, with a mocked gateway and stores.</summary>
public sealed class ArubaInvoiceSynchronizerTests
{
    private static readonly DateTime Now = new(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc);
    private readonly Mock<IArubaGateway> _gateway = new();
    private readonly Mock<IArubaFileStore> _files = new();
    private readonly Mock<ITenantProvider> _tenantProvider = new();
    private readonly Mock<IDateTimeProvider> _clock = new();
    private readonly Mock<IRepository<ArubaTransmission>> _transmissions = new();
    private readonly Mock<IRepository<Tenant>> _tenants = new();
    private readonly Mock<IRepository<ArubaNotification>> _notifications = new();
    private readonly Mock<IRepository<ArubaConfiguration>> _configurations = new();
    private readonly List<ArubaTransmission> _stored = [];
    private readonly List<ArubaTransmission> _added = [];
    private readonly Guid _tenantId = Guid.NewGuid();

    /// <summary>Initializes a new instance of the <see cref="ArubaInvoiceSynchronizerTests"/> class.</summary>
    public ArubaInvoiceSynchronizerTests()
    {
        _clock.SetupGet(c => c.UtcNow).Returns(Now);
        _tenantProvider.SetupGet(t => t.TenantId).Returns(_tenantId);
        _files.Setup(f => f.SaveAsync(It.IsAny<string>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _transmissions.Setup(t => t.ListAsync(It.IsAny<Expression<Func<ArubaTransmission, bool>>?>(), It.IsAny<CancellationToken>()))
            .Returns<Expression<Func<ArubaTransmission, bool>>?, CancellationToken>((predicate, _) =>
                Task.FromResult<IReadOnlyList<ArubaTransmission>>([.. _stored.Where(predicate?.Compile() ?? (_ => true))]));
        _transmissions.Setup(t => t.AddAsync(It.IsAny<ArubaTransmission>(), It.IsAny<CancellationToken>()))
            .Callback<ArubaTransmission, CancellationToken>((row, _) => _added.Add(row))
            .Returns(Task.CompletedTask);
        _notifications.Setup(n => n.ListAsync(It.IsAny<Expression<Func<ArubaNotification, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _configurations.Setup(c => c.ListAsync(It.IsAny<Expression<Func<ArubaConfiguration, bool>>?>(), It.IsAny<CancellationToken>())).ReturnsAsync([]);
    }

    /// <summary>Every page is read, the invoices that are already known are skipped, and the one whose file is gone is kept with the reason.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sync_CopiesTheReceivedInvoicesOfEveryPage()
    {
        UseTenant("01234567890", "RSSMRA80A01H501U");
        _stored.Add(new ArubaTransmission { Direction = "in", ArubaId = "R3" });
        _gateway.Setup(g => g.FindInvoicesAsync(It.Is<ArubaInvoiceSearch>(s => s.Page == 1 && string.Equals(s.ReceiverVatCode, "01234567890", StringComparison.Ordinal) && s.ReceiverFiscalCode == null), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ArubaRemotePage([Remote("R1", "1"), Remote("R2", "2")], 1, 100, 2, 3));
        _gateway.Setup(g => g.FindInvoicesAsync(It.Is<ArubaInvoiceSearch>(s => s.Page == 2), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ArubaRemotePage([Remote("R3", "3")], 2, 100, 2, 3));
        _gateway.Setup(g => g.GetInvoiceFileAsync("R1", "in", "xml", It.IsAny<CancellationToken>())).ReturnsAsync("<a/>"u8.ToArray());
        _gateway.Setup(g => g.GetInvoiceFileAsync("R2", "in", "xml", It.IsAny<CancellationToken>())).ReturnsAsync((byte[]?)null);

        var result = await Synchronizer().SyncAsync(CancellationToken.None);

        Assert.Equal(new ArubaSyncResultDto(2, 0, 0), result);
        var first = _added.Single(t => string.Equals(t.ArubaId, "R1", StringComparison.Ordinal));
        Assert.Equal("sync", first.Source);
        Assert.Equal("received", first.Status);
        Assert.Equal("Supplier", first.SenderDescription);
        Assert.Equal("Buyer", first.ReceiverDescription);
        Assert.True(first.IsSigned);
        Assert.True(first.PddAvailable);
        Assert.NotNull(first.XmlPath);
        Assert.Null(first.SyncErrorCode);
        var gone = _added.Single(t => string.Equals(t.ArubaId, "R2", StringComparison.Ordinal));
        Assert.Null(gone.XmlPath);
        Assert.Equal("aruba_document_unavailable", gone.SyncErrorCode);
        Assert.Equal(2, _added.Count);
    }

    /// <summary>A company without a VAT number is found by its fiscal code, and one without any identifier reads nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sync_FindsTheCompanyByFiscalCodeOrNotAtAll()
    {
        UseTenant(" ", "RSSMRA80A01H501U");
        _gateway.Setup(g => g.FindInvoicesAsync(It.Is<ArubaInvoiceSearch>(s => s.ReceiverVatCode == null && string.Equals(s.ReceiverFiscalCode, "RSSMRA80A01H501U", StringComparison.Ordinal)), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ArubaRemotePage([], 1, 100, 0, 0));
        var synchronizer = Synchronizer();

        var byFiscalCode = await synchronizer.SyncAsync(CancellationToken.None);
        UseTenant(vat: null, fiscalCode: null);
        var nothing = await synchronizer.SyncAsync(CancellationToken.None);
        UseTenant("01234567890", "  ");
        _gateway.Setup(g => g.FindInvoicesAsync(It.Is<ArubaInvoiceSearch>(s => string.Equals(s.ReceiverVatCode, "01234567890", StringComparison.Ordinal)), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ArubaRemotePage([], 1, 100, 1, 0));
        var byVat = await synchronizer.SyncAsync(CancellationToken.None);
        _tenantProvider.SetupGet(t => t.TenantId).Returns((Guid?)null);
        var withoutTenant = await synchronizer.SyncAsync(CancellationToken.None);

        Assert.Equal(0, byFiscalCode.Created);
        Assert.Equal(0, nothing.Created);
        Assert.Equal(0, byVat.Created);
        Assert.Equal(0, withoutTenant.Created);
        _gateway.Verify(g => g.FindInvoicesAsync(It.IsAny<ArubaInvoiceSearch>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    /// <summary>The issued invoices that wait read their state and notifications, and the others are left alone.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sync_FollowsTheIssuedInvoicesThatWait()
    {
        UseTenant(vat: null, fiscalCode: null);
        var waiting = new ArubaTransmission { Direction = "out", ArubaId = "O1", Status = ArubaInvoiceStatuses.Processing, Filename = "o1.xml" };
        var unchanged = new ArubaTransmission { Direction = "out", ArubaId = "O2", Status = ArubaInvoiceStatuses.Sent, Filename = "o2.xml" };
        _stored.AddRange([waiting, unchanged, new ArubaTransmission { Direction = "out", ArubaId = "O3", Status = ArubaInvoiceStatuses.Accepted }, new ArubaTransmission { Direction = "out", ArubaId = null }]);
        _gateway.Setup(g => g.GetInvoiceStateAsync("O1", "out", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ArubaInvoiceState(ArubaInvoiceStatuses.Delivered, StatusCode: null, StatusDescription: null, "SDI-1", PddAvailable: false, [], Now));
        _gateway.Setup(g => g.GetInvoiceStateAsync("O2", "out", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ArubaInvoiceState(ArubaInvoiceStatuses.Sent, StatusCode: null, StatusDescription: null, "SDI-2", PddAvailable: false, [], Now));
        _gateway.Setup(g => g.ListNotificationsAsync("O1", "out", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new ArubaNotificationFile("o1_RC_001.xml", "RC", "o1.xml", "SDI-1", "delivered", OutcomeCode: null, Now, "<RC/>")]);
        _gateway.Setup(g => g.ListNotificationsAsync("O2", "out", It.IsAny<CancellationToken>())).ReturnsAsync([]);
        var configuration = new ArubaConfiguration();
        _configurations.Setup(c => c.ListAsync(It.IsAny<Expression<Func<ArubaConfiguration, bool>>?>(), It.IsAny<CancellationToken>())).ReturnsAsync([configuration]);

        var result = await Synchronizer().SyncAsync(CancellationToken.None);

        Assert.Equal(new ArubaSyncResultDto(0, 1, 1), result);
        Assert.Equal(ArubaInvoiceStatuses.Delivered, waiting.Status);
        Assert.Equal(ArubaInvoiceStatuses.Sent, unchanged.Status);
        Assert.Equal(Now, configuration.LastSyncInAt);
        Assert.Equal(Now, configuration.LastSyncOutAt);
        _transmissions.Verify(t => t.Update(waiting), Times.Once);
        _gateway.Verify(g => g.GetInvoiceStateAsync("O3", It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    /// <summary>A connection that is switched off is not synchronised.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sync_IsRefusedWhenTheConnectionIsOff()
    {
        _configurations.Setup(c => c.ListAsync(It.IsAny<Expression<Func<ArubaConfiguration, bool>>?>(), It.IsAny<CancellationToken>())).ReturnsAsync([new ArubaConfiguration { Enabled = false }]);

        await Assert.ThrowsAsync<FatturaFacile.Domain.Exceptions.BusinessRuleViolationException>(() => Synchronizer().SyncAsync(CancellationToken.None));
    }

    private static ArubaRemoteInvoice Remote(string id, string number) => new(
        id,
        "in",
        $"IT01_{number}.xml",
        "SDI-" + number,
        "received",
        StatusCode: null,
        StatusDescription: null,
        "FPR12",
        "TD01",
        new ArubaPartyDto("Supplier", "999", FiscalCode: null),
        new ArubaPartyDto("Buyer", "01234567890", null),
        number,
        new DateOnly(2026, 3, 1),
        122m,
        IsSigned: true,
        PddAvailable: true,
        Now,
        Now);

    private ArubaInvoiceSynchronizer Synchronizer() => new(
        _gateway.Object,
        _transmissions.Object,
        _tenants.Object,
        _tenantProvider.Object,
        new ArubaTransmissionRefresher(_gateway.Object, _clock.Object),
        new ArubaNotificationRecorder(_notifications.Object, _clock.Object),
        new ArubaFileStorage(_files.Object, _tenantProvider.Object),
        new ArubaConfigurationStore(_configurations.Object),
        _clock.Object);

    private void UseTenant(string? vat, string? fiscalCode)
    {
        var tenant = new Tenant("Buyer", "Buyer Srl");
        tenant.SetFiscalIdentifiers(fiscalCode, vat, null);
        _tenants.Setup(t => t.GetByIdAsync(_tenantId, It.IsAny<CancellationToken>())).ReturnsAsync(tenant);
    }
}
