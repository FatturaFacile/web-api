// <copyright file="AiGovernanceRoutingDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.UnitTests.Domain.AiGovernance;

public sealed class AiGovernanceRoutingDomainTests
{
    [Fact]
    public void OptOut_IsActiveUntilItIsRevokedOnce()
    {
        var optOut = new AiOptOut { SubjectType = OptOutSubjectTypes.Customer, SubjectId = Guid.NewGuid(), OptedOutAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc) };
        var first = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc);
        var by = Guid.NewGuid();

        Assert.True(optOut.IsActive);
        Assert.True(optOut.Revoke(first, by));
        Assert.False(optOut.Revoke(first.AddDays(1), Guid.NewGuid()));

        Assert.False(optOut.IsActive);
        Assert.Equal(first, optOut.RevokedAt);
        Assert.Equal(by, optOut.RevokedBy);
        optOut.AssignTenant(Guid.NewGuid());
        Assert.NotNull(optOut.TenantId);
        Assert.Equal(["user", "customer", "supplier", "employee"], OptOutSubjectTypes.All);
    }

    [Fact]
    public void RoutingPolicy_KnowsWhetherItHoldsAKeyAndWhetherItsPrimaryRouteIsSovereign()
    {
        var rule = new TenantLlmRoutingPolicy { RegionCode = RegionCodes.Us, ZeroDataRetention = true };

        Assert.False(rule.HasApiKey);
        Assert.False(rule.IsSovereign);
        rule.EncryptedApiKey = "enc";
        rule.RegionCode = RegionCodes.Eu;
        Assert.True(rule.HasApiKey);
        Assert.True(rule.IsSovereign);
        rule.ZeroDataRetention = false;
        Assert.False(rule.IsSovereign);
        rule.IsSovereignLocal = true;
        Assert.True(rule.IsSovereign);
        rule.AssignTenant(Guid.NewGuid());
        Assert.NotNull(rule.TenantId);
        Assert.Equal(4096, rule.MaxTokensPerRequest);
        Assert.Equal(1m, rule.TemperatureCap);
        Assert.True(rule.IsActive);
    }

    [Theory]
    [InlineData(LlmProviders.Ollama, true, RegionCodes.Ch)]
    [InlineData(LlmProviders.Vllm, true, RegionCodes.Ch)]
    [InlineData(LlmProviders.AzureOpenAiChNorth, false, RegionCodes.Ch)]
    [InlineData(LlmProviders.VertexAiEu, false, RegionCodes.Eu)]
    [InlineData(LlmProviders.AnthropicEu, false, RegionCodes.Eu)]
    [InlineData(LlmProviders.OpenAiZdr, false, RegionCodes.Us)]
    [InlineData("unknown", false, RegionCodes.Ch)]
    public void Providers_AreLocalOrCloudAndRunInTheirDefaultRegion(string provider, bool local, string region)
    {
        Assert.Equal(local, LlmProviders.IsLocal(provider));
        Assert.Equal(region, LlmProviders.DefaultRegion(provider));
    }

    [Fact]
    public void Providers_AndRegionsListTheirValues()
    {
        Assert.Equal(6, LlmProviders.All.Count);
        Assert.False(LlmProviders.IsLocal(null));
        Assert.Equal(["CH", "EU", "US"], RegionCodes.All);
        Assert.Equal("GLOBAL", RegionCodes.PolicyKey(RegionCodes.Us));
        Assert.Equal("CH", RegionCodes.PolicyKey(RegionCodes.Ch));
        Assert.True(RegionCodes.IsSovereign(RegionCodes.Eu));
        Assert.False(RegionCodes.IsSovereign(RegionCodes.Us));
    }

    [Theory]
    [InlineData(DataSensitivityClasses.Public, 0, false)]
    [InlineData(DataSensitivityClasses.Internal, 1, false)]
    [InlineData(DataSensitivityClasses.Confidential, 2, true)]
    [InlineData(DataSensitivityClasses.RestrictedHrHealthLegal, 3, true)]
    [InlineData("unknown", -1, false)]
    public void DataSensitivity_RanksTheClasses(string value, int level, bool sovereign)
    {
        Assert.Equal(level, DataSensitivityClasses.Level(value));
        Assert.Equal(sovereign, DataSensitivityClasses.RequiresSovereignRoute(value));
    }

    [Fact]
    public void DataSensitivity_PicksTheMoreSensitiveOfTwoClasses()
    {
        Assert.Equal(DataSensitivityClasses.Confidential, DataSensitivityClasses.Highest(DataSensitivityClasses.Internal, DataSensitivityClasses.Confidential));
        Assert.Equal(DataSensitivityClasses.Confidential, DataSensitivityClasses.Highest(DataSensitivityClasses.Confidential, DataSensitivityClasses.Public));
        Assert.Equal(DataSensitivityClasses.Internal, DataSensitivityClasses.Highest(DataSensitivityClasses.Internal, DataSensitivityClasses.Internal));
        Assert.Throws<ArgumentNullException>(() => DataSensitivityClasses.Highest(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => DataSensitivityClasses.Highest("x", null!));
    }

    [Fact]
    public void PiiEntityTypes_WeighOverlapsAndSayWhatTheBalancedModeRedacts()
    {
        Assert.Equal(100, PiiEntityTypes.Priority(PiiEntityTypes.Iban));
        Assert.Equal(95, PiiEntityTypes.Priority(PiiEntityTypes.Avs));
        Assert.Equal(95, PiiEntityTypes.Priority(PiiEntityTypes.Uid));
        Assert.Equal(90, PiiEntityTypes.Priority(PiiEntityTypes.Cf));
        Assert.Equal(90, PiiEntityTypes.Priority(PiiEntityTypes.Email));
        Assert.Equal(85, PiiEntityTypes.Priority(PiiEntityTypes.Piva));
        Assert.Equal(80, PiiEntityTypes.Priority(PiiEntityTypes.Card));
        Assert.Equal(70, PiiEntityTypes.Priority(PiiEntityTypes.Per));
        Assert.Equal(70, PiiEntityTypes.Priority(PiiEntityTypes.Org));
        Assert.Equal(60, PiiEntityTypes.Priority(PiiEntityTypes.Ip));
        Assert.Equal(60, PiiEntityTypes.Priority(PiiEntityTypes.Dob));
        Assert.Equal(50, PiiEntityTypes.Priority(PiiEntityTypes.Phone));
        Assert.Equal(40, PiiEntityTypes.Priority(PiiEntityTypes.Addr));
        Assert.All([PiiEntityTypes.Org, PiiEntityTypes.Addr, PiiEntityTypes.Dob, PiiEntityTypes.Ip], type => Assert.False(PiiEntityTypes.IsRedactedWhenBalanced(type)));
        Assert.All([PiiEntityTypes.Iban, PiiEntityTypes.Per, PiiEntityTypes.Email, PiiEntityTypes.Phone], type => Assert.True(PiiEntityTypes.IsRedactedWhenBalanced(type)));
    }

    [Fact]
    public void Policy_RequiresAReviewPerActionCategory()
    {
        var policy = new TenantAiPolicy { RequireHitlForAccounting = true, RequireHitlForTax = false, RequireHitlForHr = true };

        Assert.True(policy.RequiresHitlFor(ActionCategories.Accounting));
        Assert.False(policy.RequiresHitlFor(ActionCategories.Tax));
        Assert.True(policy.RequiresHitlFor(ActionCategories.Hr));
        Assert.False(policy.RequiresHitlFor(ActionCategories.None));
        Assert.False(policy.RequiresHitlFor("unknown"));
    }

    [Theory]
    [InlineData(DataSensitivityClasses.Public, false, RegionCodes.Us, false, "CH,EU", false, false)]
    [InlineData(DataSensitivityClasses.Public, false, RegionCodes.Us, false, "CH,EU,GLOBAL", false, true)]
    [InlineData(DataSensitivityClasses.Public, false, RegionCodes.Ch, false, "CH,EU", false, true)]
    [InlineData(DataSensitivityClasses.Public, false, RegionCodes.Eu, false, "CH", false, false)]
    [InlineData(DataSensitivityClasses.Internal, false, RegionCodes.Ch, false, "CH", true, false)]
    [InlineData(DataSensitivityClasses.Internal, false, RegionCodes.Ch, true, "CH", true, true)]
    [InlineData(DataSensitivityClasses.Confidential, false, RegionCodes.Ch, false, "CH,EU,GLOBAL", false, false)]
    [InlineData(DataSensitivityClasses.Confidential, false, RegionCodes.Us, true, "CH,EU,GLOBAL", false, false)]
    [InlineData(DataSensitivityClasses.Confidential, false, RegionCodes.Eu, true, "CH,EU", false, true)]
    [InlineData(DataSensitivityClasses.RestrictedHrHealthLegal, false, RegionCodes.Eu, true, "CH", false, false)]
    [InlineData(DataSensitivityClasses.RestrictedHrHealthLegal, true, RegionCodes.Us, false, "CH", true, true)]
    public void SovereigntyRule_AppliesTheClassTheRegionsAndTheRetention(string dataClass, bool local, string region, bool zdr, string allowed, bool enforced, bool expected) =>
        Assert.Equal(expected, SovereigntyRule.Allows(dataClass, local, region, zdr, allowed.Split(','), enforced));

    [Fact]
    public void SovereigntyRule_RefusesNullRegions() =>
        Assert.Throws<ArgumentNullException>(() => SovereigntyRule.Allows(DataSensitivityClasses.Public, sovereignLocal: false, RegionCodes.Ch, zeroDataRetention: false, null!));

    [Theory]
    [InlineData("/AB\\d{6}/i", true)]
    [InlineData("#a+#", true)]
    [InlineData("(a+)ims", true)]
    [InlineData("[a]", true)]
    [InlineData("{a}", true)]
    [InlineData("<a>x", true)]
    [InlineData("/a/imsx", true)]
    [InlineData("", false)]
    [InlineData(null, false)]
    [InlineData("a+/", false)]
    [InlineData("1a1", false)]
    [InlineData("\\a\\", false)]
    [InlineData(" a ", false)]
    [InlineData("/abc", false)]
    [InlineData("/abc/Z", false)]
    [InlineData("/(/", false)]
    public void PcrePattern_ReadsTheDelimitedPatternsOfThePolicy(string? pattern, bool valid) => Assert.Equal(valid, PcrePattern.TryParse(pattern) is not null);

    [Fact]
    public void PcrePattern_HonoursTheModifiers()
    {
        var regex = PcrePattern.TryParse("/^ab c$/imx");

        Assert.NotNull(regex);
        Assert.Matches(regex, "xx\nABC");
        Assert.Matches(PcrePattern.TryParse("/a.b/s")!, "a\nb");
        Assert.DoesNotMatch(PcrePattern.TryParse("/a.b/")!, "a\nb");
    }

    [Fact]
    public void Redaction_ValuesDescribeThemselves()
    {
        var entity = new DetectedEntity(PiiEntityTypes.Iban, "CH93", 3, 7);
        var overlapping = new DetectedEntity(PiiEntityTypes.Email, "x", 6, 8);
        var apart = new DetectedEntity(PiiEntityTypes.Email, "x", 7, 9);
        var options = new RedactionOptions { DisabledTypes = [PiiEntityTypes.Cf], Mode = RedactionModes.Balanced };
        var result = new RedactionResult("a", "b", new Dictionary<string, string>(), new Dictionary<string, int> { [PiiEntityTypes.Iban] = 2, [PiiEntityTypes.Per] = 1 }, [entity]);

        Assert.Equal(4, entity.Length);
        Assert.True(entity.Overlaps(overlapping));
        Assert.False(entity.Overlaps(apart));
        Assert.Throws<ArgumentNullException>(() => entity.Overlaps(null!));
        Assert.False(options.Detects(PiiEntityTypes.Cf));
        Assert.False(options.Detects(PiiEntityTypes.Org));
        Assert.True(options.Detects(PiiEntityTypes.Iban));
        Assert.Throws<ArgumentNullException>(() => options.Detects(null!));
        Assert.Equal(3, result.EntityCount);
        Assert.True(result.HasEntities);
        Assert.False(new RedactionResult("a", "a", new Dictionary<string, string>(), new Dictionary<string, int>(), []).HasEntities);
    }
}
