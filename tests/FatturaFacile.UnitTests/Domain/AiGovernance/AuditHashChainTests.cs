// <copyright file="AuditHashChainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.UnitTests.Domain.AiGovernance;

public sealed class AuditHashChainTests
{
    private static readonly Dictionary<string, object?> Record = new(StringComparer.Ordinal)
    {
        ["tenant_id"] = "t-1",
        ["chain_sequence"] = 1,
        ["correlation_id"] = "c-1",
        ["is_sovereign_route"] = true,
        ["pii_entities_detected_count"] = 3L,
        ["pii_entity_types_summary"] = new Dictionary<string, int>(StringComparer.Ordinal) { ["IBAN"] = 2, ["EMAIL"] = 1 },
        ["prompt_sanitized_preview"] = "Zahlung für Café / 100% sicher",
    };

    [Fact]
    public void Hash_IsADeterministicLowercaseSha256()
    {
        var one = AuditHashChain.Hash(Record, AuditHashChain.Genesis);
        var two = AuditHashChain.Hash(Record, AuditHashChain.Genesis);

        Assert.Equal(one, two);
        Assert.Equal(AuditHashChain.HashLength, one.Length);
        Assert.Equal(one.ToLowerInvariant(), one);
    }

    [Fact]
    public void Hash_ChangesWithThePreviousHashAndWithAnyField()
    {
        var baseline = AuditHashChain.Hash(Record, AuditHashChain.Genesis);
        var otherPrevious = AuditHashChain.Hash(Record, new string('a', 64));
        var other = new Dictionary<string, object?>(Record, StringComparer.Ordinal) { ["correlation_id"] = "c-2" };

        Assert.NotEqual(baseline, otherPrevious);
        Assert.NotEqual(baseline, AuditHashChain.Hash(other, AuditHashChain.Genesis));
    }

    [Fact]
    public void Hash_SortsTheCountsByKeyAndReadsAMissingFieldAsNull()
    {
        var reversed = new Dictionary<string, object?>(Record, StringComparer.Ordinal)
        {
            ["pii_entity_types_summary"] = new Dictionary<string, int>(StringComparer.Ordinal) { ["EMAIL"] = 1, ["IBAN"] = 2 },
        };
        var withExplicitNull = new Dictionary<string, object?>(Record, StringComparer.Ordinal) { ["user_id"] = null };

        Assert.Equal(AuditHashChain.Hash(Record, AuditHashChain.Genesis), AuditHashChain.Hash(reversed, AuditHashChain.Genesis));
        Assert.Equal(AuditHashChain.Hash(Record, AuditHashChain.Genesis), AuditHashChain.Hash(withExplicitNull, AuditHashChain.Genesis));
    }

    [Fact]
    public void Hash_WritesAnEmptySummaryAsAListAndAnyOtherValueAsText()
    {
        var empty = new Dictionary<string, object?>(Record, StringComparer.Ordinal) { ["pii_entity_types_summary"] = new Dictionary<string, int>(StringComparer.Ordinal) };
        var asText = new Dictionary<string, object?>(Record, StringComparer.Ordinal) { ["latency_ms"] = 12.5m, ["is_sovereign_route"] = false };

        Assert.NotEqual(AuditHashChain.Hash(Record, AuditHashChain.Genesis), AuditHashChain.Hash(empty, AuditHashChain.Genesis));
        Assert.NotEqual(AuditHashChain.Hash(Record, AuditHashChain.Genesis), AuditHashChain.Hash(asText, AuditHashChain.Genesis));
    }

    [Fact]
    public void Hash_RefusesNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => AuditHashChain.Hash(null!, AuditHashChain.Genesis));
        Assert.Throws<ArgumentNullException>(() => AuditHashChain.Hash(Record, null!));
    }

    [Fact]
    public void HashedFields_CoverTheImmutableContentInAFixedOrder()
    {
        Assert.Equal(17, AuditHashChain.HashedFields.Count);
        Assert.Equal("tenant_id", AuditHashChain.HashedFields[0]);
        Assert.Equal("created_at", AuditHashChain.HashedFields[^1]);
        Assert.DoesNotContain("hitl_status", AuditHashChain.HashedFields);
    }
}
