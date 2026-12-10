// <copyright file="RoutingPolicyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiGovernance.Routing;
using FatturaFacile.Application.AiGovernance.RoutingPolicies;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AiGovernance;

public sealed class RoutingPolicyTests
{
    private readonly AiGovernanceHarness _h = new();

    [Theory]
    [InlineData(null, "ollama", true)]
    [InlineData("", "ollama", true)]
    [InlineData("http://localhost:11434", "ollama", true)]
    [InlineData("http://10.0.0.5:8000", "vllm", true)]
    [InlineData("https://api.example.com/v1", "openai_zdr", true)]
    [InlineData("http://api.example.com", "openai_zdr", false)]
    [InlineData("https://localhost", "openai_zdr", false)]
    [InlineData("https://127.0.0.1", "openai_zdr", false)]
    [InlineData("https://10.1.2.3", "openai_zdr", false)]
    [InlineData("https://172.16.0.1", "openai_zdr", false)]
    [InlineData("https://172.32.0.1", "openai_zdr", true)]
    [InlineData("https://192.168.1.1", "openai_zdr", false)]
    [InlineData("https://0.1.2.3", "openai_zdr", false)]
    [InlineData("https://250.1.2.3", "openai_zdr", false)]
    [InlineData("https://8.8.8.8", "openai_zdr", true)]
    [InlineData("https://[::1]", "openai_zdr", false)]
    [InlineData("https://[::]", "openai_zdr", false)]
    [InlineData("https://[fd00::1]", "openai_zdr", false)]
    [InlineData("https://[fe80::1]", "openai_zdr", false)]
    [InlineData("https://[2001:db8::1]", "openai_zdr", true)]
    [InlineData("https://[::ffff:10.0.0.1]", "openai_zdr", false)]
    [InlineData("http://169.254.169.254/latest", "ollama", false)]
    [InlineData("http://metadata.google.internal", "ollama", false)]
    [InlineData("ftp://example.com", "ollama", false)]
    [InlineData("not a url", "ollama", false)]
    [InlineData("/relative", "ollama", false)]
    [InlineData("https://api.example.com", null, true)]
    [InlineData("http://api.example.com", null, false)]
    public void EndpointRule_AcceptsOnlySafeEndpoints(string? url, string? provider, bool expected) => Assert.Equal(expected, RoutingEndpointRule.IsSafe(url, provider));

    [Fact]
    public void Guard_RefusesALocalFlagOnACloudProviderAndRoutesThatWouldLeakConfidentialData()
    {
        var local = new TenantLlmRoutingPolicy { DataSensitivityClass = DataSensitivityClasses.Confidential, PrimaryProvider = LlmProviders.Ollama, IsSovereignLocal = true };
        var cloudFlag = new TenantLlmRoutingPolicy { PrimaryProvider = LlmProviders.AzureOpenAiChNorth, IsSovereignLocal = true };
        var noRetention = new TenantLlmRoutingPolicy { DataSensitivityClass = DataSensitivityClasses.Confidential, PrimaryProvider = LlmProviders.AzureOpenAiChNorth, RegionCode = RegionCodes.Ch, ZeroDataRetention = false };
        var abroad = new TenantLlmRoutingPolicy { DataSensitivityClass = DataSensitivityClasses.RestrictedHrHealthLegal, PrimaryProvider = LlmProviders.OpenAiZdr, RegionCode = RegionCodes.Us, ZeroDataRetention = true };
        var good = new TenantLlmRoutingPolicy { DataSensitivityClass = DataSensitivityClasses.Confidential, PrimaryProvider = LlmProviders.VertexAiEu, RegionCode = RegionCodes.Eu, ZeroDataRetention = true };

        RoutingPolicyGuard.Assert(local);
        RoutingPolicyGuard.Assert(good);
        Assert.Equal(RoutingPolicyGuard.CloudProviderNotLocalCode, Assert.Throws<BusinessRuleViolationException>(() => RoutingPolicyGuard.Assert(cloudFlag)).Code);
        var leak = Assert.Throws<BusinessRuleViolationException>(() => RoutingPolicyGuard.Assert(noRetention));
        Assert.Equal(RoutingPolicyGuard.UnsafePrimaryRouteCode, leak.Code);
        Assert.Equal(DataSensitivityClasses.Confidential, leak.Parameters!["class"]);
        Assert.Equal(RoutingPolicyGuard.UnsafePrimaryRouteCode, Assert.Throws<BusinessRuleViolationException>(() => RoutingPolicyGuard.Assert(abroad)).Code);
        Assert.Throws<ArgumentNullException>(() => RoutingPolicyGuard.Assert(null!));
    }

