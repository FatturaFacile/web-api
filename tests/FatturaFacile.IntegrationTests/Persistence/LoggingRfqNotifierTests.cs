// <copyright file="LoggingRfqNotifierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Infrastructure.Procurement;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class LoggingRfqNotifierTests
{
    private readonly RecordingLogger<LoggingRfqNotifier> _logger = new();

    [Fact]
    public async Task NotifyAsync_RecordsThatANoticeWasDueWithoutTheToken()
    {
        var notice = Notice(RfqNoticeKind.Invitation, "s3cret-token");

        await new LoggingRfqNotifier(_logger).NotifyAsync(notice, CancellationToken.None);

        var entry = Assert.Single(_logger.Entries);
        Assert.Equal((LogLevel.Information, 2100), (entry.Level, entry.EventId));
        Assert.Contains("Invitation", entry.Message, StringComparison.Ordinal);
        Assert.Contains(notice.RfqId.ToString(), entry.Message, StringComparison.Ordinal);
        Assert.Contains(notice.SupplierId.ToString(), entry.Message, StringComparison.Ordinal);
        Assert.Contains("(de)", entry.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("s3cret-token", entry.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(RfqNoticeKind.DeadlineExtended)]
    [InlineData(RfqNoticeKind.Cancelled)]
    [InlineData(RfqNoticeKind.Awarded)]
    [InlineData(RfqNoticeKind.Regret)]
    public async Task NotifyAsync_NamesTheKindOfTheNotice(RfqNoticeKind kind)
    {
        await new LoggingRfqNotifier(_logger).NotifyAsync(Notice(kind, null), CancellationToken.None);

        Assert.Contains(kind.ToString(), Assert.Single(_logger.Entries).Message, StringComparison.Ordinal);
    }

    [Fact]
    public Task NotifyAsync_RejectsAMissingNotice() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => new LoggingRfqNotifier(_logger).NotifyAsync(null!, CancellationToken.None));

    private static RfqNotice Notice(RfqNoticeKind kind, string? token) => new()
    {
        Kind = kind,
        RfqId = Guid.NewGuid(),
        RfqNumber = "RFQ-1",
        RfqTitle = "Laptops",
        BuyerCompany = "Acme SA",
        SupplierId = Guid.NewGuid(),
        SupplierName = "Supplier",
        Email = "buyer@acme.test",
        Locale = "de",
        Token = token,
    };
}
