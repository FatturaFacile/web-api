// <copyright file="AiOrchestratorPrimitivesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.AiOrchestrator;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.AiOrchestrator;

public sealed class AiOrchestratorPrimitivesTests
{
    [Theory]
    [InlineData(OrchestratorProviders.LocalOllama, true, false, true, "http://localhost:11434")]
    [InlineData(OrchestratorProviders.LocalVllm, true, false, true, "http://localhost:8000")]
    [InlineData(OrchestratorProviders.OpenAi, false, true, true, "https://api.openai.com/v1")]
    [InlineData(OrchestratorProviders.GoogleGemini, false, true, true, "https://generativelanguage.googleapis.com")]
    [InlineData(OrchestratorProviders.GitHubCopilotModels, false, true, true, "https://models.github.ai/inference")]
    [InlineData(OrchestratorProviders.AnthropicClaude, false, true, false, "https://api.anthropic.com")]
    public void Providers_DescribeThemselves(string provider, bool local, bool key, bool embeddings, string endpoint)
    {
        Assert.True(OrchestratorProviders.IsKnown(provider));
        Assert.Equal(local, OrchestratorProviders.IsLocal(provider));
        Assert.Equal(!local, OrchestratorProviders.IsCloud(provider));
        Assert.Equal(key, OrchestratorProviders.RequiresApiKey(provider));
        Assert.Equal(embeddings, OrchestratorProviders.SupportsEmbeddings(provider));
        Assert.Equal(endpoint, OrchestratorProviders.DefaultEndpoint(provider));
    }

