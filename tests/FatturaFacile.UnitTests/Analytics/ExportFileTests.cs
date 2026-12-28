// <copyright file="ExportFileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Analytics.Schedules;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Infrastructure.Analytics;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Analytics;

public sealed class ExportFileTests
{
    [Fact]
    public void Link_IsBoundToItsRunAndExpires()
    {
        var tenant = Guid.CreateVersion7();
        var run = Guid.CreateVersion7();
        var clock = new Clock();
        var links = new ExportDownloadLinks(Protector(), clock);
        var signature = Uri.UnescapeDataString(links.Create(tenant, run).Split("signature=")[1]);

        Assert.Equal(tenant, links.Validate(run, signature));
        Assert.Null(links.Validate(Guid.CreateVersion7(), signature));
        Assert.Null(links.Validate(run, "altered"));
        Assert.Null(links.Validate(run, signature: null));
        clock.Now += ExportDownloadLinks.Lifetime + TimeSpan.FromSeconds(1);
        Assert.Null(links.Validate(run, signature));
    }

    [Fact]
    public async Task Store_KeepsFilesInsideItsDirectory()
    {
        var root = Path.Combine(Path.GetTempPath(), "ff-analytics-" + Guid.NewGuid().ToString("N"));
        var store = new FileSystemReportFileStore(Options.Create(new ReportStorageOptions { Directory = root }));

        await store.SaveAsync("a/b.csv", new byte[] { 1 }, CancellationToken.None);

        Assert.Equal([1], await store.ReadAsync("a/b.csv", CancellationToken.None));
        Assert.Null(await store.ReadAsync("a/c.csv", CancellationToken.None));
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => store.ReadAsync("../outside.csv", CancellationToken.None));
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => store.SaveAsync("../../outside.csv", new byte[] { 1 }, CancellationToken.None));
        Directory.Delete(root, recursive: true);
    }

    [Fact]
    public Task DefaultGateway_RefusesEveryDelivery() =>
        Assert.ThrowsAsync<NotSupportedException>(() =>
            new UnavailableReportDeliveryGateway().SendAsync(new ReportDelivery("email", "r", "r.csv", default, "/x", null, []), CancellationToken.None));

    private static ISecretProtector Protector()
    {
        var mock = new Mock<ISecretProtector>();
        _ = mock.Setup(p => p.Protect(It.IsAny<string>())).Returns((string text) => "p:" + text);
        _ = mock.Setup(p => p.Unprotect(It.IsAny<string>()))
            .Returns((string text) => text.StartsWith("p:", StringComparison.Ordinal) ? text[2..] : throw new CryptographicException());
        return mock.Object;
    }

    private sealed class Clock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2026, 3, 10, 12, 0, 0, TimeSpan.Zero);

        public override DateTimeOffset GetUtcNow() => Now;
    }
}
