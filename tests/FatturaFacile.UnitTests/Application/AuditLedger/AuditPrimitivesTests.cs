// <copyright file="AuditPrimitivesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json.Nodes;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application.AuditLedger;

public sealed class AuditPrimitivesTests
{
    private static readonly Guid TenantA = Guid.NewGuid();

    private static readonly Guid TenantB = Guid.NewGuid();

    [Fact]
    public void Keyring_IsDeterministicAndSeparatesTenantsVersionsAndPurposes()
    {
        var keyring = Keyring();

        var chain = keyring.Chain(TenantA, 1, "data");

        Assert.Equal(chain, keyring.Chain(TenantA, 1, "data"));
        Assert.Equal(64, chain.Length);
        Assert.NotEqual(chain, keyring.Chain(TenantB, 1, "data"));
        Assert.NotEqual(chain, keyring.Chain(TenantA, 2, "data"));
        Assert.NotEqual(chain, keyring.Chain(TenantA, 1, "other"));
        Assert.NotEqual(chain, keyring.Sign(TenantA, 1, "data"));
        Assert.NotEqual(keyring.Genesis(TenantA, 1), keyring.Genesis(TenantB, 1));
        Assert.Equal(1, keyring.ActiveVersion);
    }

    [Fact]
    public void Keyring_UsesTheConfiguredMasterKeyAndAcceptsBase64()
    {
        var plain = Keyring(o => o.MasterKeys["1"] = "a-very-secret-master-key");
        var encoded = Keyring(o => o.MasterKeys["1"] = "base64:" + Convert.ToBase64String(Encoding.UTF8.GetBytes("a-very-secret-master-key")));
        var invalid = Keyring(o => o.MasterKeys["1"] = "base64:***not-base64***");
        var fallback = Keyring();

        Assert.Equal(plain.Chain(TenantA, 1, "x"), encoded.Chain(TenantA, 1, "x"));
        Assert.NotEqual(plain.Chain(TenantA, 1, "x"), fallback.Chain(TenantA, 1, "x"));
        Assert.Equal(64, invalid.Chain(TenantA, 1, "x").Length);
    }

    [Fact]
    public void Keyring_WithoutAKeyAndWithoutTheDevelopmentFallbackRefuses()
    {
        var keyring = Keyring(o => o.AllowDevelopmentFallbackKey = false);

        var exception = Assert.Throws<InvalidOperationException>(() => keyring.Genesis(TenantA, 3));

        Assert.Contains("AuditLedger:MasterKeys:3", exception.Message, StringComparison.Ordinal);
        Assert.Equal(1, Keyring(o => o.ActiveKeyVersion = 0).ActiveVersion);
        Assert.Equal(4, Keyring(o => o.ActiveKeyVersion = 4).ActiveVersion);
        Assert.Throws<ArgumentNullException>(() => keyring.Chain(TenantA, 1, null!));
        Assert.Throws<ArgumentNullException>(() => keyring.Sign(TenantA, 1, null!));
    }