    [Fact]
    public void Providers_RefuseUnknownNames()
    {
        Assert.False(OrchestratorProviders.IsKnown("Nope"));
        Assert.False(OrchestratorProviders.IsKnown(null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => OrchestratorProviders.DefaultEndpoint("Nope"));
    }

    [Fact]
    public void Catalogues_KnowTheirValues()
    {
        Assert.True(TaskCapabilities.IsKnown(TaskCapabilities.ChatCopilot));
        Assert.False(TaskCapabilities.IsKnown("Nope"));
        Assert.False(TaskCapabilities.IsKnown(null));
        Assert.True(TaskCapabilities.IsEmbedding(TaskCapabilities.TextEmbeddingsRag));
        Assert.False(TaskCapabilities.IsEmbedding(TaskCapabilities.ChatCopilot));
        Assert.True(DataResidencyModes.IsKnown(DataResidencyModes.EuChRegionOnly));
        Assert.False(DataResidencyModes.IsKnown("Nope"));
        Assert.True(BudgetCurrencies.IsKnown("EUR"));
        Assert.False(BudgetCurrencies.IsKnown("GBP"));
        Assert.False(BudgetCurrencies.IsKnown(null));
    }

    [Theory]
    [InlineData(DataResidencyModes.CloudAllowed, OrchestratorProviders.OpenAi, null, true)]
    [InlineData(DataResidencyModes.EuChRegionOnly, OrchestratorProviders.OpenAi, null, false)]
    [InlineData(DataResidencyModes.EuChRegionOnly, OrchestratorProviders.OpenAi, " ", false)]
    [InlineData(DataResidencyModes.EuChRegionOnly, OrchestratorProviders.OpenAi, "https://eu.example", true)]
    [InlineData(DataResidencyModes.EuChRegionOnly, OrchestratorProviders.LocalOllama, null, true)]
    [InlineData(DataResidencyModes.StrictLocalOnPremiseOnly, OrchestratorProviders.OpenAi, "https://eu.example", false)]
    [InlineData(DataResidencyModes.StrictLocalOnPremiseOnly, OrchestratorProviders.LocalVllm, null, true)]
    [InlineData("Unknown", OrchestratorProviders.LocalVllm, null, false)]
    public void Residency_AllowsProvidersAsTheLaravelEnumDoes(string mode, string provider, string? endpoint, bool allowed)
        => Assert.Equal(allowed, DataResidencyModes.Allows(mode, provider, endpoint));

    [Fact]
    public void Defaults_ServeLocalModelsPresetsAndConversions()
    {
        Assert.Equal("nomic-embed-text", OrchestratorDefaults.LocalModel(TaskCapabilities.TextEmbeddingsRag));
        Assert.Equal("llama3.3:70b", OrchestratorDefaults.LocalModel("Unknown"));
        Assert.Contains("gpt-4o", OrchestratorDefaults.ModelPresets(OrchestratorProviders.OpenAi));
        Assert.Empty(OrchestratorDefaults.ModelPresets("Unknown"));
        Assert.Equal(10m, OrchestratorDefaults.Convert(10m, "CHF", "CHF"));
        Assert.Equal(8.8m, OrchestratorDefaults.Convert(10m, "USD", "CHF"));
        Assert.Equal(10m, OrchestratorDefaults.Convert(8.8m, "CHF", "USD"));
        Assert.Equal(7m, OrchestratorDefaults.Convert(7m, "XXX", "CHF"));
        Assert.Equal(7m, OrchestratorDefaults.Convert(7m, "CHF", "XXX"));
    }

    [Theory]
    [InlineData(null, OrchestratorProviders.OpenAi)]
    [InlineData("", OrchestratorProviders.OpenAi)]
    [InlineData("  ", OrchestratorProviders.OpenAi)]
    [InlineData("http://localhost:11434", OrchestratorProviders.LocalOllama)]
    [InlineData("https://api.example.com/v1", OrchestratorProviders.OpenAi)]
    [InlineData("https://[2001:db8::1]/x", OrchestratorProviders.OpenAi)]
    public void EndpointGuard_AcceptsSafeAndEmptyEndpoints(string? url, string provider)
        => EndpointUrlGuard.AssertValid(url, provider);

    [Theory]
    [InlineData("http://api.example.com", OrchestratorProviders.OpenAi)]
    [InlineData("ftp://api.example.com", OrchestratorProviders.LocalOllama)]
    [InlineData("https://u:p@api.example.com", OrchestratorProviders.OpenAi)]
    [InlineData("https://169.254.169.254", OrchestratorProviders.OpenAi)]
    [InlineData("http://169.254.1.1", OrchestratorProviders.LocalOllama)]
    [InlineData("https://[fe80::1]", OrchestratorProviders.OpenAi)]
    [InlineData("https://[fd00:ec2::254]", OrchestratorProviders.OpenAi)]
    [InlineData("relative/path", OrchestratorProviders.OpenAi)]
    public void EndpointGuard_RefusesUnsafeEndpoints(string url, string provider)
    {
        var failure = Assert.Throws<BusinessRuleViolationException>(() => EndpointUrlGuard.AssertValid(url, provider));

        Assert.Equal(AiOrchestratorErrors.EndpointInvalid, failure.Code);
    }

    [Fact]
    public void EndpointGuard_RefusesAnEndpointLongerThanTheColumn()
    {
        var url = "https://example.com/" + new string('a', TenantAiProviderRouting.EndpointMaxLength);

        _ = Assert.Throws<BusinessRuleViolationException>(() => EndpointUrlGuard.AssertValid(url, OrchestratorProviders.OpenAi));
    }

    [Fact]
    public void KeyVault_ProtectsOpensAndMasksKeys()
    {
        var protector = new Mock<ISecretProtector>();
        _ = protector.Setup(p => p.Protect(It.IsAny<string>())).Returns<string>(plain => "enc:" + plain);
        _ = protector.Setup(p => p.Unprotect(It.IsAny<string>())).Returns<string>(stored => stored["enc:".Length..]);
        var vault = new RoutingKeyVault(protector.Object);

        Assert.Equal("enc:sk-abcd-1234", vault.Protect("sk-abcd-1234"));
        Assert.Equal("sk-abcd-1234", vault.Open("enc:sk-abcd-1234"));
        Assert.Equal("1234", vault.LastFour("enc:sk-abcd-1234"));
        Assert.Equal("abc", vault.LastFour("enc:abc"));
        Assert.Null(vault.Open(null));
        Assert.Null(vault.Open(string.Empty));
        Assert.Null(vault.LastFour(null));
        Assert.Null(vault.LastFour("enc:"));
    }

    [Fact]
    public void KeyVault_TreatsAnUnreadableKeyAsMissing()
    {
        var protector = new Mock<ISecretProtector>();
        _ = protector.Setup(p => p.Unprotect(It.IsAny<string>())).Throws<CryptographicException>();
        var vault = new RoutingKeyVault(protector.Object);

        Assert.Null(vault.Open("garbage"));
        Assert.Null(vault.LastFour("garbage"));
    }

    [Fact]
    public void Bootstrapper_BuildsInactiveLocalPoliciesThatInheritTheCompanySettings()
    {
        var sibling = new TenantAiProviderRouting(TaskCapabilities.ChatCopilot, OrchestratorProviders.OpenAi, "gpt-4o")
        {
            DataResidencyMode = DataResidencyModes.EuChRegionOnly,
            EnablePiiScrubbingBeforeCloudCall = false,
            MonthlyTokenBudgetCapAmount = 25m,
            BudgetCurrency = BudgetCurrencies.Eur,
            DegradeToLocalOnBudgetExceeded = false,
        };

        var inherited = RoutingPolicyBootstrapper.Create(TaskCapabilities.DocumentVisionOcr, sibling);
        var fresh = RoutingPolicyBootstrapper.Create(TaskCapabilities.ChatCopilot, sibling: null);

        Assert.Equal("qwen2.5vl:7b", inherited.ModelIdentifier);
        Assert.Equal(OrchestratorProviders.LocalOllama, inherited.PrimaryProvider);
        Assert.False(inherited.IsActive);
        Assert.Equal(DataResidencyModes.EuChRegionOnly, inherited.DataResidencyMode);
        Assert.False(inherited.EnablePiiScrubbingBeforeCloudCall);
        Assert.Equal(25m, inherited.MonthlyTokenBudgetCapAmount);
        Assert.Equal(BudgetCurrencies.Eur, inherited.BudgetCurrency);
        Assert.False(inherited.DegradeToLocalOnBudgetExceeded);
        Assert.Equal(DataResidencyModes.CloudAllowed, fresh.DataResidencyMode);
        Assert.True(fresh.EnablePiiScrubbingBeforeCloudCall);
        Assert.Null(fresh.MonthlyTokenBudgetCapAmount);
        Assert.Equal(BudgetCurrencies.Chf, fresh.BudgetCurrency);
        Assert.True(fresh.DegradeToLocalOnBudgetExceeded);
    }

    [Fact]
    public void Entities_RefuseBlankIdentity()
    {
        _ = Assert.Throws<ArgumentException>(() => new TenantAiProviderRouting(" ", "OpenAi", "m"));
        _ = Assert.Throws<ArgumentException>(() => new TenantAiProviderRouting("ChatCopilot", " ", "m"));
        _ = Assert.Throws<ArgumentException>(() => new TenantAiProviderRouting("ChatCopilot", "OpenAi", " "));
        _ = Assert.Throws<ArgumentException>(() => new AiInvocationTelemetry(" ", "OpenAi", "m", "Success"));
        _ = Assert.Throws<ArgumentException>(() => new AiInvocationTelemetry("ChatCopilot", " ", "m", "Success"));
        _ = Assert.Throws<ArgumentException>(() => new AiInvocationTelemetry("ChatCopilot", "OpenAi", " ", "Success"));
        _ = Assert.Throws<ArgumentException>(() => new AiInvocationTelemetry("ChatCopilot", "OpenAi", "m", " "));
    }

    [Fact]
    public void Errors_CarryTheirCodesAndParameters()
    {
        Assert.Equal(AiOrchestratorErrors.ResidencyBlocked, AiOrchestratorErrors.Residency("OpenAi", "Strict").Code);
        Assert.Equal(AiOrchestratorErrors.ResidencyConflicts, AiOrchestratorErrors.Conflicts("Strict", "ChatCopilot").Code);
        Assert.Equal(AiOrchestratorErrors.BudgetCapInvalid, AiOrchestratorErrors.BudgetCap().Code);
        Assert.Equal(AiOrchestratorErrors.CapabilityNotSupported, AiOrchestratorErrors.NotSupported("TextEmbeddingsRag", "AnthropicClaude").Code);
        Assert.Equal(AiOrchestratorErrors.ApiKeyRequired, AiOrchestratorErrors.KeyRequired("OpenAi").Code);
        Assert.Equal(AiOrchestratorErrors.FallbackSameAsPrimary, AiOrchestratorErrors.SameAsPrimary().Code);
        Assert.Equal(AiOrchestratorErrors.RoutingPolicyMissing, AiOrchestratorErrors.PolicyMissing("ChatCopilot").Code);
    }
}
