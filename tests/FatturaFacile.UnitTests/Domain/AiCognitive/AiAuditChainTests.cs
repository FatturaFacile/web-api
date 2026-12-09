// <copyright file="AiAuditChainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Reflection;
using FatturaFacile.Domain.AiCognitive;

namespace FatturaFacile.UnitTests.Domain.AiCognitive;

public sealed class AiAuditChainTests
{
    private static readonly Guid Tenant = Guid.CreateVersion7();

    private static readonly DateTime Noon = new(2026, 6, 15, 12, 0, 30, 750, DateTimeKind.Utc);

    [Fact]
    public void Create_KeepsTheSecondAndHashesTheEntry()
    {
        var actor = Guid.CreateVersion7();

        var entry = AiAuditTrail.Create(Tenant, 1, "suggestion_created", Noon, previousHash: null, new AiAuditDetails(actor, "ai_suggestion", "abc", "ollama", "llama", 0.955m, /*lang=json,strict*/ "{\"kind\":\"contact\"}"));

        Assert.Equal(new DateTime(2026, 6, 15, 12, 0, 30, DateTimeKind.Utc), entry.CreatedAt);
        Assert.Equal(0.96m, entry.Confidence);
        Assert.Equal(Tenant, entry.TenantId);
        Assert.Equal(actor, entry.ActorUserId);
        Assert.Equal(64, entry.Hash.Length);
        Assert.Equal(entry.Hash, AiAuditHasher.Hash(entry, Tenant, null));
        Assert.NotEqual(Guid.Empty, entry.Id);
        entry.EnsureIdentity();
        Assert.NotEqual(Guid.Empty, entry.Id);
    }

    [Fact]
    public void Create_RefusesWhatIsNotAnEntry()
    {
        var details = new AiAuditDetails();

        _ = Assert.Throws<ArgumentException>(() => AiAuditTrail.Create(Tenant, 1, " ", Noon, null, details));
        _ = Assert.Throws<ArgumentNullException>(() => AiAuditTrail.Create(Tenant, 1, "x", Noon, null, null!));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => AiAuditTrail.Create(Tenant, 0, "x", Noon, null, details));
    }

    [Fact]
    public void Hash_FollowsTheLaravelConventions()
    {
        var empty = AiAuditTrail.Create(Tenant, 1, "x", Noon, null, new AiAuditDetails(PayloadJson: "{}"));
        var none = AiAuditTrail.Create(Tenant, 1, "x", Noon, null, new AiAuditDetails());
        var nested = AiAuditTrail.Create(Tenant, 1, "x", Noon, null, new AiAuditDetails(PayloadJson: /*lang=json,strict*/ "{\"a\":{},\"b\":[1,{\"c\":\"é/\"}]}"));
        var blank = AiAuditTrail.Create(Tenant, 1, "x", Noon, null, new AiAuditDetails(PayloadJson: " "));

        Assert.Equal(empty.Hash, none.Hash);
        Assert.Equal(empty.Hash, blank.Hash);
        Assert.NotEqual(empty.Hash, nested.Hash);
        Assert.Equal(nested.Hash, AiAuditTrail.Create(Tenant, 1, "x", Noon, null, new AiAuditDetails(PayloadJson: /*lang=json,strict*/ "{\"a\":{},\"b\":[1,{\"c\":\"é/\"}]}")).Hash);
        _ = Assert.Throws<ArgumentNullException>(() => AiAuditHasher.Hash(null!, Tenant, null));
    }

    [Fact]
    public void Verify_AcceptsAnIntactChain_AndAnEmptyOne()
    {
        var chain = Chain(3);

        var result = AiAuditHasher.Verify(Tenant, chain);

        Assert.True(result.Valid);
        Assert.Equal(3, result.Checked);
        Assert.Null(result.BrokenAt);
        Assert.Equal(new AiAuditChainResult(Valid: true, 0, BrokenAt: null), AiAuditHasher.Verify(Tenant, []));
        _ = Assert.Throws<ArgumentNullException>(() => AiAuditHasher.Verify(Tenant, null!));
    }

    [Fact]
    public void Verify_FindsTheFirstBrokenEntry()
    {
        var edited = Chain(3);
        SetProperty(edited[1], nameof(AiAuditTrail.EventType), "tampered");
        var gap = Chain(3);
        var removed = new List<AiAuditTrail> { gap[0], gap[2] };
        var relinked = Chain(2);
        SetProperty(relinked[1], nameof(AiAuditTrail.PreviousHash), "0000");

        var afterEdit = AiAuditHasher.Verify(Tenant, edited);
        var afterRemoval = AiAuditHasher.Verify(Tenant, removed);
        var afterRelink = AiAuditHasher.Verify(Tenant, relinked);
        var wrongTenant = AiAuditHasher.Verify(Guid.CreateVersion7(), Chain(1));

        Assert.Equal(new AiAuditChainResult(Valid: false, 1, 2), afterEdit);
        Assert.Equal(new AiAuditChainResult(Valid: false, 1, 3), afterRemoval);
        Assert.Equal(new AiAuditChainResult(Valid: false, 1, 2), afterRelink);
        Assert.Equal(new AiAuditChainResult(Valid: false, 0, 1), wrongTenant);
    }

    private static List<AiAuditTrail> Chain(int length)
    {
        var entries = new List<AiAuditTrail>();
        string? previous = null;
        for (var sequence = 1; sequence <= length; sequence++)
        {
            var entry = AiAuditTrail.Create(Tenant, sequence, "event_" + sequence.ToString(CultureInfo.InvariantCulture), Noon.AddMinutes(sequence), previous, new AiAuditDetails(PayloadJson: "{\"n\":" + sequence.ToString(CultureInfo.InvariantCulture) + "}"));
            entries.Add(entry);
            previous = entry.Hash;
        }

        return entries;
    }

    private static void SetProperty(AiAuditTrail entry, string name, object value) =>
        typeof(AiAuditTrail).GetProperty(name, BindingFlags.Instance | BindingFlags.Public)!.SetValue(entry, value);
}
