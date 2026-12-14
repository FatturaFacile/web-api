// <copyright file="PolicyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.AiGovernance.Policy;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AiGovernance;

public sealed class PolicyTests
{
    private readonly AiGovernanceHarness _h = new();

    [Fact]
    public async Task Provider_AddsTheSafeDefaultsOnceAndReturnsTheStoredPolicyAfterwards()
    {
        var first = await _h.Provider.ForTenantAsync(default);
        var second = await _h.Provider.ForTenantAsync(default);

        Assert.Single(_h.Policies.Added);
        Assert.Same(first, second);
        Assert.Equal(["CH", "EU"], first.AllowedRegions);
        Assert.Equal(RedactionModes.Strict, first.DefaultRedactionMode);
        Assert.Equal(13, PolicyRules.Parse(first.PiiEntityRulesJson).Count);
    }

    [Fact]
    public async Task Show_StoresTheDefaultsOnTheFirstReadAndPresentsThem()
    {
        var handler = new GetPolicyQueryHandler(_h.Provider, _h.UnitOfWork.Object);

        var policy = await handler.Handle(new GetPolicyQuery(), default);

        Assert.Equal(1, _h.Saves);
        Assert.True(policy.IsAiEnabled);
        Assert.Equal("strict", policy.DefaultRedactionMode);
        Assert.Equal(300, policy.VaultTtlSeconds);
        Assert.True(policy.RequireHitlForAccounting && policy.RequireHitlForTax && policy.RequireHitlForHr);
        Assert.False(policy.ZeroDataRetentionEnforced);
        Assert.Equal(["CH", "EU"], policy.AllowedRegions);
        Assert.All(policy.PiiEntityRules.Values, rule => Assert.True(rule.Enabled));
        Assert.All(policy.PiiEntityRules.Values, rule => Assert.Empty(rule.Patterns));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
        Assert.Throws<ArgumentNullException>(() => PolicyDto.From(null!));
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsThatWereSent()
    {
        _ = await new GetPolicyQueryHandler(_h.Provider, _h.UnitOfWork.Object).Handle(new GetPolicyQuery(), default);
        var handler = new UpdatePolicyCommandHandler(_h.Provider, _h.UnitOfWork.Object);

        var policy = await handler.Handle(
            new UpdatePolicyCommand(new PolicyFields
            {
                IsAiEnabled = new Optional<bool?>(false),
                DefaultRedactionMode = new Optional<string?>(RedactionModes.Balanced),
                VaultTtlSeconds = new Optional<int?>(600),
                RequireHitlForAccounting = new Optional<bool?>(false),
                RequireHitlForTax = new Optional<bool?>(false),
                RequireHitlForHr = new Optional<bool?>(false),
                ZeroDataRetentionEnforced = new Optional<bool?>(true),
                AllowedRegions = new Optional<IReadOnlyList<string>?>(["CH"]),
                PiiEntityRules = new Optional<IReadOnlyDictionary<string, JsonElement>?>(Rules(/*lang=json,strict*/ """{"IBAN":{"enabled":false,"patterns":["/AB\\d{6}/i","x"]},"CF":{"patterns":[]}}""")),
            }),
            default);
        var untouched = await handler.Handle(new UpdatePolicyCommand(new PolicyFields()), default);

        Assert.False(policy.IsAiEnabled);
        Assert.Equal("balanced", policy.DefaultRedactionMode);
        Assert.Equal(600, policy.VaultTtlSeconds);
        Assert.False(policy.RequireHitlForAccounting || policy.RequireHitlForTax || policy.RequireHitlForHr);
        Assert.True(policy.ZeroDataRetentionEnforced);
        Assert.Equal(["CH"], policy.AllowedRegions);
        Assert.False(policy.PiiEntityRules["IBAN"].Enabled);
        Assert.Equal(["/AB\\d{6}/i", "x"], policy.PiiEntityRules["IBAN"].Patterns);
        Assert.True(policy.PiiEntityRules["CF"].Enabled);
        Assert.True(policy.PiiEntityRules["EMAIL"].Enabled);
        Assert.Equal(600, untouched.VaultTtlSeconds);
        Assert.False(untouched.IsAiEnabled);
        Assert.Equal(["CH"], untouched.AllowedRegions);
        Assert.Single(_h.Policies.Items);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Update_CreatesTheDefaultsWhenTheCompanyNeverOpenedTheSettings()
    {
        var policy = await new UpdatePolicyCommandHandler(_h.Provider, _h.UnitOfWork.Object).Handle(new UpdatePolicyCommand(new PolicyFields { VaultTtlSeconds = new Optional<int?>(45) }), default);

        Assert.Equal(45, policy.VaultTtlSeconds);
        Assert.Single(_h.Policies.Items);
    }

    [Fact]
    public void Normalise_GivesEveryKindAnEntryAndDropsWhatItDoesNotUnderstand()
    {
        var json = PolicyRules.Normalise(Rules(/*lang=json,strict*/ """{"IBAN":{"enabled":0,"patterns":["/a/",1,"/b/"]},"EMAIL":{"enabled":"true"},"PHONE":{"enabled":"no"},"CARD":{"enabled":1},"AVS":"junk","UID":{"enabled":null,"patterns":"x"},"NOPE":{"enabled":false}}"""));
        var rules = PolicyRules.Parse(json);

        Assert.Equal(PiiEntityTypes.All.Count, rules.Count);
        Assert.False(rules["IBAN"].Enabled);
        Assert.Equal(["/a/", "/b/"], rules["IBAN"].Patterns);
        Assert.True(rules["EMAIL"].Enabled);
        Assert.False(rules["PHONE"].Enabled);
        Assert.True(rules["CARD"].Enabled);
        Assert.True(rules["AVS"].Enabled);
        Assert.False(rules["UID"].Enabled);
        Assert.Empty(rules["UID"].Patterns);
        Assert.False(rules.ContainsKey("NOPE"));
        Assert.Equal(PolicyRules.DefaultJson(), PolicyRules.Normalise(null));
    }

    [Fact]
    public void Parse_FallsBackToTheDefaultsForAnEmptyOrNullColumn()
    {
        Assert.Equal(13, PolicyRules.Parse(null).Count);
        Assert.Equal(13, PolicyRules.Parse("  ").Count);
        Assert.Equal(13, PolicyRules.Parse("null").Count);
    }

    [Theory]
    [InlineData("/AB\\d{6}/", true)]
    [InlineData("/ab/i", true)]
    [InlineData("#ab[0-9]+#ims", true)]
    [InlineData("~a b~x", true)]
    [InlineData("(ab)", true)]
    [InlineData("[ab]", true)]
    [InlineData("{ab}", true)]
    [InlineData("<ab>", true)]
    [InlineData("/(/", false)]
    [InlineData("/ab", false)]
    [InlineData("ab", false)]
    [InlineData("\\ab\\", false)]
    [InlineData(" /ab/", false)]
    [InlineData("/ab/q", false)]
    [InlineData("//", true)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void PiiPatternSyntax_AcceptsDelimitedExpressionsThatCompile(string? pattern, bool valid) =>
        Assert.Equal(valid, PiiPatternSyntax.IsValid(pattern));

    [Fact]
    public async Task Validator_AcceptsAValidPolicyAndAnEmptyOne()
    {
        var validator = new UpdatePolicyCommandValidator();
        var valid = new UpdatePolicyCommand(new PolicyFields
        {
            IsAiEnabled = new Optional<bool?>(true),
            DefaultRedactionMode = new Optional<string?>(RedactionModes.AuditOnly),
            VaultTtlSeconds = new Optional<int?>(30),
            RequireHitlForAccounting = new Optional<bool?>(true),
            RequireHitlForTax = new Optional<bool?>(true),
            RequireHitlForHr = new Optional<bool?>(true),
            ZeroDataRetentionEnforced = new Optional<bool?>(false),
            AllowedRegions = new Optional<IReadOnlyList<string>?>(["CH", "EU", "GLOBAL"]),
            PiiEntityRules = new Optional<IReadOnlyDictionary<string, JsonElement>?>(Rules(/*lang=json,strict*/ """{"IBAN":{"enabled":true,"patterns":["/ab/"]},"CF":{}}""")),
        });

        Assert.True((await validator.ValidateAsync(valid)).IsValid);
        Assert.True((await validator.ValidateAsync(new UpdatePolicyCommand(new PolicyFields()))).IsValid);
    }

    [Fact]
    public async Task Validator_ReportsEveryProblem()
    {
        var validator = new UpdatePolicyCommandValidator();
        var invalid = new UpdatePolicyCommand(new PolicyFields
        {
            IsAiEnabled = new Optional<bool?>(value: null),
            DefaultRedactionMode = new Optional<string?>("loose"),
            VaultTtlSeconds = new Optional<int?>(29),
            RequireHitlForAccounting = new Optional<bool?>(value: null),
            RequireHitlForTax = new Optional<bool?>(value: null),
            RequireHitlForHr = new Optional<bool?>(value: null),
            ZeroDataRetentionEnforced = new Optional<bool?>(value: null),
            AllowedRegions = new Optional<IReadOnlyList<string>?>(["CH", "MARS"]),
            PiiEntityRules = new Optional<IReadOnlyDictionary<string, JsonElement>?>(Rules(/*lang=json,strict*/ """{"NOPE":{},"IBAN":"x","CF":{"enabled":"maybe","patterns":"x"},"EMAIL":{"patterns":["/a/","/b/","/c/","/d/","/e/","/f/","/g/","/h/","/i/","/j/","/k/"]},"PHONE":{"patterns":[1,"/(/","%s"]}}""".Replace("%s", new string('a', 301), StringComparison.Ordinal))),
        });

        var result = await validator.ValidateAsync(invalid);
        string[] errors = [.. result.Errors.Select(e => e.PropertyName)];

        string[] expected =
        [
            "default_redaction_mode", "vault_ttl_seconds", "is_ai_enabled", "require_hitl_for_accounting", "require_hitl_for_tax", "require_hitl_for_hr",
            "zero_data_retention_enforced", "allowed_regions.1", "pii_entity_rules.NOPE", "pii_entity_rules.IBAN", "pii_entity_rules.CF.enabled", "pii_entity_rules.CF.patterns",
            "pii_entity_rules.EMAIL.patterns", "pii_entity_rules.PHONE.patterns.0", "pii_entity_rules.PHONE.patterns.1", "pii_entity_rules.PHONE.patterns.2",
        ];
        Assert.Equal(expected.Order().ToArray(), errors.Order().ToArray());
    }

    [Fact]
    public async Task Validator_RequiresRegionsAndRulesWhenTheyAreSent()
    {
        var validator = new UpdatePolicyCommandValidator();

        var emptyRegions = await validator.ValidateAsync(new UpdatePolicyCommand(new PolicyFields { AllowedRegions = new Optional<IReadOnlyList<string>?>([]) }));
        var nullRegions = await validator.ValidateAsync(new UpdatePolicyCommand(new PolicyFields { AllowedRegions = new Optional<IReadOnlyList<string>?>(value: null) }));
        var nullRules = await validator.ValidateAsync(new UpdatePolicyCommand(new PolicyFields { PiiEntityRules = new Optional<IReadOnlyDictionary<string, JsonElement>?>(value: null) }));
        var unknown = await validator.ValidateAsync(new UpdatePolicyCommand(new PolicyFields { DefaultRedactionMode = new Optional<string?>(value: null), VaultTtlSeconds = new Optional<int?>(4000) }));

        Assert.Equal("allowed_regions", Assert.Single(emptyRegions.Errors).PropertyName);
        Assert.Equal("allowed_regions", Assert.Single(nullRegions.Errors).PropertyName);
        Assert.Equal("pii_entity_rules", Assert.Single(nullRules.Errors).PropertyName);
        string[] unknownFields = ["default_redaction_mode", "vault_ttl_seconds"];
        string[] unknownFieldsActual = [.. unknown.Errors.Select(e => e.PropertyName)];
        Assert.Equal(unknownFields, unknownFieldsActual);
    }

    private static Dictionary<string, JsonElement> Rules(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.Clone(), StringComparer.Ordinal);
    }
}
