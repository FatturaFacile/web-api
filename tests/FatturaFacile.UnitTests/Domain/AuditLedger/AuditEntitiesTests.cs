// <copyright file="AuditEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AuditLedger;

namespace FatturaFacile.UnitTests.Domain.AuditLedger;

public sealed class AuditEntitiesTests
{
    private static readonly DateTime Now = new(2026, 12, 9, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Entry_CopiesTheContentAndTheChainFields()
    {
        var tenant = Guid.CreateVersion7();

        var entry = AuditLedgerEntry.Create(Content(tenant), 7, 2, "prev", "hash");

        Assert.Equal(tenant, entry.TenantId);
        Assert.Equal(tenant, entry.CompanyId);
        Assert.Equal(entry.Id, entry.EntryId);
        Assert.Equal(7, entry.Sequence);
        Assert.Equal(2, entry.KeyVersion);
        Assert.Equal(AuditLedgerEntry.KeyedHashVersion, entry.HashVersion);
        Assert.Equal("prev", entry.PreviousHash);
        Assert.Equal("hash", entry.RecordHash);
        Assert.Equal("req", entry.RequestId);
        Assert.Equal("agent", entry.UserAgent);
        Assert.Equal(/*lang=json,strict*/ "{\"a\":1}", entry.ContextJson);
        entry.EnsureIdentity();
        Assert.NotEqual(Guid.Empty, entry.Id);
        var other = Guid.CreateVersion7();
        entry.AssignTenant(other);
        Assert.Equal(other, entry.TenantId);
    }

    [Fact]
    public void Entry_RefusesAnInvalidChainPosition()
    {
        var content = Content(Guid.CreateVersion7());

        Assert.Throws<ArgumentNullException>(() => AuditLedgerEntry.Create(null!, 1, 1, "p", "h"));
        Assert.Throws<ArgumentOutOfRangeException>(() => AuditLedgerEntry.Create(content, 0, 1, "p", "h"));
        Assert.Throws<ArgumentException>(() => AuditLedgerEntry.Create(content, 1, 1, " ", "h"));
        Assert.Throws<ArgumentException>(() => AuditLedgerEntry.Create(content, 1, 1, "p", string.Empty));
    }

    [Fact]
    public void Archive_CopiesARowWithItsRestore()
    {
        var entry = AuditLedgerEntry.Create(Content(Guid.CreateVersion7()), 3, 1, "p", "h");
        var restore = Guid.CreateVersion7();
        var user = Guid.CreateVersion7();

        var archived = AuditLedgerArchiveEntry.From(entry, restore, user, Now);

        Assert.NotEqual(entry.Id, archived.Id);
        Assert.Equal(entry.Id, archived.EntryId);
        Assert.Equal(restore, archived.RestoreId);
        Assert.Equal(user, archived.ArchivedBy);
        Assert.Equal(Now, archived.ArchivedAt);
        Assert.Equal(entry.Sequence, archived.Sequence);
        Assert.Equal(entry.RecordHash, archived.RecordHash);
        Assert.Equal(entry.ChangesJson, archived.ChangesJson);
        Assert.Equal(entry.IpAddress, archived.IpAddress);
        archived.EnsureIdentity();
        archived.AssignTenant(null);
        Assert.Null(archived.TenantId);
        Assert.Throws<ArgumentNullException>(() => AuditLedgerArchiveEntry.From(null!, restore, null, Now));
    }

    [Fact]
    public void Checkpoint_CanOnlyBeAnchored()
    {
        var tenant = Guid.CreateVersion7();

        var checkpoint = AuditCheckpoint.Create(tenant, AuditCheckpoint.TypePeriod, "2026-Q4", new AuditChainPoint(42, "hash", "sig", 3), Now);
        checkpoint.Anchor(Now.AddHours(1), "https://anchor.test/42");

        Assert.Equal(AuditCheckpoint.TypePeriod, checkpoint.Type);
        Assert.Equal(42, checkpoint.Sequence);
        Assert.Equal("hash", checkpoint.Hash);
        Assert.Equal("sig", checkpoint.Signature);
        Assert.Equal(3, checkpoint.KeyVersion);
        Assert.Equal(Now.AddHours(1), checkpoint.AnchoredAt);
        Assert.Equal("https://anchor.test/42", checkpoint.AnchorUri);
        checkpoint.EnsureIdentity();
        checkpoint.AssignTenant(tenant);
        Assert.Throws<ArgumentException>(() => checkpoint.Anchor(Now, " "));
        Assert.Throws<ArgumentException>(() => AuditCheckpoint.Create(tenant, " ", null, new AuditChainPoint(1, "h", "s", 1), Now));
        Assert.Throws<ArgumentNullException>(() => AuditCheckpoint.Create(tenant, "daily", null, null!, Now));
    }

    [Fact]
    public void Run_GoesFromQueuedToCompletedOrFailed()
    {
        var tenant = Guid.CreateVersion7();
        var user = Guid.CreateVersion7();

        var run = AuditIntegrityRun.Queue(tenant, AuditIntegrityRun.TriggerManual, user, Now);
        Assert.Equal(AuditIntegrityRun.StatusQueued, run.Status);
        run.Start(Now.AddSeconds(1));
        Assert.Equal(AuditIntegrityRun.StatusRunning, run.Status);
        run.Complete(AuditIntegrityRun.OutcomeBrokenAt, 4, 5, null, null, 9, Now.AddSeconds(2));
        var failed = AuditIntegrityRun.Queue(tenant, AuditIntegrityRun.TriggerScheduled, null, Now);
        failed.Fail(new string('e', 1500), Now);

        Assert.Equal(AuditIntegrityRun.StatusCompleted, run.Status);
        Assert.Equal(AuditIntegrityRun.OutcomeBrokenAt, run.Outcome);
        Assert.Equal(4, run.VerifiedEntries);
        Assert.Equal(5, run.BrokenAtSequence);
        Assert.Equal(9, run.LastSequence);
        Assert.Equal(user, run.RequestedBy);
        Assert.Equal(Now.AddSeconds(2), run.FinishedAt);
        Assert.Equal(AuditIntegrityRun.StatusFailed, failed.Status);
        Assert.Equal(1000, failed.Error!.Length);
        failed.Fail("short", Now);
        Assert.Equal("short", failed.Error);
        run.EnsureIdentity();
        run.AssignTenant(tenant);
        Assert.Throws<ArgumentException>(() => AuditIntegrityRun.Queue(tenant, " ", null, Now));
        Assert.Throws<ArgumentException>(() => run.Complete(" ", 0, null, null, null, null, Now));
    }

    [Fact]
    public void Export_GoesFromQueuedToCompletedOrFailed()
    {
        var tenant = Guid.CreateVersion7();

        var export = AuditExport.Queue(tenant, null, "key", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), "{}", Now);
        Assert.Equal(AuditExport.StatusQueued, export.Status);
        export.Start();
        Assert.Equal(AuditExport.StatusRunning, export.Status);
        export.Complete(new AuditPackageResult("a/b.zip", "sha", "sig", 3, 1, 3, "start", "end", "valid"), Now);
        var failed = AuditExport.Queue(tenant, null, null, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 2), null, Now);
        failed.Fail("boom", Now);

        Assert.Equal(AuditExport.StatusCompleted, export.Status);
        Assert.Equal("a/b.zip", export.Path);
        Assert.Equal(3, export.EntriesCount);
        Assert.Equal("start", export.StartHash);
        Assert.Equal("end", export.EndHash);
        Assert.Equal("valid", export.VerificationOutcome);
        Assert.Equal(Now, export.CompletedAt);
        Assert.Equal("key", export.IdempotencyKey);
        Assert.Equal(AuditExport.StatusFailed, failed.Status);
        Assert.Equal("boom", failed.Error);
        export.EnsureIdentity();
        export.AssignTenant(tenant);
        Assert.Throws<ArgumentNullException>(() => export.Complete(null!, Now));
    }

    private static AuditEntryContent Content(Guid tenantId) =>
        new(tenantId, tenantId, Now, "INVOICING", "CREATED", "Invoice", "inv-1", Guid.NewGuid(), "user", null, null, "api", "req", "crud", /*lang=json,strict*/ "{\"new\":{}}", /*lang=json,strict*/ "{\"a\":1}", "10.0.0.0", "agent");
}