    [Fact]
    public void Guard_ChecksTheFallbackWithTheSameRules()
    {
        var unsafeFallback = new TenantLlmRoutingPolicy { DataSensitivityClass = DataSensitivityClasses.Confidential, PrimaryProvider = LlmProviders.Ollama, IsSovereignLocal = true, FallbackProvider = LlmProviders.OpenAiZdr, FallbackZeroDataRetention = true };
        var safeFallback = new TenantLlmRoutingPolicy { DataSensitivityClass = DataSensitivityClasses.Confidential, PrimaryProvider = LlmProviders.Ollama, IsSovereignLocal = true, FallbackProvider = LlmProviders.VertexAiEu, FallbackZeroDataRetention = true };
        var localFallback = new TenantLlmRoutingPolicy { DataSensitivityClass = DataSensitivityClasses.Confidential, PrimaryProvider = LlmProviders.Ollama, IsSovereignLocal = true, FallbackProvider = LlmProviders.Vllm };
        var regionGiven = new TenantLlmRoutingPolicy { DataSensitivityClass = DataSensitivityClasses.Confidential, PrimaryProvider = LlmProviders.Ollama, IsSovereignLocal = true, FallbackProvider = LlmProviders.OpenAiZdr, FallbackRegionCode = RegionCodes.Ch, FallbackZeroDataRetention = true };

        Assert.Equal(RoutingPolicyGuard.UnsafeFallbackRouteCode, Assert.Throws<BusinessRuleViolationException>(() => RoutingPolicyGuard.Assert(unsafeFallback)).Code);
        RoutingPolicyGuard.Assert(safeFallback);
        RoutingPolicyGuard.Assert(localFallback);
        RoutingPolicyGuard.Assert(regionGiven);
    }

