// <copyright file="AuditCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.AuditLedger.Exports;
using FatturaFacile.Application.AuditLedger.Integrity;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AuditLedger;

public sealed class AuditCommandHandlerTests
{
    [Fact]
    public async Task Verify_RecordsAValidRunAndWritesAnEntryToTheLedger()
    {
        var harness = new AuditLedgerHarness();
        _ = await harness.SeedAsync(3);

        var run = await Verify(harness).Handle(new VerifyAuditIntegrityCommand(), CancellationToken.None);

        Assert.Equal(AuditIntegrityRun.StatusCompleted, run.Status);
        Assert.Equal(AuditIntegrityRun.OutcomeValid, run.Outcome);
        Assert.Equal(3, run.VerifiedEntries);
        Assert.Equal(AuditIntegrityRun.TriggerManual, run.Trigger);
        Assert.Single(harness.Runs.Added);
        Assert.Equal(harness.UserId, harness.Runs.Added[0].RequestedBy);
        var written = harness.Entries.Added[^1];
        Assert.Equal("AUDIT_INTEGRITY_VERIFIED", written.Action);
        Assert.Equal("platform", written.Category);
        Assert.Equal("AuditChain", written.ResourceType);
        Assert.Equal(run.Id.ToString("D"), written.ResourceId);
        Assert.Equal(4, written.Sequence);
        Assert.Contains("\"outcome\":\"valid\"", written.ChangesJson, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Verify_ReportsABrokenChain()
    {
        var harness = new AuditLedgerHarness();
        var entries = await harness.SeedAsync(3);
        typeof(AuditLedgerEntry).GetProperty(nameof(AuditLedgerEntry.Action))!.SetValue(entries[1], "FORGED");

        var run = await Verify(harness).Handle(new VerifyAuditIntegrityCommand(), CancellationToken.None);

        Assert.Equal(AuditIntegrityRun.OutcomeBrokenAt, run.Outcome);
        Assert.Equal(2, run.BrokenAtSequence);
        Assert.Null(run.MissingRange);
        Assert.Equal(1, run.VerifiedEntries);
    }

    [Fact]
    public async Task Verify_ChecksTheCheckpointsOfTheTenant()
    {
        var harness = new AuditLedgerHarness();
        var entries = await harness.SeedAsync(2);
        harness.Checkpoints.Items.Add(AuditCheckpoint.Create(harness.TenantId, AuditCheckpoint.TypeDaily, "d", new AuditChainPoint(5, "h", "s", 1), harness.Now));
        _ = entries;

        var run = await Verify(harness).Handle(new VerifyAuditIntegrityCommand(), CancellationToken.None);

        Assert.Equal(AuditIntegrityRun.OutcomeMissingRange, run.Outcome);
        Assert.Equal(3, run.MissingRange!.From);
        Assert.Equal(5, run.MissingRange.To);
    }

    [Fact]
    public async Task Verify_IsRefusedWhileAnotherRunIsActiveButNotWhenItIsStale()
    {
        var harness = new AuditLedgerHarness();
        var active = AuditIntegrityRun.Queue(harness.TenantId, AuditIntegrityRun.TriggerScheduled, null, harness.Now.AddMinutes(-30));
        harness.Runs.Items.Add(active);

        var conflict = await Assert.ThrowsAsync<ConflictException>(() => Verify(harness).Handle(new VerifyAuditIntegrityCommand(), CancellationToken.None));

        Assert.Equal(AuditLedgerErrors.VerificationRunning, conflict.Code);
        Assert.Equal(active.Id, conflict.Parameters["run_id"]);

        harness.Runs.Items.Clear();
        harness.Runs.Items.Add(AuditIntegrityRun.Queue(harness.TenantId, AuditIntegrityRun.TriggerScheduled, null, harness.Now.AddMinutes(-VerifyAuditIntegrityCommandHandler.StaleRunMinutes - 1)));
        harness.Runs.Items.Add(AuditIntegrityRun.Queue(Guid.CreateVersion7(), AuditIntegrityRun.TriggerScheduled, null, harness.Now));
        var run = await Verify(harness).Handle(new VerifyAuditIntegrityCommand(), CancellationToken.None);

        Assert.Equal(AuditIntegrityRun.StatusCompleted, run.Status);
    }

    [Fact]
    public async Task Verify_StoresAFailedRunWhenTheKeyIsMissing()
    {
        var harness = new AuditLedgerHarness();
        _ = await harness.SeedAsync(1);
        harness.Options.AllowDevelopmentFallbackKey = false;

        var run = await Verify(harness).Handle(new VerifyAuditIntegrityCommand(), CancellationToken.None);

        Assert.Equal(AuditIntegrityRun.StatusFailed, run.Status);
        Assert.Null(run.Outcome);
        Assert.Single(harness.Runs.Added);
        Assert.Contains("master key", harness.Runs.Added[0].Error, StringComparison.Ordinal);
        Assert.Single(harness.Entries.Added);
    }

    [Fact]
    public async Task Verify_NeedsATenant()
    {
        var harness = new AuditLedgerHarness();
        harness.Tenant.SetupGet(t => t.TenantId).Returns((Guid?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => Verify(harness).Handle(new VerifyAuditIntegrityCommand(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Verify(harness).Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Export_BuildsAndStoresASignedPackage()
    {
        var harness = new AuditLedgerHarness();
        var entries = await harness.SeedAsync(3);

        var result = await Create(harness).Handle(Window(), CancellationToken.None);

        var export = result.Export;
        Assert.True(result.Created);
        Assert.Equal(AuditExport.StatusCompleted, export.Status);
        Assert.Equal("2026-12-01", export.From);
        Assert.Equal("2026-12-31", export.To);
        Assert.Equal(3, export.EntriesCount);
        Assert.Equal(1, export.FromSequence);
        Assert.Equal(3, export.ToSequence);
        Assert.Equal(entries[0].PreviousHash, export.StartHash);
        Assert.Equal(entries[2].RecordHash, export.EndHash);
        Assert.Equal("valid", export.VerificationOutcome);
        Assert.Null(export.Error);
        Assert.Empty(export.Filters);
        Assert.Equal($"/api/v1/settings/audit-logs/exports/{export.Id:D}/download", export.DownloadUrl);
        Assert.StartsWith("v1:", export.Signature, StringComparison.Ordinal);
        var package = Assert.Single(harness.Store.Files).Value;
        Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(package)), export.Sha256);
        Assert.Equal("v1:" + harness.Keyring.Sign(harness.TenantId, 1, export.Sha256!), export.Signature);
        var requested = harness.Entries.Added[^1];
        Assert.Equal("AUDIT_EXPORT_REQUESTED", requested.Action);
        Assert.Equal("access", requested.Category);
        Assert.Equal(export.Id.ToString("D"), requested.ResourceId);
        Assert.Equal(4, requested.Sequence);
    }

    [Fact]
    public async Task Export_PackageHoldsTheEntriesAndAManifest()
    {
        var harness = new AuditLedgerHarness();
        _ = await harness.SeedAsync(2);
        var result = await Create(harness).Handle(Window(), CancellationToken.None);
        var package = harness.Store.Files.Values.Single();

        var csv = ReadEntry(package, "entries.csv").Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        using var entries = JsonDocument.Parse(ReadEntry(package, "entries.json"));
        using var manifest = JsonDocument.Parse(ReadEntry(package, "manifest.json"));

        Assert.Equal(3, csv.Length);
        Assert.StartsWith("sequence,occurred_at,category", csv[0], StringComparison.Ordinal);
        Assert.Equal(2, entries.RootElement.GetArrayLength());
        Assert.Equal(result.Export.Id.ToString("D"), manifest.RootElement.GetProperty("export_id").GetString());
        Assert.Equal(2, manifest.RootElement.GetProperty("entries_count").GetInt32());
        Assert.Equal("valid", manifest.RootElement.GetProperty("verification_outcome").GetString());
        Assert.Equal(64, manifest.RootElement.GetProperty("files").GetProperty("entries.csv").GetString()!.Length);
        Assert.Equal(1, manifest.RootElement.GetProperty("key_version").GetInt32());
    }

    [Fact]
    public async Task Export_AppliesTheWindowAndTheFilters()
    {
        var harness = new AuditLedgerHarness();
        _ = await harness.SeedAsync(2, "Invoice", "inv-1");
        _ = await harness.SeedAsync(2, "Contact", "c-1");

        var contacts = await Create(harness).Handle(Window(filters: new AuditFilterInput(ResourceType: "Contact")), CancellationToken.None);
        var elsewhere = await Create(harness).Handle(Window(from: "2026-01-01", to: "2026-01-31"), CancellationToken.None);

        Assert.Equal(2, contacts.Export.EntriesCount);
        Assert.Equal(3, contacts.Export.FromSequence);
        Assert.Equal(4, contacts.Export.ToSequence);
        Assert.Equal("Contact", contacts.Export.Filters["resource_type"]);
        Assert.Equal("valid", contacts.Export.VerificationOutcome);
        Assert.Equal(0, elsewhere.Export.EntriesCount);
        Assert.Null(elsewhere.Export.FromSequence);
        Assert.Null(elsewhere.Export.StartHash);
        Assert.Equal(AuditExport.StatusCompleted, elsewhere.Export.Status);
    }

    [Fact]
    public async Task Export_ReportsABrokenExportedChain()
    {
        var harness = new AuditLedgerHarness();
        var entries = await harness.SeedAsync(3);
        typeof(AuditLedgerEntry).GetProperty(nameof(AuditLedgerEntry.Action))!.SetValue(entries[2], "FORGED");

        var result = await Create(harness).Handle(Window(filters: new AuditFilterInput(Action: "FORGED")), CancellationToken.None);

        Assert.Equal("broken_at", result.Export.VerificationOutcome);
        Assert.Equal(3, result.Export.FromSequence);
    }

    [Fact]
    public async Task Export_ReturnsTheFirstExportOfTheSameIdempotencyKey()
    {
        var harness = new AuditLedgerHarness();
        _ = await harness.SeedAsync(1);

        var first = await Create(harness).Handle(Window(key: " key-1 "), CancellationToken.None);
        var again = await Create(harness).Handle(Window(key: "key-1"), CancellationToken.None);
        var other = await Create(harness).Handle(Window(key: "key-2"), CancellationToken.None);

        Assert.True(first.Created);
        Assert.False(again.Created);
        Assert.Equal(first.Export.Id, again.Export.Id);
        Assert.True(other.Created);
        Assert.NotEqual(first.Export.Id, other.Export.Id);
        Assert.Equal(2, harness.Exports.Added.Count);
        Assert.Equal("key-1", harness.Exports.Added[0].IdempotencyKey);
    }

    [Fact]
    public async Task Export_IsStoredAsFailedWhenThePackageCannotBeStored()
    {
        var harness = new AuditLedgerHarness();
        _ = await harness.SeedAsync(1);
        harness.Store.FailOnSave = true;

        var result = await Create(harness).Handle(Window(), CancellationToken.None);

        Assert.Equal(AuditExport.StatusFailed, result.Export.Status);
        Assert.Equal("export_failed", result.Export.Error);
        Assert.Null(result.Export.DownloadUrl);
        Assert.Null(result.Export.Sha256);
        Assert.NotNull(result.Export.CompletedAt);
    }

    [Fact]
    public async Task Export_IsStoredAsFailedWhenTheWindowHoldsTooManyEntries()
    {
        var harness = new AuditLedgerHarness();
        var content = new AuditEntryContent(harness.TenantId, harness.TenantId, harness.Now, "M", "A", "T", "1", null, "system", null, null, null, null, "business", null, null, null, null);
        for (var i = 1; i <= CreateAuditExportCommandHandler.MaxEntries + 1; i++)
        {
            harness.Entries.Items.Add(AuditLedgerEntry.Create(content, i, 1, "p", "h"));
        }

        var result = await Create(harness).Handle(Window(), CancellationToken.None);

        Assert.Equal(AuditExport.StatusFailed, result.Export.Status);
        Assert.Empty(harness.Store.Files);
    }

    [Fact]
    public async Task Export_NeedsATenant()
    {
        var harness = new AuditLedgerHarness();
        harness.Tenant.SetupGet(t => t.TenantId).Returns((Guid?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => Create(harness).Handle(Window(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Create(harness).Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task GetExport_FindsOnlyTheExportsOfTheTenant()
    {
        var harness = new AuditLedgerHarness();
        var created = await Create(harness).Handle(Window(), CancellationToken.None);
        var foreign = AuditExport.Queue(Guid.CreateVersion7(), null, null, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 2), null, harness.Now);
        harness.Exports.Items.Add(foreign);

        var found = await Get(harness).Handle(new GetAuditExportQuery(created.Export.Id.ToString("D")), CancellationToken.None);

        Assert.Equal(created.Export.Id, found.Id);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Get(harness).Handle(new GetAuditExportQuery(foreign.Id.ToString("D")), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Get(harness).Handle(new GetAuditExportQuery("not-a-uuid"), CancellationToken.None));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Get(harness).Handle(new GetAuditExportQuery(Guid.CreateVersion7().ToString("D")), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Get(harness).Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => harness.Finder.FindAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Download_ReturnsThePackageAndRecordsTheDownload()
    {
        var harness = new AuditLedgerHarness();
        _ = await harness.SeedAsync(1);
        var created = await Create(harness).Handle(Window(from: "2026-12-01", to: "2026-12-09"), CancellationToken.None);

        var package = await Download(harness).Handle(new DownloadAuditExportCommand(created.Export.Id.ToString("D")), CancellationToken.None);

        Assert.Equal("audit-ledger-2026-12-01-2026-12-09.zip", package.FileName);
        Assert.Equal(created.Export.Sha256, package.Sha256);
        Assert.Equal(created.Export.Signature, package.Signature);
        Assert.Equal(harness.Store.Files.Values.Single(), package.Content.ToArray());
        var written = harness.Entries.Added[^1];
        Assert.Equal("AUDIT_EXPORT_DOWNLOADED", written.Action);
        Assert.Equal("access", written.Category);
        Assert.Contains(created.Export.Sha256!, written.ChangesJson, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Download_IsRefusedWithoutACompletedStoredPackage()
    {
        var harness = new AuditLedgerHarness();
        var queued = AuditExport.Queue(harness.TenantId, null, null, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 2), null, harness.Now);
        var gone = AuditExport.Queue(harness.TenantId, null, null, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 2), null, harness.Now);
        gone.Complete(new AuditPackageResult("missing/path.zip", "sha", "sig", 0, null, null, null, null, "valid"), harness.Now);
        var failed = AuditExport.Queue(harness.TenantId, null, null, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 2), null, harness.Now);
        failed.Fail(new string('x', 2000), harness.Now);
        harness.Exports.Items.Add(queued);
        harness.Exports.Items.Add(gone);
        harness.Exports.Items.Add(failed);

        var unavailable = await Assert.ThrowsAsync<EntityNotFoundException>(() => Download(harness).Handle(new DownloadAuditExportCommand(queued.Id.ToString("D")), CancellationToken.None));
        var failedDownload = await Assert.ThrowsAsync<EntityNotFoundException>(() => Download(harness).Handle(new DownloadAuditExportCommand(failed.Id.ToString("D")), CancellationToken.None));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => Download(harness).Handle(new DownloadAuditExportCommand(gone.Id.ToString("D")), CancellationToken.None));
        var unknown = await Assert.ThrowsAsync<EntityNotFoundException>(() => Download(harness).Handle(new DownloadAuditExportCommand("nope"), CancellationToken.None));

        Assert.Equal(AuditLedgerErrors.ExportUnavailable, unavailable.Code);
        Assert.Equal(AuditLedgerErrors.ExportUnavailable, failedDownload.Code);
        Assert.Equal(AuditLedgerErrors.PackageMissing, missing.Code);
        Assert.Equal(AuditLedgerErrors.ExportUnavailable, unknown.Code);
        Assert.Equal(1000, failed.Error!.Length);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Download(harness).Handle(null!, CancellationToken.None));
    }

    private static VerifyAuditIntegrityCommandHandler Verify(AuditLedgerHarness harness) =>
        new(harness.Runs, harness.Reader, harness.Verifier, harness.Writer, harness.Query, harness.Tenant.Object, harness.User.Object, harness.Clock.Object, harness.Mapper);

    private static CreateAuditExportCommandHandler Create(AuditLedgerHarness harness) =>
        new(harness.Exports, harness.Entries, harness.Query, harness.Presenter, harness.Reader, harness.Verifier, harness.Keyring, harness.Store, harness.Writer, harness.Tenant.Object, harness.User.Object, harness.Clock.Object, harness.Mapper);

    private static DownloadAuditExportCommandHandler Download(AuditLedgerHarness harness) =>
        new(harness.Finder, harness.Store, harness.Writer);

    private static GetAuditExportQueryHandler Get(AuditLedgerHarness harness) =>
        new(harness.Finder, harness.Mapper);

    private static CreateAuditExportCommand Window(string from = "2026-12-01", string to = "2026-12-31", string? key = null, AuditFilterInput? filters = null) =>
        new((filters ?? new AuditFilterInput()) with { From = from, To = to }, key);

    private static string ReadEntry(byte[] package, string name)
    {
        using var zip = new ZipArchive(new MemoryStream(package), ZipArchiveMode.Read);
        using var reader = new StreamReader(zip.GetEntry(name)!.Open(), Encoding.UTF8);
        return reader.ReadToEnd();
    }
}
