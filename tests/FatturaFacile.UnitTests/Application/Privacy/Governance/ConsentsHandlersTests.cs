// <copyright file="ConsentsHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Privacy.Governance;
using FatturaFacile.Application.Privacy.Governance.Consents;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application.Privacy.Governance;

public sealed class ConsentsHandlersTests
{
    private readonly PrivacyGovernanceHarness _h = new();

    [Fact]
    public async Task Record_TheFirstEntry_ChainsToTheGenesisHash()
    {
        var dto = await Record().Handle(Command(), CancellationToken.None);

        Assert.Equal(1, dto.Sequence);
        Assert.Equal(ConsentLedgerEntry.GenesisHash, dto.PreviousEntryHash);
        Assert.Equal(PrivacyGovernanceHarness.Now, dto.CapturedAt);
        Assert.Equal(_h.Hasher.Hash(_h.TenantId, "jane@example.test"), dto.SubjectIdentifierHash);
        _h.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Record_TheNextEntry_ChainsToThePreviousOne()
    {
        var first = await Record().Handle(Command(), CancellationToken.None);

        var second = await Record().Handle(Command(capturedAt: PrivacyGovernanceHarness.Now.AddMinutes(1)), CancellationToken.None);

        Assert.Equal(2, second.Sequence);
        Assert.Equal(first.EntryHash, second.PreviousEntryHash);
        Assert.Null(ConsentLedgerEntry.FirstBrokenSequence(_h.Ledger.Items));
    }

    [Fact]
    public async Task Record_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Record().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Chain_OfAnIntactLedger_IsIntact()
    {
        var first = _h.AddConsent(1, ConsentLedgerEntry.GenesisHash);
        _ = _h.AddConsent(2, first.EntryHash);
        var handler = new GetConsentChainStatusQueryHandler(_h.Ledger);

        var status = await handler.Handle(new GetConsentChainStatusQuery(), CancellationToken.None);

        Assert.True(status.IsIntact);
        Assert.Null(status.FirstBrokenSequence);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Chain_OfABrokenLedger_NamesTheFirstBrokenSequence()
    {
        _ = _h.AddConsent(1, ConsentLedgerEntry.GenesisHash);
        _ = _h.AddConsent(2, ConsentLedgerEntry.GenesisHash);
        var handler = new GetConsentChainStatusQueryHandler(_h.Ledger);

        var status = await handler.Handle(new GetConsentChainStatusQuery(), CancellationToken.None);

        Assert.False(status.IsIntact);
        Assert.Equal(2, status.FirstBrokenSequence);
    }

    [Fact]
    public async Task List_FiltersAndOrdersNewestSequenceFirst()
    {
        var hash = _h.Hasher.Hash(_h.TenantId, "jane@example.test");
        var first = new ConsentLedgerEntry(1, DsarSubjectTypes.Lead, "a", hash, "NEWSLETTER", true, "v1", PrivacyGovernanceHarness.Now, null, null, ConsentProofChannels.WebForm, ConsentLedgerEntry.GenesisHash);
        var second = new ConsentLedgerEntry(2, DsarSubjectTypes.Lead, "b", "other", "PROFILING", false, "v2", PrivacyGovernanceHarness.Now, null, null, ConsentProofChannels.WebForm, first.EntryHash);
        _h.Ledger.Items.Add(first);
        _h.Ledger.Items.Add(second);
        var handler = new ListConsentLedgerQueryHandler(_h.Ledger, _h.Hasher, _h.TenantProvider.Object, _h.Grid, _h.Mapper);

        var all = await handler.Handle(new ListConsentLedgerQuery(GridRequest.Default), CancellationToken.None);
        var byIdentifier = await handler.Handle(new ListConsentLedgerQuery(GridRequest.Default, SubjectIdentifier: " Jane@example.test "), CancellationToken.None);
        var byEntity = await handler.Handle(new ListConsentLedgerQuery(GridRequest.Default, SubjectEntityId: "b"), CancellationToken.None);
        var byPurpose = await handler.Handle(new ListConsentLedgerQuery(GridRequest.Default, PurposeCode: "NEWSLETTER"), CancellationToken.None);
        var byVersion = await handler.Handle(new ListConsentLedgerQuery(GridRequest.Default, PolicyVersion: "v2"), CancellationToken.None);
        var granted = await handler.Handle(new ListConsentLedgerQuery(GridRequest.Default, ConsentGranted: "1"), CancellationToken.None);
        var withdrawn = await handler.Handle(new ListConsentLedgerQuery(GridRequest.Default, ConsentGranted: "false"), CancellationToken.None);
        var trueText = await handler.Handle(new ListConsentLedgerQuery(GridRequest.Default, ConsentGranted: "TRUE"), CancellationToken.None);

        Assert.Equal([2, 1], all.Page!.Items.Select(e => e.Sequence));
        Assert.Equal([1], byIdentifier.Page!.Items.Select(e => e.Sequence));
        Assert.Equal([2], byEntity.Page!.Items.Select(e => e.Sequence));
        Assert.Equal([1], byPurpose.Page!.Items.Select(e => e.Sequence));
        Assert.Equal([2], byVersion.Page!.Items.Select(e => e.Sequence));
        Assert.Equal([1], granted.Page!.Items.Select(e => e.Sequence));
        Assert.Equal([2], withdrawn.Page!.Items.Select(e => e.Sequence));
        Assert.Equal([1], trueText.Page!.Items.Select(e => e.Sequence));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void Hasher_NormalizesTheIdentifier_AndFallsBackToTheTenantKey()
    {
        var keyed = new HmacConsentIdentifierHasher(Options.Create(new PrivacyGovernanceOptions { IdentifierHashKey = "secret" }));
        var unkeyed = new HmacConsentIdentifierHasher(Options.Create(new PrivacyGovernanceOptions()));
        var tenant = Guid.NewGuid();

        Assert.Equal(keyed.Hash(tenant, "a@b.test"), keyed.Hash(Guid.NewGuid(), "  A@B.TEST "));
        Assert.NotEqual(keyed.Hash(tenant, "a@b.test"), unkeyed.Hash(tenant, "a@b.test"));
        Assert.NotEqual(unkeyed.Hash(tenant, "a@b.test"), unkeyed.Hash(Guid.NewGuid(), "a@b.test"));
        Assert.Equal(64, unkeyed.Hash(tenant, "a@b.test").Length);
        Assert.Throws<ArgumentNullException>(() => keyed.Hash(tenant, null!));
    }

    private static RecordConsentCommand Command(string? identifier = " Jane@Example.test ", DateTime? capturedAt = null) =>
        new(DsarSubjectTypes.CustomerContact, "42", identifier, "NEWSLETTER", ConsentGranted: true, "v1", ConsentProofChannels.WebForm, capturedAt, "10.0.0.1", "agent");

    private RecordConsentCommandHandler Record() => new(_h.Ledger, new FakeQueryExecutor(), _h.Hasher, _h.TenantProvider.Object, _h.Clock.Object, _h.UnitOfWork.Object, _h.Mapper);
}