    [Fact]
    public async Task Create_CompletesALocalRuleAndStoresTheKeyProtected()
    {
        var handler = new CreateRoutingPolicyCommandHandler(_h.Routing, _h.Vault, _h.UnitOfWork.Object);
        var command = Create(DataSensitivityClasses.Internal, LlmProviders.Ollama) with
        {
            ApiKey = new Optional<string?>("sk-secret"),
            TemperatureCap = new Optional<decimal?>(0.555m),
            MaxTokensPerRequest = new Optional<int?>(2048),
            EndpointUrl = new Optional<string?>("http://localhost:11434"),
        };

        var dto = await handler.Handle(command, default);

        var stored = Assert.Single(_h.Routing.Added);
        Assert.Equal(1, _h.Saves);
        Assert.Equal("enc:sk-secret", stored.EncryptedApiKey);
        Assert.True(dto.HasApiKey);
        Assert.True(dto.IsSovereignLocal);
        Assert.Equal("CH", dto.RegionCode);
        Assert.False(dto.ZeroDataRetention);
        Assert.True(dto.IsActive);
        Assert.True(dto.IsSovereign);
        Assert.Equal(0.56m, dto.TemperatureCap);
        Assert.Equal(2048, dto.MaxTokensPerRequest);
        Assert.Equal("model-1", dto.ModelName);
        Assert.Null(dto.FallbackProvider);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Create_CompletesACloudRuleWithTheRegionOfTheProviderAndTheFallbackRegion()
    {
        var handler = new CreateRoutingPolicyCommandHandler(_h.Routing, _h.Vault, _h.UnitOfWork.Object);
        var command = Create(DataSensitivityClasses.Confidential, LlmProviders.AzureOpenAiChNorth) with
        {
            ZeroDataRetention = new Optional<bool?>(true),
            FeatureModule = new Optional<string?>(FeatureCodes.Copilot),
            FallbackProvider = new Optional<string?>(LlmProviders.VertexAiEu),
            FallbackZeroDataRetention = new Optional<bool?>(true),
            FallbackModelName = new Optional<string?>("gemini"),
            FallbackEndpointUrl = new Optional<string?>("https://eu.example.com"),
        };

        var dto = await handler.Handle(command, default);

        Assert.False(dto.IsSovereignLocal);
        Assert.Equal("CH", dto.RegionCode);
        Assert.Equal("EU", dto.FallbackRegionCode);
        Assert.Equal("copilot", dto.FeatureModule);
        Assert.Equal("gemini", dto.FallbackModelName);
        Assert.True(dto.IsSovereign);
        Assert.False(dto.HasApiKey);
    }

    [Fact]
    public async Task Create_RefusesAnUnsafeRuleAndStoresNothing()
    {
        var handler = new CreateRoutingPolicyCommandHandler(_h.Routing, _h.Vault, _h.UnitOfWork.Object);

        var unsafePrimary = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(Create(DataSensitivityClasses.Confidential, LlmProviders.AzureOpenAiChNorth), default));
        var cloudFlag = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(Create(DataSensitivityClasses.Public, LlmProviders.OpenAiZdr) with { IsSovereignLocal = new Optional<bool?>(true) }, default));

