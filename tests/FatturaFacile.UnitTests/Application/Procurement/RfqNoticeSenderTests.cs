// <copyright file="RfqNoticeSenderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqNoticeSenderTests
{
    private readonly RecordingRfqNotifier _notifier = new();
    private readonly RecordingLogger<RfqNoticeSender> _logger = new();

    [Fact]
    public async Task SendAsync_HandsEveryNoticeWithAnAddressToTheTransport()
    {
        var first = Notice("first@acme.test");
        var second = Notice("second@acme.test");

        await Sender().SendAsync([first, second], CancellationToken.None);

        Assert.Equal([first, second], _notifier.Notices);
        Assert.Empty(_logger.Entries);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task SendAsync_SkipsASupplierWithoutAnAddressAndSaysSo(string? email)
    {
        var skipped = Notice(email);
        var sent = Notice("sent@acme.test");

        await Sender().SendAsync([skipped, sent], CancellationToken.None);

        Assert.Equal([sent], _notifier.Notices);
        var entry = Assert.Single(_logger.Entries);
        Assert.Equal((LogLevel.Information, 2001), (entry.Level, entry.EventId));
        Assert.Contains(skipped.SupplierId.ToString(), entry.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SendAsync_LogsATransportFailureAndGoesOn()
    {
        _notifier.Fail = true;
        var first = Notice("first@acme.test");
        var second = Notice("second@acme.test");

        await Sender().SendAsync([first, second], CancellationToken.None);

        Assert.Empty(_notifier.Notices);
        Assert.Equal([2000, 2000], _logger.Entries.Select(e => e.EventId));
        Assert.All(_logger.Entries, e => Assert.Equal(LogLevel.Warning, e.Level));
        Assert.DoesNotContain(_logger.Entries, e => e.Message.Contains("first@acme.test", StringComparison.Ordinal));
    }

    [Fact]
    public async Task SendAsync_LetsACancellationThrough()
    {
        var notifier = new Mock<IRfqNotifier>();
        _ = notifier
            .Setup(n => n.NotifyAsync(It.IsAny<RfqNotice>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OperationCanceledException());
        var sender = new RfqNoticeSender(notifier.Object, _logger);

        await Assert.ThrowsAsync<OperationCanceledException>(() => sender.SendAsync([Notice("first@acme.test")], CancellationToken.None));

        Assert.Empty(_logger.Entries);
    }

    [Fact]
    public async Task SendAsync_DoesNothingForNoNotices()
    {
        await Sender().SendAsync([], CancellationToken.None);

        Assert.Empty(_notifier.Notices);
    }

    [Fact]
    public Task SendAsync_RejectsAMissingList() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Sender().SendAsync(null!, CancellationToken.None));

    private static RfqNotice Notice(string? email) => new()
    {
        Kind = RfqNoticeKind.Invitation,
        RfqId = Guid.NewGuid(),
        RfqNumber = "RFQ-1",
        RfqTitle = "Laptops",
        BuyerCompany = "Acme SA",
        SupplierId = Guid.NewGuid(),
        SupplierName = "Supplier",
        Email = email,
    };

    private RfqNoticeSender Sender() => new(_notifier, _logger);
}
