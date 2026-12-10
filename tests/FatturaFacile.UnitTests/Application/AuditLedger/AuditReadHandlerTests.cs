// <copyright file="AuditReadHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.AuditLedger.Archive;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.AuditLedger.History;
using FatturaFacile.Application.AuditLedger.Integrity;
using FatturaFacile.Application.AuditLedger.Search;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AuditLedger;

public sealed class AuditReadHandlerTests
{
    [Fact]
    public async Task Search_PagesTheLedgerNewestFirstWithACursor()
    {
        var harness = new AuditLedgerHarness();
        _ = await harness.SeedAsync(5);

        var first = await Search(harness).Handle(new SearchAuditEntriesQuery(new AuditFilterInput(), null, "2"), CancellationToken.None);
        var second = await Search(harness).Handle(new SearchAuditEntriesQuery(new AuditFilterInput(), first.NextCursor, "2"), CancellationToken.None);
        var last = await Search(harness).Handle(new SearchAuditEntriesQuery(new AuditFilterInput(), second.NextCursor, "2"), CancellationToken.None);

        Assert.Equal([5L, 4L], first.Entries.Select(e => e.Sequence));
        Assert.Equal([3L, 2L], second.Entries.Select(e => e.Sequence));
        Assert.Equal([1L], last.Entries.Select(e => e.Sequence));
        Assert.NotNull(first.NextCursor);
        Assert.Null(last.NextCursor);
        Assert.Equal(2, first.Limit);
    }

    [Fact]
    public async Task Search_PresentsTheEntryWithItsActorAndContext()
    {
        var harness = new AuditLedgerHarness();
        _ = await harness.SeedAsync(1);

        var page = await Search(harness).Handle(new SearchAuditEntriesQuery(new AuditFilterInput(), null, null), CancellationToken.None);

        var entry = Assert.Single(page.Entries);
        Assert.Equal(50, page.Limit);
        Assert.Equal("Ada Auditor", entry.DisplayActor);
        Assert.Equal("crud", entry.Category);
        Assert.Equal("INVOICING", entry.Module);
        Assert.Equal("Invoice", entry.ResourceType);
        Assert.Equal("user", entry.ActorType);
        Assert.Equal("203.0.113.0", entry.Context["ip_address"]!.GetValue<string>());
        Assert.Equal("api", entry.Context["channel"]!.GetValue<string>());
        Assert.Equal("draft", entry.Changes["new"]!["status"]!.GetValue<string>());
        Assert.Equal(1, entry.KeyVersion);
        Assert.Equal(2, entry.HashVersion);
        Assert.Equal("2026-12-09T10:00:00.000000Z", entry.OccurredAt);
    }

    [Fact]
    public async Task Search_FiltersAndNeverReadsAnotherTenant()
    {
        var harness = new AuditLedgerHarness();
        _ = await harness.SeedAsync(3);
        var original = harness.TenantId;
        var other = Guid.CreateVersion7();
        harness.Tenant.SetupGet(t => t.TenantId).Returns(other);
        await harness.NewWriter().AppendAsync(new AppendAuditEntry("CRM", "CREATED", "Contact", "c-1"), CancellationToken.None);
        harness.Tenant.SetupGet(t => t.TenantId).Returns(original);

        var all = await Search(harness).Handle(new SearchAuditEntriesQuery(new AuditFilterInput(), null, null), CancellationToken.None);
        var created = await Search(harness).Handle(new SearchAuditEntriesQuery(new AuditFilterInput(Action: "created"), null, null), CancellationToken.None);

        Assert.Equal(3, all.Entries.Count);
        Assert.DoesNotContain(all.Entries, e => string.Equals(e.ResourceType, "Contact", StringComparison.Ordinal));
        Assert.Single(created.Entries);
    }