    [Fact]
    public void CanonicalJson_SortsKeysNormalizesTextAndTimestamps()
    {
        var node = JsonNode.Parse(/*lang=json,strict*/ "{\"b\":[{\"z\":1,\"a\":\"e\\u0301\"}],\"a\":null,\"c\":true,\"d\":1.5}");

        var text = AuditCanonicalJson.Serialize(node);

        Assert.Equal(/*lang=json,strict*/ "{\"a\":null,\"b\":[{\"a\":\"é\",\"z\":1}],\"c\":true,\"d\":1.5}", text);
        Assert.Equal("null", AuditCanonicalJson.Serialize(null));
        Assert.Equal(/*lang=json,strict*/ "{\"a\":1,\"b\":2}", AuditCanonicalJson.Canonicalize(/*lang=json,strict*/ "{ \"b\": 2, \"a\": 1 }"));
        Assert.Null(AuditCanonicalJson.Canonicalize(null));
        Assert.Null(AuditCanonicalJson.Canonicalize("  "));
        Assert.Null(AuditCanonicalJson.Canonicalize("{not json"));
        Assert.Null(AuditCanonicalJson.Parse("{not json"));
        Assert.Equal("2026-12-09T10:00:00.500000Z", AuditCanonicalJson.Timestamp(new DateTime(2026, 12, 9, 10, 0, 0, 500, DateTimeKind.Utc)));
        Assert.Equal("2026-12-09T10:00:00.000000Z", AuditCanonicalJson.Timestamp(new DateTime(2026, 12, 9, 10, 0, 0, DateTimeKind.Unspecified)));
        Assert.Equal("2026-12-09T10:00:00+00:00", AuditCanonicalJson.Iso(new DateTime(2026, 12, 9, 10, 0, 0, DateTimeKind.Utc)));
        Assert.Equal("2026-12-09T10:00:00+00:00", AuditCanonicalJson.Iso((DateTime?)new DateTime(2026, 12, 9, 10, 0, 0, DateTimeKind.Utc)));
        Assert.Null(AuditCanonicalJson.Iso(null));
        Assert.NotEmpty(AuditCanonicalJson.Timestamp(new DateTime(2026, 12, 9, 10, 0, 0, DateTimeKind.Local)));
        Assert.NotEmpty(AuditCanonicalJson.Iso(new DateTime(2026, 12, 9, 10, 0, 0, DateTimeKind.Local)));
    }

