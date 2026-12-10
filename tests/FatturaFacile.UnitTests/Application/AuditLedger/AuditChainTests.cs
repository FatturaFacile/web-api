// <copyright file="AuditChainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Reflection;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AuditLedger;

public sealed class AuditChainTests
{
    [Fact]
    public async Task Writer_ChainsTheEntriesFromTheGenesisHash()
    {
        var harness = new AuditLedgerHarness();

        var entries = await harness.SeedAsync(3);

        Assert.Equal([1L, 2L, 3L], entries.Select(e => e.Sequence));
        Assert.Equal(harness.Hasher.Genesis(harness.TenantId, 1), entries[0].PreviousHash);
        Assert.Equal(entries[0].RecordHash, entries[1].PreviousHash);
        Assert.Equal(entries[1].RecordHash, entries[2].PreviousHash);
        Assert.All(entries, e => Assert.Equal(AuditLedgerEntry.KeyedHashVersion, e.HashVersion));
        Assert.All(entries, e => Assert.Equal(harness.TenantId, e.CompanyId));
        Assert.Equal("api", entries[0].Channel);
        Assert.Equal("203.0.113.0", entries[0].IpAddress);
        Assert.Equal("xunit", entries[0].UserAgent);
        Assert.Equal("user", entries[0].ActorType);
        Assert.Equal(harness.UserId, entries[0].ActorUserId);
        Assert.Equal("crud", entries[0].Category);
        Assert.Equal(/*lang=json,strict*/ "{\"new\":{\"status\":\"draft\",\"total\":1},\"old\":{\"total\":0}}", entries[0].ChangesJson);
    }

    [Fact]
    public async Task Writer_ContinuesAChainThatIsAlreadyStored()
    {
        var harness = new AuditLedgerHarness();
        var stored = await harness.SeedAsync(2);
        var next = harness.NewWriter();

        await next.AppendAsync(new AppendAuditEntry("crm", "viewed", "Contact", "c-1"), CancellationToken.None);

        var added = harness.Entries.Added[^1];
        Assert.Equal(3, added.Sequence);
        Assert.Equal(stored[1].RecordHash, added.PreviousHash);
        Assert.Equal("CRM", added.ModuleCode);
        Assert.Equal("VIEWED", added.Action);
        Assert.Equal("access", added.Category);
        Assert.Null(added.ChangesJson);
    }

    [Fact]
    public async Task Writer_UsesTheSystemWhenNoUserActsAndLimitsTheTexts()
    {
        var harness = new AuditLedgerHarness();
        harness.User.SetupGet(u => u.UserId).Returns((Guid?)null);
        harness.Client.SetupGet(c => c.IpAddress).Returns((string?)null);

        await harness.Writer.AppendAsync(
            new AppendAuditEntry(new string('m', 40), new string('a', 70), new string('r', 80), new string('i', 90), Category: "platform", ActorType: "job"),
            CancellationToken.None);

        var entry = harness.Entries.Added[0];
        Assert.Equal(30, entry.ModuleCode.Length);
        Assert.Equal(50, entry.Action.Length);
        Assert.Equal(60, entry.ResourceType.Length);
        Assert.Equal(64, entry.ResourceId.Length);
        Assert.Equal("job", entry.ActorType);
        Assert.Equal("platform", entry.Category);
        Assert.Null(entry.ActorUserId);
        Assert.Null(entry.IpAddress);
    }

    [Fact]
    public async Task Writer_UsesTheSystemActorTypeByDefaultWhenNoUserActs()
    {
        var harness = new AuditLedgerHarness();
        harness.User.SetupGet(u => u.UserId).Returns((Guid?)null);

        await harness.Writer.AppendAsync(new AppendAuditEntry("AUDIT", "x", "t", "1"), CancellationToken.None);

        Assert.Equal("system", harness.Entries.Added[0].ActorType);
    }

