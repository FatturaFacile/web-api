// <copyright file="ConsentLedgerEntryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Reflection;
using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.UnitTests.Domain.Privacy;

public sealed class ConsentLedgerEntryTests
{
    private static readonly DateTime Captured = new(2026, 3, 1, 8, 0, 0, 123, DateTimeKind.Utc);

    [Fact]
    public void Constructor_ComputesAChainedHash()
    {
        var first = Entry(1, ConsentLedgerEntry.GenesisHash);
        var second = Entry(2, first.EntryHash);

        Assert.Equal(64, first.EntryHash.Length);
        Assert.NotEqual(first.EntryHash, second.EntryHash);
        Assert.Equal(first.EntryHash, second.PreviousEntryHash);
        Assert.Equal(new DateTime(2026, 3, 1, 8, 0, 0, DateTimeKind.Utc), first.CapturedAt);
        Assert.Equal("42", first.SubjectEntityId);
    }

    [Fact]
    public void Constructor_NormalizesBlankOptionalsAndLongAgents()
    {
        var entry = new ConsentLedgerEntry(1, DsarSubjectTypes.Employee, " ", "h", "P", consentGranted: false, "v", Captured.ToLocalTime(), " ", new string('a', 600), ConsentProofChannels.ApiWebhook, ConsentLedgerEntry.GenesisHash);
        var noAgent = Entry(1, ConsentLedgerEntry.GenesisHash, agent: string.Empty);

        Assert.Null(entry.SubjectEntityId);
        Assert.Null(entry.IpAddress);
        Assert.Equal(500, entry.UserAgent!.Length);
        Assert.Equal(DateTimeKind.Utc, entry.CapturedAt.Kind);
        Assert.Null(noAgent.UserAgent);
    }

    [Fact]
    public void Constructor_RefusesInvalidValues()
    {
        const string genesis = ConsentLedgerEntry.GenesisHash;

        Assert.Throws<ArgumentOutOfRangeException>(() => Entry(0, genesis));
        Assert.Throws<ArgumentException>(() => new ConsentLedgerEntry(1, "robot", null, "h", "P", true, "v", Captured, null, null, ConsentProofChannels.WebForm, genesis));
        Assert.Throws<ArgumentException>(() => new ConsentLedgerEntry(1, DsarSubjectTypes.Lead, null, "h", "P", true, "v", Captured, null, null, "smoke", genesis));
        Assert.Throws<ArgumentException>(() => new ConsentLedgerEntry(1, DsarSubjectTypes.Lead, null, " ", "P", true, "v", Captured, null, null, ConsentProofChannels.WebForm, genesis));
        Assert.Throws<ArgumentException>(() => new ConsentLedgerEntry(1, DsarSubjectTypes.Lead, null, "h", " ", true, "v", Captured, null, null, ConsentProofChannels.WebForm, genesis));
        Assert.Throws<ArgumentException>(() => new ConsentLedgerEntry(1, DsarSubjectTypes.Lead, null, "h", "P", true, " ", Captured, null, null, ConsentProofChannels.WebForm, genesis));
        Assert.Throws<ArgumentException>(() => new ConsentLedgerEntry(1, DsarSubjectTypes.Lead, null, "h", "P", true, "v", Captured, null, null, ConsentProofChannels.WebForm, " "));
    }

    [Fact]
    public void FirstBrokenSequence_OfAnIntactChainOrAnEmptyLedger_IsNull()
    {
        var first = Entry(1, ConsentLedgerEntry.GenesisHash);
        var second = Entry(2, first.EntryHash);

        Assert.Null(ConsentLedgerEntry.FirstBrokenSequence([first, second]));
        Assert.Null(ConsentLedgerEntry.FirstBrokenSequence([]));
    }

    [Fact]
    public void FirstBrokenSequence_FindsAWrongLink()
    {
        var first = Entry(1, ConsentLedgerEntry.GenesisHash);
        var detached = Entry(2, ConsentLedgerEntry.GenesisHash);

        Assert.Equal(2, ConsentLedgerEntry.FirstBrokenSequence([first, detached]));
    }

    [Fact]
    public void FirstBrokenSequence_FindsATamperedEntry()
    {
        var first = Entry(1, ConsentLedgerEntry.GenesisHash);
        var second = Entry(2, first.EntryHash);
        typeof(ConsentLedgerEntry).GetField("<PurposeCode>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(first, "TAMPERED");

        Assert.Equal(1, ConsentLedgerEntry.FirstBrokenSequence([first, second]));
    }

    [Fact]
    public void Guards_RefuseNullArguments()
    {
        var entry = Entry(1, ConsentLedgerEntry.GenesisHash);

        Assert.Throws<ArgumentNullException>(() => ConsentLedgerEntry.ComputeHash(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => ConsentLedgerEntry.ComputeHash(entry, null!));
        Assert.Throws<ArgumentNullException>(() => ConsentLedgerEntry.FirstBrokenSequence(null!));
    }

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var entry = Entry(1, ConsentLedgerEntry.GenesisHash);
        var tenant = Guid.NewGuid();

        entry.AssignTenant(tenant);

        Assert.Equal(tenant, entry.TenantId);
    }

    private static ConsentLedgerEntry Entry(int sequence, string previous, string agent = "agent", string? ip = "10.0.0.1", string purpose = "NEWSLETTER") =>
        new(sequence, DsarSubjectTypes.Lead, " 42 ", "hash", purpose, consentGranted: true, "v1", Captured, ip, agent, ConsentProofChannels.WebForm, previous);
}