    [Fact]
    public async Task Search_ShowsAnErasedActorAndKeepsTheStoredCategory()
    {
        var harness = new AuditLedgerHarness();
        var entries = await harness.SeedAsync(2);
        harness.Names.Remove(harness.UserId);
        typeof(AuditLedgerEntry).GetProperty(nameof(AuditLedgerEntry.ActorRef))!.SetValue(entries[0], "~pk:abc");
        typeof(AuditLedgerEntry).GetProperty(nameof(AuditLedgerEntry.ImpersonatorRef))!.SetValue(entries[0], "~pk:imp");
        typeof(AuditLedgerEntry).GetProperty(nameof(AuditLedgerEntry.Category))!.SetValue(entries[1], null);
        typeof(AuditLedgerEntry).GetProperty(nameof(AuditLedgerEntry.ContextJson))!.SetValue(entries[1], /*lang=json,strict*/ "{\"channel\":\"desktop\",\"request_id\":\"r-1\"}");
        typeof(AuditLedgerEntry).GetProperty(nameof(AuditLedgerEntry.KeyVersion))!.SetValue(entries[1], 0);

        var page = await Search(harness).Handle(new SearchAuditEntriesQuery(new AuditFilterInput(), null, null), CancellationToken.None);

        var withRef = page.Entries.Single(e => e.Sequence == 1);
        var inferred = page.Entries.Single(e => e.Sequence == 2);
        Assert.Equal(AuditEntryPresenter.ErasedLabel, withRef.DisplayActor);
        Assert.Equal(AuditEntryPresenter.ErasedLabel, withRef.DisplayImpersonator);
        Assert.Equal("~pk:abc", withRef.ActorRef);
        Assert.Equal(AuditEntryPresenter.ErasedLabel, inferred.DisplayActor);
        Assert.Equal("crud", inferred.Category);
        Assert.Equal("desktop", inferred.Context["channel"]!.GetValue<string>());
        Assert.Equal("r-1", inferred.Context["request_id"]!.GetValue<string>());
        Assert.Null(inferred.KeyVersion);
    }