    [Fact]
    public async Task Writer_NeedsATenant()
    {
        var harness = new AuditLedgerHarness();
        harness.Tenant.SetupGet(t => t.TenantId).Returns((Guid?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => harness.Writer.AppendAsync(new AppendAuditEntry("A", "b", "c", "d"), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => harness.Writer.AppendAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Writer_StartsANewChainWhenTheTenantChanges()
    {
        var harness = new AuditLedgerHarness();
        _ = await harness.SeedAsync(2);
        var other = Guid.CreateVersion7();
        harness.Tenant.SetupGet(t => t.TenantId).Returns(other);

        await harness.Writer.AppendAsync(new AppendAuditEntry("A", "b", "c", "d"), CancellationToken.None);

        var added = harness.Entries.Added[^1];
        Assert.Equal(1, added.Sequence);
        Assert.Equal(harness.Hasher.Genesis(other, 1), added.PreviousHash);
    }

    [Fact]
    public async Task Verifier_AcceptsAnIntactChain()
    {
        var harness = new AuditLedgerHarness();
        var rows = harness.Chain(5);

        var result = await VerifyAsync(harness, rows);

        Assert.True(result.IsValid);
        Assert.Equal(5, result.VerifiedEntries);
        Assert.Equal(5, result.LastSequence);
        Assert.Equal(rows[4].RecordHash, result.LastHash);
        Assert.True((await VerifyAsync(harness, [])).IsValid);
    }

    [Fact]
    public async Task Verifier_AcceptsTheEntriesThatTheWriterStored()
    {
        var harness = new AuditLedgerHarness();
        var entries = await harness.SeedAsync(4);

        var result = await VerifyAsync(harness, entries);

        Assert.True(result.IsValid);
        Assert.Equal(4, result.VerifiedEntries);
    }

    [Fact]
    public async Task Verifier_FindsAnEditedEntry()
    {
        var harness = new AuditLedgerHarness();
        var rows = harness.Chain(4).ToList();
        rows[2] = rows[2] with { Action = "TAMPERED" };

        var result = await VerifyAsync(harness, rows);

        Assert.Equal(AuditIntegrityRun.OutcomeBrokenAt, result.Outcome);
        Assert.Equal(3, result.BrokenAtSequence);
        Assert.Equal(2, result.VerifiedEntries);
        Assert.Contains("altered", result.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Verifier_FindsAnEntryThatDoesNotLinkToItsPredecessor()
    {
        var harness = new AuditLedgerHarness();
        var rows = harness.Chain(3).ToList();
        rows[1] = rows[1] with { PreviousHash = new string('a', 64) };
        var firstWrong = harness.Chain(2).ToList();
        firstWrong[0] = firstWrong[0] with { PreviousHash = new string('b', 64) };

        var result = await VerifyAsync(harness, rows);
        var first = await VerifyAsync(harness, firstWrong);

        Assert.Equal(2, result.BrokenAtSequence);
        Assert.Contains("link", result.Message, StringComparison.Ordinal);
        Assert.Equal(1, first.BrokenAtSequence);
    }

    [Fact]
    public async Task Verifier_FindsMissingEntries()
    {
        var harness = new AuditLedgerHarness();
        var rows = harness.Chain(5);

        var start = await VerifyAsync(harness, rows.Skip(2));
        var middle = await VerifyAsync(harness, rows.Where(r => r.Sequence != 3));

        Assert.Equal(AuditIntegrityRun.OutcomeMissingRange, start.Outcome);
        Assert.Equal(1, start.MissingFromSequence);
        Assert.Equal(2, start.MissingToSequence);
        Assert.Equal(3, middle.MissingFromSequence);
        Assert.Equal(3, middle.MissingToSequence);
        Assert.Equal(2, middle.VerifiedEntries);
    }

    [Fact]
    public async Task Verifier_FindsARepeatedSequence()
    {
        var harness = new AuditLedgerHarness();
        var rows = harness.Chain(3).ToList();
        rows.Insert(2, rows[1]);

        var result = await VerifyAsync(harness, rows);

        Assert.Equal(2, result.BrokenAtSequence);
        Assert.Contains("repeats", result.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Verifier_ChecksTheCheckpointsAndTheTailOfTheChain()
    {
        var harness = new AuditLedgerHarness();
        var rows = harness.Chain(4);
        var good = new Dictionary<long, string> { [2] = rows[1].RecordHash, [4] = rows[3].RecordHash };
        var wrong = new Dictionary<long, string> { [2] = new string('c', 64) };
        var beyond = new Dictionary<long, string> { [7] = new string('d', 64) };

        var valid = await VerifyAsync(harness, rows, good);
        var mismatch = await VerifyAsync(harness, rows, wrong);
        var truncated = await VerifyAsync(harness, rows, beyond);
        var empty = await VerifyAsync(harness, [], beyond);

        Assert.True(valid.IsValid);
        Assert.Equal(2, mismatch.BrokenAtSequence);
        Assert.Contains("checkpoint", mismatch.Message, StringComparison.Ordinal);
        Assert.Equal(5, truncated.MissingFromSequence);
        Assert.Equal(7, truncated.MissingToSequence);
        Assert.Equal(1, empty.MissingFromSequence);
    }

    [Fact]
    public async Task Verifier_CanStartInTheMiddleOfAChain()
    {
        var harness = new AuditLedgerHarness();
        var rows = harness.Chain(3, firstSequence: 5);

        var ok = await VerifyAsync(harness, rows, firstSequence: 5);
        var gap = await VerifyAsync(harness, rows.Skip(1), firstSequence: 5);
        var altered = await VerifyAsync(harness, [rows[0] with { Action = "X" }, .. rows.Skip(1)], firstSequence: 5);

        Assert.True(ok.IsValid);
        Assert.Equal(3, ok.VerifiedEntries);
        Assert.Equal(5, gap.MissingFromSequence);
        Assert.Equal(5, altered.BrokenAtSequence);
        await Assert.ThrowsAsync<ArgumentNullException>(() => harness.Verifier.VerifyAsync(null!, new Dictionary<long, string>(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => harness.Verifier.VerifyAsync(AuditLedgerHarness.Stream([]), null!, CancellationToken.None));
    }

    [Fact]
    public async Task Verifier_FindsAnEntryOfTheLedgerThatWasEditedInTheDatabase()
    {
        var harness = new AuditLedgerHarness();
        var entries = await harness.SeedAsync(3);
        Set(entries[1], "ResourceId", "forged");

        var result = await VerifyAsync(harness, entries);

        Assert.Equal(2, result.BrokenAtSequence);
    }

    [Fact]
    public async Task Reader_StreamsTheChainInChunksAndReadsTheCheckpoints()
    {
        var harness = new AuditLedgerHarness();
        var entries = await harness.SeedAsync(AuditChainReader.ChunkSize + 20);
        harness.Checkpoints.Items.Add(AuditCheckpoint.Create(harness.TenantId, AuditCheckpoint.TypeDaily, "2026-12-09", new AuditChainPoint(3, "abc", "sig", 1), AuditLedgerHarness_Now(harness)));
        harness.Checkpoints.Items.Add(AuditCheckpoint.Create(Guid.CreateVersion7(), AuditCheckpoint.TypeDaily, "2026-12-09", new AuditChainPoint(9, "other-tenant", "sig", 1), AuditLedgerHarness_Now(harness)));

        var all = await ToListAsync(harness.Reader.EntriesAsync(harness.TenantId, restoreId: null));
        var range = await ToListAsync(harness.Reader.EntriesAsync(harness.TenantId, restoreId: null, fromSequence: 5, toSequence: 8));
        var anchors = await harness.Reader.AnchorsAsync(harness.TenantId, CancellationToken.None);

        Assert.Equal(entries.Count, all.Count);
        Assert.Equal([5L, 6L, 7L, 8L], range.Select(r => r.Sequence));
        Assert.Equal("abc", Assert.Single(anchors).Value);
        Assert.Empty(await ToListAsync(harness.Reader.EntriesAsync(Guid.CreateVersion7(), restoreId: null)));
    }

    [Fact]
    public async Task Reader_StreamsAnArchivedChain()
    {
        var harness = new AuditLedgerHarness();
        var entries = await harness.SeedAsync(3);
        var restore = Guid.CreateVersion7();
        foreach (var entry in entries)
        {
            harness.Archive.Items.Add(AuditLedgerArchiveEntry.From(entry, restore, harness.UserId, harness.Now));
        }

        harness.Archive.Items.Add(AuditLedgerArchiveEntry.From(entries[0], Guid.CreateVersion7(), null, harness.Now));

        var all = await ToListAsync(harness.Reader.EntriesAsync(harness.TenantId, restore));
        var range = await ToListAsync(harness.Reader.EntriesAsync(harness.TenantId, restore, fromSequence: 2, toSequence: 2));

        Assert.Equal(3, all.Count);
        Assert.Equal(2L, Assert.Single(range).Sequence);
        Assert.True((await VerifyAsync(harness, all)).IsValid);
    }

    private static Task<AuditVerificationResult> VerifyAsync(AuditLedgerHarness harness, IEnumerable<IAuditLedgerRow> rows, IReadOnlyDictionary<long, string>? anchors = null, long firstSequence = 1) =>
        harness.Verifier.VerifyAsync(AuditLedgerHarness.Stream(rows), anchors ?? new Dictionary<long, string>(), CancellationToken.None, firstSequence);

    private static void Set(object target, string property, object? value) =>
        target.GetType().GetProperty(property, BindingFlags.Instance | BindingFlags.Public)!.SetValue(target, value);

    private static DateTime AuditLedgerHarness_Now(AuditLedgerHarness harness) => harness.Now;

    private static async Task<List<IAuditLedgerRow>> ToListAsync(IAsyncEnumerable<IAuditLedgerRow> rows)
    {
        var list = new List<IAuditLedgerRow>();
        await foreach (var row in rows)
        {
            list.Add(row);
        }

        return list;
    }
}