        Assert.Equal("unsafe_primary_route", unsafePrimary.Code);
        Assert.Equal("cloud_provider_not_local", cloudFlag.Code);
        Assert.Empty(_h.Routing.Added);
        Assert.Equal(0, _h.Saves);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsThatWereSentAndKeepsTheStoredKey()
    {
        var rule = _h.AddRule(r =>
        {
            r.EncryptedApiKey = "enc:old";
            r.ModelName = "keep";
            r.TemperatureCap = 0.5m;
        });
        var handler = new UpdateRoutingPolicyCommandHandler(_h.RoutingCatalogue, _h.Vault, _h.UnitOfWork.Object);

        var dto = await handler.Handle(new UpdateRoutingPolicyCommand { Id = rule.Id, IsActive = new Optional<bool?>(false), ApiKey = new Optional<string?>(string.Empty), MaxTokensPerRequest = new Optional<int?>(100) }, default);
        var rotated = await handler.Handle(new UpdateRoutingPolicyCommand { Id = rule.Id, ApiKey = new Optional<string?>("new") }, default);
        var untouched = await handler.Handle(new UpdateRoutingPolicyCommand { Id = rule.Id }, default);

        Assert.False(dto.IsActive);
        Assert.Equal("keep", dto.ModelName);
        Assert.Equal(100, dto.MaxTokensPerRequest);
        Assert.Equal(0.5m, dto.TemperatureCap);
        Assert.True(dto.HasApiKey);
        Assert.Equal("enc:new", rule.EncryptedApiKey);
        Assert.True(rotated.HasApiKey);
        Assert.False(untouched.IsActive);
        Assert.Equal(3, _h.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Update_SetsTheNullableFieldsAndCompletesAnUnsetRegionAndLocalFlag()
    {
        var rule = _h.AddRule(r =>
        {
            r.PrimaryProvider = LlmProviders.VertexAiEu;
            r.RegionCode = RegionCodes.Ch;
            r.IsSovereignLocal = false;
            r.ZeroDataRetention = true;
            r.FeatureModule = FeatureCodes.Ocr;
            r.EndpointUrl = "https://old.example.com";
        });
        var handler = new UpdateRoutingPolicyCommandHandler(_h.RoutingCatalogue, _h.Vault, _h.UnitOfWork.Object);

        var dto = await handler.Handle(
            new UpdateRoutingPolicyCommand
            {
                Id = rule.Id,
                RegionCode = new Optional<string?>(value: null),
                IsSovereignLocal = new Optional<bool?>(value: null),
                FeatureModule = new Optional<string?>(value: null),
                EndpointUrl = new Optional<string?>(value: null),
                FallbackProvider = new Optional<string?>(LlmProviders.AnthropicEu),
            },
            default);

        Assert.Equal("EU", dto.RegionCode);
        Assert.False(dto.IsSovereignLocal);
        Assert.Null(dto.FeatureModule);
        Assert.Null(dto.EndpointUrl);
        Assert.Equal("anthropic_eu", dto.FallbackProvider);
        Assert.Equal("EU", dto.FallbackRegionCode);
    }

    [Fact]
    public async Task Update_RefusesAnUnsafeChangeAndFailsWith404ForAnUnknownRule()
    {
        var rule = _h.AddRule(r => r.DataSensitivityClass = DataSensitivityClasses.Confidential);
        var handler = new UpdateRoutingPolicyCommandHandler(_h.RoutingCatalogue, _h.Vault, _h.UnitOfWork.Object);

        var unsafeChange = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(
            new UpdateRoutingPolicyCommand { Id = rule.Id, PrimaryProvider = new Optional<string?>(LlmProviders.OpenAiZdr), IsSovereignLocal = new Optional<bool?>(false), RegionCode = new Optional<string?>(RegionCodes.Us) },
            default));

        Assert.Equal("unsafe_primary_route", unsafeChange.Code);
        Assert.Equal(0, _h.Saves);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new UpdateRoutingPolicyCommand { Id = Guid.NewGuid() }, default));
    }

    [Fact]
    public async Task Delete_RemovesTheRuleAndFailsWith404ForAnUnknownOne()
    {
        var rule = _h.AddRule();
        var handler = new DeleteRoutingPolicyCommandHandler(_h.RoutingCatalogue, _h.Routing, _h.UnitOfWork.Object);

        Assert.True(await handler.Handle(new DeleteRoutingPolicyCommand(rule.Id), default));

        Assert.Empty(_h.Routing.Items);
        Assert.Equal(1, _h.Saves);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteRoutingPolicyCommand(rule.Id), default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Get_ReadsARuleOrFailsWith404()
    {
        var rule = _h.AddRule(r => r.EncryptedApiKey = "enc:k");
        var handler = new GetRoutingPolicyQueryHandler(_h.RoutingCatalogue);

        var dto = await handler.Handle(new GetRoutingPolicyQuery(rule.Id), default);

        Assert.Equal(rule.Id, dto.Id);
        Assert.True(dto.HasApiKey);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetRoutingPolicyQuery(Guid.NewGuid()), default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
        Assert.Throws<ArgumentNullException>(() => RoutingPolicyDto.From(null!));
    }

    [Fact]
    public async Task List_AddsTheBaselineOnceAndFiltersTheRules()
    {
        var handler = new ListRoutingPoliciesQueryHandler(_h.Provider, _h.Routing, _h.UnitOfWork.Object);

        var all = await handler.Handle(new ListRoutingPoliciesQuery(null, null, null), default);
        var again = await handler.Handle(new ListRoutingPoliciesQuery(null, null, null), default);
        var internalRules = await handler.Handle(new ListRoutingPoliciesQuery(DataSensitivityClasses.Internal, null, null), default);
        var inactive = await handler.Handle(new ListRoutingPoliciesQuery(null, null, "false"), default);
        var active = await handler.Handle(new ListRoutingPoliciesQuery(null, null, "true"), default);
        var feature = await handler.Handle(new ListRoutingPoliciesQuery(null, FeatureCodes.Ocr, "junk"), default);

        Assert.Equal(6, all.Count);
        Assert.Equal(6, again.Count);
        string[] classes = ["confidential", "internal", "internal", "public", "public", "restricted_hr_health_legal"];
        string[] classesActual = [.. all.Select(r => r.DataSensitivityClass)];
        Assert.Equal(classes, classesActual);
        Assert.Equal(2, internalRules.Count);
        Assert.Equal(2, inactive.Count);
        Assert.All(inactive, r => Assert.Equal("azure_openai_ch_north", r.PrimaryProvider));
        Assert.Equal(4, active.Count);
        Assert.All(active, r => Assert.True(r.IsSovereignLocal && r.ZeroDataRetention));
        Assert.Empty(feature);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task List_DoesNotRecreateTheBaselineForACompanyThatHadRules()
    {
        _h.EverHadRoutingRules = true;
        var handler = new ListRoutingPoliciesQueryHandler(_h.Provider, _h.Routing, _h.UnitOfWork.Object);

        Assert.Empty(await handler.Handle(new ListRoutingPoliciesQuery(null, null, null), default));
        Assert.Empty(_h.Routing.Added);
    }

    [Fact]
    public async Task Presets_AreAddedToTheCompanyThatNeverHadRulesAndOnlyOnce()
    {
        await _h.Presets.EnsureAsync(default);
        await _h.Presets.EnsureAsync(default);

        Assert.Equal(6, _h.Routing.Added.Count);
        var local = _h.Routing.Added.Where(r => r.IsActive).ToList();
        Assert.Equal(4, local.Count);
        Assert.All(local, r =>
        {
            Assert.Equal(LlmProviders.Ollama, r.PrimaryProvider);
            Assert.Equal(RoutingPresets.LocalModel, r.ModelName);
            Assert.Equal(RoutingPresets.LocalEndpoint, r.EndpointUrl);
        });
        var cloud = _h.Routing.Added.Where(r => !r.IsActive).ToList();
        Assert.Equal(2, cloud.Count);
        Assert.All(cloud, r =>
        {
            Assert.Equal(LlmProviders.AzureOpenAiChNorth, r.PrimaryProvider);
            Assert.Equal(RoutingPresets.CloudModel, r.ModelName);
            Assert.Equal(RoutingPresets.CloudEndpoint, r.EndpointUrl);
            Assert.True(r.ZeroDataRetention);
            Assert.False(r.IsSovereignLocal);
        });
        Assert.Equal([DataSensitivityClasses.Public, DataSensitivityClasses.Internal], Classes(cloud));
    }

    [Fact]
    public async Task PolicyProvider_AddsThePresetsTogetherWithTheDefaults()
    {
        _ = await _h.Provider.ForTenantAsync(default);

        Assert.Equal(6, _h.Routing.Added.Count);
        Assert.Single(_h.Policies.Added);
    }

    [Fact]
    public async Task Test_ProbesThePrimaryRouteAndTheFallbackAndReportsTheOutcome()
    {
        var rule = _h.AddRule(r =>
        {
            r.EncryptedApiKey = "enc:sk";
            r.FallbackProvider = LlmProviders.VertexAiEu;
            r.FallbackModelName = "gemini";
        });
        var plain = _h.AddRule();
        var probe = new Mock<IRoutingProbe>();
        probe.Setup(p => p.ProbeAsync(It.Is<ResolvedRoute>(route => !route.IsFallback), "sk", It.IsAny<CancellationToken>())).ReturnsAsync(new RouteProbeOutcome(Ok: true, 42, null));
        probe.Setup(p => p.ProbeAsync(It.Is<ResolvedRoute>(route => route.IsFallback), "sk", It.IsAny<CancellationToken>())).ReturnsAsync(new RouteProbeOutcome(Ok: false, 7, "timeout"));
        probe.Setup(p => p.ProbeAsync(It.IsAny<ResolvedRoute>(), null, It.IsAny<CancellationToken>())).ReturnsAsync(new RouteProbeOutcome(Ok: true, 5, null));
        var handler = new TestRoutingPolicyCommandHandler(_h.RoutingCatalogue, probe.Object, _h.Vault);

        var both = await handler.Handle(new TestRoutingPolicyCommand(rule.Id), default);
        var single = await handler.Handle(new TestRoutingPolicyCommand(plain.Id), default);

        Assert.False(both.Ok);
        string[] which = [.. both.Results.Select(r => r.Which)];
        Assert.Equal(["primary", "fallback"], which);
        Assert.Equal(42, both.Results[0].LatencyMs);
        Assert.Null(both.Results[0].Error);
        Assert.False(both.Results[1].Ok);
        Assert.Null(both.Results[1].LatencyMs);
        Assert.Equal("timeout", both.Results[1].Error);
        Assert.Equal("gemini", both.Results[1].Model);
        Assert.Equal("vertex_ai_eu", both.Results[1].Provider);
        Assert.True(single.Ok);
        Assert.Single(single.Results);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new TestRoutingPolicyCommand(Guid.NewGuid()), default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public void Router_BuildsThePrimaryAndTheFallbackRoutesOfARule()
    {
        var rule = _h.AddRule(r =>
        {
            r.EndpointUrl = "http://localhost:11434";
            r.MaxTokensPerRequest = 1000;
            r.TemperatureCap = 0.7m;
        });
        var withFallback = _h.AddRule(r =>
        {
            r.FallbackProvider = LlmProviders.AnthropicEu;
            r.FallbackModelName = "claude";
            r.FallbackEndpointUrl = "https://eu.example.com";
            r.FallbackRegionCode = RegionCodes.Ch;
            r.FallbackZeroDataRetention = true;
        });

        var primary = SovereignRouter.PrimaryRoute(rule);
        var sameProvider = SovereignRouter.FallbackRoute(rule);
        var fallback = SovereignRouter.FallbackRoute(withFallback);

        Assert.Equal((rule.Id, "ollama", "llama3", "CH", true, true, 1000, 0.7m, false), (primary.RoutingPolicyId, primary.Provider, primary.Model, primary.Region, primary.SovereignLocal, primary.ZeroDataRetention, primary.MaxTokens, primary.TemperatureCap, primary.IsFallback));
        Assert.True(sameProvider.IsFallback);
        Assert.Equal("llama3", sameProvider.Model);
        Assert.Equal("CH", sameProvider.Region);
        Assert.True(sameProvider.SovereignLocal);
        Assert.False(sameProvider.ZeroDataRetention);
        Assert.Equal(("anthropic_eu", "claude", "https://eu.example.com", "CH", false, true, true), (fallback.Provider, fallback.Model, fallback.Endpoint, fallback.Region, fallback.SovereignLocal, fallback.ZeroDataRetention, fallback.IsFallback));
        Assert.Throws<ArgumentNullException>(() => SovereignRouter.PrimaryRoute(null!));
        Assert.Throws<ArgumentNullException>(() => SovereignRouter.FallbackRoute(null!));
    }

    [Fact]
    public async Task Router_PrefersTheRuleOfTheFeatureSkipsInactiveAndNonCompliantRulesAndFailsClosed()
    {
        var policy = new TenantAiPolicy { AllowedRegions = ["CH", "EU"] };
        var general = _h.AddRule();
        var specific = _h.AddRule(r =>
        {
            r.FeatureModule = FeatureCodes.Copilot;
            r.PrimaryProvider = LlmProviders.AzureOpenAiChNorth;
            r.IsSovereignLocal = false;
            r.ZeroDataRetention = false;
        });
        _ = _h.AddRule(r =>
        {
            r.FeatureModule = FeatureCodes.Rag;
            r.IsActive = false;
        });
        _ = _h.AddRule(r =>
        {
            r.FeatureModule = FeatureCodes.Ocr;
            r.PrimaryProvider = LlmProviders.OpenAiZdr;
            r.RegionCode = RegionCodes.Us;
            r.IsSovereignLocal = false;
        });

        var copilot = await _h.Router.ResolveAsync(policy, DataSensitivityClasses.Internal, FeatureCodes.Copilot, default);
        var ocr = await _h.Router.ResolveAsync(policy, DataSensitivityClasses.Internal, FeatureCodes.Ocr, default);
        var rag = await _h.Router.ResolveAsync(policy, DataSensitivityClasses.Internal, FeatureCodes.Rag, default);
        var none = await _h.Router.ResolveAsync(policy, DataSensitivityClasses.Confidential, FeatureCodes.Copilot, default);
        var enforced = await _h.Router.ResolveAsync(new TenantAiPolicy { ZeroDataRetentionEnforced = true }, DataSensitivityClasses.Internal, FeatureCodes.Copilot, default);

        Assert.Equal(specific.Id, copilot!.RoutingPolicyId);
        Assert.Equal(general.Id, ocr!.RoutingPolicyId);
        Assert.Equal(general.Id, rag!.RoutingPolicyId);
        Assert.Null(none);
        Assert.Equal(general.Id, enforced!.RoutingPolicyId);
        Assert.Equal(specific.Id, (await _h.Router.ResolveAsync(new TenantAiPolicy(), DataSensitivityClasses.Internal, FeatureCodes.Copilot, default))!.RoutingPolicyId);
    }

    [Fact]
    public async Task Router_PreviewsTheRouteOrTheReasonThereIsNone()
    {
        var policy = new TenantAiPolicy();
        _ = _h.AddRule();

        var allowed = await _h.Router.PreviewAsync(policy, DataSensitivityClasses.Internal, FeatureCodes.Copilot, default);
        var refused = await _h.Router.PreviewAsync(policy, DataSensitivityClasses.RestrictedHrHealthLegal, FeatureCodes.Copilot, default);

        Assert.True(allowed.Allowed);
        Assert.Null(allowed.Reason);
        Assert.Equal("ollama", allowed.Route!.Provider);
        Assert.True(allowed.Route.IsSovereign);
        Assert.False(allowed.Route.IsFallback);
        Assert.False(refused.Allowed);
        Assert.Equal(SovereignRouter.NoSovereignRoute, refused.Reason);
        Assert.Null(refused.Route);
        Assert.Throws<ArgumentNullException>(() => SovereignRouter.IsCompliant(null!, "internal", SovereignRouter.PrimaryRoute(new TenantLlmRoutingPolicy())));
        Assert.Throws<ArgumentNullException>(() => SovereignRouter.IsCompliant(policy, "internal", null!));
    }

    [Fact]
    public void Route_IsSovereignWhenLocalOrInASovereignRegionWithZeroDataRetention()
    {
        static ResolvedRoute Route(bool local, bool zdr, string region) => new(Guid.NewGuid(), "p", "m", null, region, local, zdr, 1, 1m);

        Assert.True(Route(local: true, zdr: false, "US").IsSovereign);
        Assert.True(Route(local: false, zdr: true, "EU").IsSovereign);
        Assert.False(Route(local: false, zdr: true, "US").IsSovereign);
        Assert.False(Route(local: false, zdr: false, "CH").IsSovereign);
        Assert.Equal("m", Route(local: false, zdr: false, "CH").Describe().Model);
    }

    [Fact]
    public void Fields_RefuseNullArguments()
    {
        var fields = new CreateRoutingPolicyCommand();

        Assert.Throws<ArgumentNullException>(() => fields.ApplyTo(null!, isCreate: true, _h.Vault));
        Assert.Throws<ArgumentNullException>(() => fields.ApplyTo(new TenantLlmRoutingPolicy(), isCreate: true, null!));
    }

    [Fact]
    public async Task Validators_ReportTheFieldsOfACreateAndAnUpdate()
    {
        var create = new CreateRoutingPolicyCommandValidator();
        var update = new UpdateRoutingPolicyCommandValidator();
        var longText = new string('x', 501);

        Assert.True((await create.ValidateAsync(Create("internal", "ollama"))).IsValid);
        Assert.True((await update.ValidateAsync(new UpdateRoutingPolicyCommand())).IsValid);
        var missing = await create.ValidateAsync(new CreateRoutingPolicyCommand());
        Assert.Equal(["data_sensitivity_class", "model_name", "primary_provider"], Fields(missing));
        var wrong = await create.ValidateAsync(new CreateRoutingPolicyCommand
        {
            DataSensitivityClass = new Optional<string?>("secret"),
            FeatureModule = new Optional<string?>("all"),
            PrimaryProvider = new Optional<string?>("gpt"),
            FallbackProvider = new Optional<string?>("gpt"),
            ModelName = new Optional<string?>(new string('m', 121)),
            EndpointUrl = new Optional<string?>("ftp://x"),
            RegionCode = new Optional<string?>("MARS"),
            FallbackModelName = new Optional<string?>(new string('m', 121)),
            FallbackEndpointUrl = new Optional<string?>("http://cloud.example.com"),
            FallbackRegionCode = new Optional<string?>("MARS"),
            ApiKey = new Optional<string?>(longText),
            IsSovereignLocal = new Optional<bool?>(value: null),
            ZeroDataRetention = new Optional<bool?>(value: null),
            FallbackZeroDataRetention = new Optional<bool?>(value: null),
            IsActive = new Optional<bool?>(value: null),
            MaxTokensPerRequest = new Optional<int?>(15),
            TemperatureCap = new Optional<decimal?>(2.5m),
        });
        var fields = Fields(wrong);
        string[] expected =
        [
            "api_key", "data_sensitivity_class", "endpoint_url", "fallback_endpoint_url", "fallback_model_name", "fallback_provider", "fallback_region_code",
            "fallback_zero_data_retention", "feature_module", "is_active", "is_sovereign_local", "max_tokens_per_request", "model_name", "primary_provider",
            "region_code", "temperature_cap", "zero_data_retention",
        ];
        Assert.Equal(expected, fields);
        var nulls = await update.ValidateAsync(new UpdateRoutingPolicyCommand { DataSensitivityClass = new Optional<string?>(value: null), PrimaryProvider = new Optional<string?>(value: null), ModelName = new Optional<string?>(value: null), MaxTokensPerRequest = new Optional<int?>(200_001), TemperatureCap = new Optional<decimal?>(-0.1m) });
        Assert.Equal(["data_sensitivity_class", "max_tokens_per_request", "model_name", "primary_provider", "temperature_cap"], Fields(nulls));
        var local = await create.ValidateAsync(Create("internal", "ollama") with { EndpointUrl = new Optional<string?>("http://localhost:11434"), FallbackProvider = new Optional<string?>("vllm"), FallbackEndpointUrl = new Optional<string?>("http://10.0.0.2:8000") });
        Assert.True(local.IsValid);
        var query = new ListRoutingPoliciesQueryValidator();
        Assert.True((await query.ValidateAsync(new ListRoutingPoliciesQuery("internal", "ocr", "true"))).IsValid);
        Assert.True((await query.ValidateAsync(new ListRoutingPoliciesQuery(null, null, null))).IsValid);
        var badQuery = await query.ValidateAsync(new ListRoutingPoliciesQuery("secret", "all", "maybe"));
        Assert.Equal(["data_sensitivity_class", "feature_module", "is_active"], Fields(badQuery));
    }

    private static CreateRoutingPolicyCommand Create(string dataClass, string provider) =>
        new()
        {
            DataSensitivityClass = new Optional<string?>(dataClass),
            PrimaryProvider = new Optional<string?>(provider),
            ModelName = new Optional<string?>("model-1"),
        };

    private static string[] Classes(IEnumerable<TenantLlmRoutingPolicy> rules) => [.. rules.Select(r => r.DataSensitivityClass)];

    private static string[] Fields(FluentValidation.Results.ValidationResult result) => [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