    [Fact]
    public async Task Presenter_ListsTheChangedFieldsAndPresentsNothingForNoRows()
    {
        var harness = new AuditLedgerHarness();

        var none = await harness.Presenter.PresentAsync([], CancellationToken.None);
        var fields = AuditEntryPresenter.ChangedFields(JsonNode.Parse(/*lang=json,strict*/ "{\"old\":{\"a\":1,\"b\":2},\"new\":{\"b\":3,\"c\":4}}")!);

        Assert.Empty(none);
        Assert.Equal(["a", "b", "c"], fields);
        Assert.Empty(AuditEntryPresenter.ChangedFields(new JsonObject()));
        Assert.Throws<ArgumentNullException>(() => AuditEntryPresenter.ChangedFields(null!));
        await Assert.ThrowsAsync<ArgumentNullException>(() => harness.Presenter.PresentAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task History_ListsTheChangesOfOneRecord()
    {
        var harness = new AuditLedgerHarness();
        _ = await harness.SeedAsync(2, "Invoice", "inv-1");
        _ = await harness.SeedAsync(1, "Invoice", "inv-2");
        _ = await harness.SeedAsync(1, "Contact", "inv-1");

        var history = await History(harness).Handle(new GetResourceHistoryQuery("invoice", " inv-1 "), CancellationToken.None);

        Assert.Equal(2, history.Count);
        Assert.Equal([2L, 1L], history.Select(h => h.Sequence));
        Assert.Equal("UPDATED", history[0].Action);
        Assert.Equal("api", history[0].Channel);
        Assert.Equal("Ada Auditor", history[0].DisplayActor);
        Assert.Equal(["total", "status"], history[0].ChangedFields);
        Assert.Equal("crud", history[0].Category);
    }

    [Fact]
    public async Task History_IsRefusedWhenTheModuleIsUnknownOrNotReadable()
    {
        var harness = new AuditLedgerHarness();

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => History(harness).Handle(new GetResourceHistoryQuery("Unknown", "x"), CancellationToken.None));

        harness.Gate.Reset();
        harness.Gate
            .Setup(g => g.AllowsAsync(It.IsAny<Guid?>(), It.IsAny<Guid?>(), "crm", ModuleAccessLevel.Read, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        harness.Gate
            .Setup(g => g.AllowsAsync(It.IsAny<Guid?>(), It.IsAny<Guid?>(), "invoicing", ModuleAccessLevel.Read, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        var denied = await Assert.ThrowsAsync<ForbiddenAccessException>(() => History(harness).Handle(new GetResourceHistoryQuery("Contact", "x"), CancellationToken.None));
        var allowed = await History(harness).Handle(new GetResourceHistoryQuery("Invoice", "x"), CancellationToken.None);

        Assert.Equal(AuditLedgerErrors.HistoryForbidden, denied.Code);
        Assert.Empty(allowed);
        harness.Tenant.SetupGet(t => t.TenantId).Returns((Guid?)null);
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => History(harness).Handle(new GetResourceHistoryQuery("Invoice", "x"), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => History(harness).Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Integrity_IsNeverVerifiedUntilARunCompletes()
    {
        var harness = new AuditLedgerHarness();

        var empty = await Integrity(harness).Handle(new GetIntegrityStatusQuery(), CancellationToken.None);

        Assert.Equal("never_verified", empty.Status);
        Assert.Null(empty.Tail);
        Assert.Null(empty.RunningRunId);
        Assert.Null(empty.LastRun);
        Assert.Null(empty.LastCheckpoint);
        Assert.Empty(empty.Checkpoints);
    }

    [Fact]
    public async Task Integrity_ReportsTheTailTheLastRunAndTheCheckpoints()
    {
        var harness = new AuditLedgerHarness();
        var entries = await harness.SeedAsync(3);
        var run = AuditIntegrityRun.Queue(harness.TenantId, AuditIntegrityRun.TriggerManual, harness.UserId, harness.Now);
        run.Start(harness.Now);
        run.Complete(AuditIntegrityRun.OutcomeMissingRange, 2, null, 3, 4, null, harness.Now.AddSeconds(5));
        harness.Runs.Items.Add(run);
        var old = AuditCheckpoint.Create(harness.TenantId, AuditCheckpoint.TypeDaily, "2026-12-08", new AuditChainPoint(1, "h1", "s1", 1), harness.Now.AddDays(-1));
        var recent = AuditCheckpoint.Create(harness.TenantId, AuditCheckpoint.TypePeriod, "2026-Q4", new AuditChainPoint(3, "h3", "s3", 1), harness.Now);
        recent.Anchor(harness.Now.AddHours(1), "https://anchor.test/1");
        harness.Checkpoints.Items.Add(old);
        harness.Checkpoints.Items.Add(recent);

        var status = await Integrity(harness).Handle(new GetIntegrityStatusQuery(), CancellationToken.None);

        Assert.Equal("missing_range", status.Status);
        Assert.Equal(3, status.Tail!.Sequence);
        Assert.Equal(entries[2].RecordHash, status.Tail.Hash);
        Assert.Equal(3, status.LastRun!.MissingRange!.From);
        Assert.Equal(4, status.LastRun.MissingRange.To);
        Assert.Equal("2026-12-09T10:00:08+00:00", status.LastRun.FinishedAt);
        Assert.Equal("h3", status.LastCheckpoint!.Hash);
        Assert.Equal("https://anchor.test/1", status.LastCheckpoint.AnchorUri);
        Assert.Equal("2026-12-09T11:00:03+00:00", status.LastCheckpoint.AnchoredAt);
        Assert.Equal(["h3", "h1"], status.Checkpoints.Select(c => c.Hash));
        Assert.Null(status.Checkpoints[1].AnchoredAt);
    }

    [Fact]
    public async Task Integrity_IsRunningWhileARunIsQueuedOrRunning()
    {
        var harness = new AuditLedgerHarness();
        var done = AuditIntegrityRun.Queue(harness.TenantId, AuditIntegrityRun.TriggerScheduled, null, harness.Now);
        done.Complete(AuditIntegrityRun.OutcomeValid, 0, null, null, null, null, harness.Now);
        var running = AuditIntegrityRun.Queue(harness.TenantId, AuditIntegrityRun.TriggerManual, null, harness.Now);
        running.Start(harness.Now);
        harness.Runs.Items.Add(done);
        harness.Runs.Items.Add(running);
        harness.Runs.Items.Add(AuditIntegrityRun.Queue(Guid.CreateVersion7(), AuditIntegrityRun.TriggerManual, null, harness.Now));

        var status = await Integrity(harness).Handle(new GetIntegrityStatusQuery(), CancellationToken.None);

        Assert.Equal("running", status.Status);
        Assert.Equal(running.Id, status.RunningRunId);
        Assert.Equal("valid", status.LastRun!.Outcome);
        Assert.Null(status.LastRun.MissingRange);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Integrity(harness).Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Archive_ListsTheRestoresNewestFirst()
    {
        var harness = new AuditLedgerHarness();
        var entries = await harness.SeedAsync(2);
        var older = Guid.CreateVersion7();
        var newer = Guid.CreateVersion7();
        harness.Archive.Items.Add(AuditLedgerArchiveEntry.From(entries[0], older, harness.UserId, harness.Now.AddDays(-2)));
        harness.Archive.Items.Add(AuditLedgerArchiveEntry.From(entries[1], older, harness.UserId, harness.Now.AddDays(-1)));
        harness.Archive.Items.Add(AuditLedgerArchiveEntry.From(entries[0], newer, harness.UserId, harness.Now));

        var result = await Archive(harness).Handle(new ListAuditArchiveQuery(null, null, null, null), CancellationToken.None);

        Assert.Null(result.Page);
        Assert.Equal([newer, older], result.Restores!.Select(r => r.RestoreId));
        Assert.Equal([1, 2], result.Restores!.Select(r => r.Entries));
        Assert.Equal("2026-12-07T10:00:02+00:00", result.Restores![1].ArchivedAt);
    }

    [Fact]
    public async Task Archive_PagesTheEntriesOfARestoreAndVerifiesThem()
    {
        var harness = new AuditLedgerHarness();
        var entries = await harness.SeedAsync(3);
        var restore = Guid.CreateVersion7();
        foreach (var entry in entries)
        {
            harness.Archive.Items.Add(AuditLedgerArchiveEntry.From(entry, restore, harness.UserId, harness.Now));
        }

        var first = await Archive(harness).Handle(new ListAuditArchiveQuery(restore.ToString(), null, "2", "1"), CancellationToken.None);
        var second = await Archive(harness).Handle(new ListAuditArchiveQuery(restore.ToString(), first.Page!.NextCursor, "2", "false"), CancellationToken.None);

        Assert.Null(first.Restores);
        Assert.Equal([1L, 2L], first.Page.Entries.Select(e => e.Sequence));
        Assert.Equal("2", first.Page.NextCursor);
        Assert.Equal(restore, first.Page.RestoreId);
        Assert.Equal("valid", first.Page.Verification!.Outcome);
        Assert.Equal(3, first.Page.Verification.VerifiedEntries);
        Assert.Equal([3L], second.Page!.Entries.Select(e => e.Sequence));
        Assert.Null(second.Page.NextCursor);
        Assert.Null(second.Page.Verification);
    }

    [Fact]
    public async Task Archive_ReportsABrokenArchivedChain()
    {
        var harness = new AuditLedgerHarness();
        var entries = await harness.SeedAsync(3);
        var restore = Guid.CreateVersion7();
        foreach (var entry in entries.Where(e => e.Sequence != 2))
        {
            harness.Archive.Items.Add(AuditLedgerArchiveEntry.From(entry, restore, null, harness.Now));
        }

        var result = await Archive(harness).Handle(new ListAuditArchiveQuery(restore.ToString(), null, null, "true"), CancellationToken.None);

        Assert.Equal("missing_range", result.Page!.Verification!.Outcome);
        Assert.Equal(2, result.Page.Verification.MissingRange!.From);
        Assert.Null(result.Page.Verification.BrokenAtSequence);
        Assert.NotNull(result.Page.Verification.Message);
    }

    [Fact]
    public async Task Archive_NeedsATenantAndAValidRequest()
    {
        var harness = new AuditLedgerHarness();
        harness.Tenant.SetupGet(t => t.TenantId).Returns((Guid?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => Archive(harness).Handle(new ListAuditArchiveQuery(null, null, null, null), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Archive(harness).Handle(null!, CancellationToken.None));
    }

    private static SearchAuditEntriesQueryHandler Search(AuditLedgerHarness harness) =>
        new(harness.Entries, harness.Query, harness.Presenter, harness.Tenant.Object);

    private static GetResourceHistoryQueryHandler History(AuditLedgerHarness harness) =>
        new(harness.Entries, harness.Query, harness.Presenter, harness.Gate.Object, harness.Tenant.Object, harness.User.Object);

    private static GetIntegrityStatusQueryHandler Integrity(AuditLedgerHarness harness) =>
        new(harness.Entries, harness.Checkpoints, harness.Runs, harness.Query, harness.Tenant.Object, harness.Mapper);

    private static ListAuditArchiveQueryHandler Archive(AuditLedgerHarness harness) =>
        new(harness.Archive, harness.Query, harness.Presenter, harness.Reader, harness.Verifier, harness.Tenant.Object);
}