    [Fact]
    public void Hasher_CoversEveryFieldAndTheLinkToThePreviousEntry()
    {
        var harness = new AuditLedgerHarness();
        var row = harness.Chain(1)[0];
        var baseline = harness.Hasher.Hash(AuditHashInput.From(row), row.PreviousHash);
        var variants = new TestLedgerRow[]
        {
            row with { Sequence = 9 },
            row with { Action = "DELETED" },
            row with { ModuleCode = "CRM" },
            row with { ResourceId = "other" },
            row with { ResourceType = "Contact" },
            row with { ActorType = "job" },
            row with { ActorRef = "~pk:1" },
            row with { ImpersonatorRef = "~pk:2" },
            row with { Category = "access" },
            row with { ChangesJson = /*lang=json,strict*/ "{\"new\":{\"n\":99},\"old\":{}}" },
            row with { ContextJson = /*lang=json,strict*/ "{\"channel\":\"web\"}" },
            row with { EventTimestamp = row.EventTimestamp.AddMilliseconds(1) },
            row with { CompanyId = Guid.CreateVersion7() },
            row with { KeyVersion = 2 },
        };

        Assert.Equal(baseline, harness.Hasher.Hash(AuditHashInput.From(row), row.PreviousHash));
        Assert.NotEqual(baseline, harness.Hasher.Hash(AuditHashInput.From(row), "0".PadLeft(64, '0')));
        Assert.All(variants, variant => Assert.NotEqual(baseline, harness.Hasher.Hash(AuditHashInput.From(variant), row.PreviousHash)));
        Assert.Equal(1, harness.Hasher.ActiveVersion);
        Assert.Throws<ArgumentNullException>(() => harness.Hasher.Hash(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => harness.Hasher.Hash(AuditHashInput.From(row), null!));
        Assert.Throws<ArgumentNullException>(() => AuditHashInput.From(null!));
        Assert.Throws<ArgumentNullException>(() => AuditHashInput.From(null!, 1, 1));
    }

    [Fact]
    public void Hasher_TreatsAMissingTenantAsTheEmptyOne()
    {
        var harness = new AuditLedgerHarness();
        var row = harness.Chain(1)[0] with { TenantId = null };

        Assert.Equal(Guid.Empty, AuditHashInput.From(row).TenantId);
    }

    [Theory]
    [InlineData("203.0.113.77", "203.0.113.0")]
    [InlineData("::ffff:203.0.113.77", "203.0.113.0")]
    [InlineData("2001:db8:1:2:3:4:5:6", "2001:db8:1::")]
    [InlineData(" 10.1.2.3 ", "10.1.2.0")]
    public void Ip_TruncatesTheAddress(string address, string expected)
    {
        Assert.Equal(expected, AuditIp.Truncate(address));
        Assert.True(AuditIp.IsValid(address.Trim()));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not an ip")]
    public void Ip_RefusesWhatIsNotAnAddress(string? text)
    {
        Assert.Null(AuditIp.Truncate(text));
        Assert.False(AuditIp.IsValid(text));
    }

    [Theory]
    [InlineData("LOGIN_FAILED", "WEB", "security")]
    [InlineData("CREATED", "AUTH", "security")]
    [InlineData("CHANGED", "SECURITY_X", "security")]
    [InlineData("LOGOUT", "CRM", "security")]
    [InlineData("VIEWED", "CRM", "access")]
    [InlineData("CONTACT_EXPORTED", "CRM", "access")]
    [InlineData("FILE_DOWNLOADED", "CRM", "access")]
    [InlineData("BACKUP_RUN", "CRM", "platform")]
    [InlineData("TENANT_RENAMED", "CRM", "platform")]
    [InlineData("AUDIT_X", "CRM", "platform")]
    [InlineData("CREATED", "SYSTEM", "platform")]
    [InlineData("UPDATED", "INVOICING", "crud")]
    [InlineData("deleted", "invoicing", "crud")]
    [InlineData("APPROVED", "INVOICING", "business")]
    public void Categories_InferTheCategoryOfAnEntryWithoutOne(string action, string module, string expected) =>
        Assert.Equal(expected, AuditCategories.Infer(action, module));

    [Fact]
    public void Categories_KnowTheirValuesAndActorsNormalize()
    {
        Assert.Equal("business", AuditCategories.Infer(null, null));
        Assert.Equal(5, AuditCategories.Known().Count);
        Assert.True(AuditCategories.IsKnown("crud"));
        Assert.False(AuditCategories.IsKnown("other"));
        Assert.False(AuditCategories.IsKnown(null));
        Assert.Equal("user", AuditActorTypes.FromStored("user"));
        Assert.Equal("api_key", AuditActorTypes.FromStored("api_key"));
        Assert.Equal("job", AuditActorTypes.FromStored("job"));
        Assert.Equal("job", AuditActorTypes.FromStored("system_job"));
        Assert.Equal("system", AuditActorTypes.FromStored("whatever"));
        Assert.Equal("system", AuditActorTypes.FromStored(null));
    }

    [Fact]
    public void Cursor_RoundTripsAndIgnoresMalformedValues()
    {
        var cursor = AuditCursor.Encode(1234);

        Assert.Equal(1234, AuditCursor.Decode(cursor));
        Assert.Null(AuditCursor.Decode(null));
        Assert.Null(AuditCursor.Decode(string.Empty));
        Assert.Null(AuditCursor.Decode("***"));
        Assert.Null(AuditCursor.Decode(Convert.ToBase64String(Encoding.ASCII.GetBytes("12ab"))));
        Assert.Null(AuditCursor.Decode(Convert.ToBase64String(Encoding.ASCII.GetBytes("-5"))));
        Assert.DoesNotContain('=', cursor);
        Assert.Equal(50, AuditCursor.Limit(null, 50, 200));
        Assert.Equal(50, AuditCursor.Limit("abc", 50, 200));
        Assert.Equal(1, AuditCursor.Limit("0", 50, 200));
        Assert.Equal(200, AuditCursor.Limit("900", 50, 200));
        Assert.Equal(75, AuditCursor.Limit("75", 50, 200));
    }

    [Fact]
    public void ResourceTypes_MapToTheModuleThatMayReadThem()
    {
        Assert.Equal("invoicing", AuditResourceTypes.Module("invoice"));
        Assert.Equal("crm", AuditResourceTypes.Module(" Contact "));
        Assert.Equal("invoicing", AuditResourceTypes.Module("Payment"));
        Assert.Equal("system", AuditResourceTypes.Module("User"));
        Assert.Null(AuditResourceTypes.Module("Unknown"));
        Assert.Null(AuditResourceTypes.Module(null));
        Assert.Equal(["Invoice"], AuditResourceTypes.Candidates("Invoice"));
        Assert.Equal(["invoice", "Invoice"], AuditResourceTypes.Candidates("invoice"));
        Assert.Equal(["Unknown"], AuditResourceTypes.Candidates(" Unknown "));
        Assert.Throws<ArgumentNullException>(() => AuditResourceTypes.Candidates(null!));
    }

    [Fact]
    public void FilterInput_ListsOnlyThePresentFiltersAndParsesDays()
    {
        var filters = new AuditFilterInput("2026-01-01", "2026-02-01", " ada ", "updated", "Invoice", Guid.Empty.ToString(), "web", "crud", "10.0.0.1");

        var present = filters.Present();

        Assert.Equal(7, present.Count);
        Assert.Equal("ada", present["actor"]);
        Assert.Empty(new AuditFilterInput().Present());
        Assert.False(AuditFilterInput.TryParseDay("2026-02-30", out _));
        Assert.True(AuditFilterInput.TryParseDay("2026-02-28", out var day));
        Assert.Equal(new DateOnly(2026, 2, 28), day);
        Assert.Throws<ArgumentNullException>(() => filters.ApplyTo(null!));
    }

    [Fact]
    public async Task FilterInput_NarrowsTheLedger()
    {
        var harness = new AuditLedgerHarness();
        var entries = await harness.SeedAsync(3);
        var first = entries[0];

        IReadOnlyList<AuditLedgerEntry> Apply(AuditFilterInput filters) => [.. filters.ApplyTo(harness.Entries.Query())];

        Assert.Equal(3, Apply(new AuditFilterInput()).Count);
        Assert.Equal(3, Apply(new AuditFilterInput(From: "2026-12-09")).Count);
        Assert.Empty(Apply(new AuditFilterInput(From: "2026-12-10")));
        Assert.Equal(3, Apply(new AuditFilterInput(To: "2026-12-09")).Count);
        Assert.Empty(Apply(new AuditFilterInput(To: "2026-12-08")));
        Assert.Equal(3, Apply(new AuditFilterInput(Actor: harness.UserId.ToString())).Count);
        Assert.Empty(Apply(new AuditFilterInput(Actor: "someone-else")));
        Assert.Single(Apply(new AuditFilterInput(Action: "created")));
        Assert.Equal(3, Apply(new AuditFilterInput(ResourceType: "invoice")).Count);
        Assert.Empty(Apply(new AuditFilterInput(ResourceType: "Contact")));
        Assert.Equal(3, Apply(new AuditFilterInput(CompanyId: harness.TenantId.ToString())).Count);
        Assert.Empty(Apply(new AuditFilterInput(CompanyId: Guid.CreateVersion7().ToString())));
        Assert.Equal(3, Apply(new AuditFilterInput(Channel: "api")).Count);
        Assert.Empty(Apply(new AuditFilterInput(Channel: "web")));
        Assert.Equal(3, Apply(new AuditFilterInput(Category: "crud")).Count);
        Assert.Empty(Apply(new AuditFilterInput(Category: "access")));
        Assert.Equal(3, Apply(new AuditFilterInput(Ip: "203.0.113.5")).Count);
        Assert.Empty(Apply(new AuditFilterInput(Ip: "198.51.100.1")));
        Assert.Equal(first.Id, Apply(new AuditFilterInput(Action: "CREATED"))[0].Id);
    }

    [Fact]
    public void Registration_AddsTheLedgerServices()
    {
        var services = new ServiceCollection();

        var returned = services.AddAuditLedger();

        Assert.Same(services, returned);
        Assert.Contains(services, d => d.ServiceType == typeof(IAuditLedger) && d.ImplementationType == typeof(AuditLedgerWriter));
        Assert.Contains(services, d => d.ServiceType == typeof(IAuditKeyring) && d.ImplementationType == typeof(AuditKeyring));
        Assert.Throws<ArgumentNullException>(() => AuditLedgerRegistration.AddAuditLedger(null!));
    }

    private static AuditKeyring Keyring(Action<AuditLedgerOptions>? configure = null)
    {
        var options = new AuditLedgerOptions { AllowDevelopmentFallbackKey = true };
        configure?.Invoke(options);
        return new AuditKeyring(Options.Create(options));
    }
}
