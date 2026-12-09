// <copyright file="UnifiedAiOrchestratorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Application.AiOrchestrator.Orchestration;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.AiOrchestrator;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application.AiOrchestrator;

public sealed class UnifiedAiOrchestratorTests
{
    private static readonly ProviderResponse Answer = new("answer", 10, 5, [[1.0, 0.0]]);

    [Fact]
    public async Task GenerateText_RefusesTheEmbeddingCapabilityAndAVisionCallWithoutAnImage()
    {
        var fixture = new Fixture();

        var embedding = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => fixture.Orchestrator.GenerateTextAsync(TaskCapabilities.TextEmbeddingsRag, new AiPrompt("x"), CancellationToken.None));
        var vision = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => fixture.Orchestrator.GenerateTextAsync(TaskCapabilities.DocumentVisionOcr, new AiPrompt("x"), CancellationToken.None));

        Assert.Equal(AiOrchestratorErrors.CapabilityNotSupported, embedding.Code);
        Assert.Equal(AiOrchestratorErrors.VisionInputRequired, vision.Code);
        fixture.Driver.Verify(d => d.ChatAsync(It.IsAny<ProviderEndpoint>(), It.IsAny<AiPrompt>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GenerateEmbeddings_NeedsAtLeastOneNonBlankText()
    {
        var fixture = new Fixture();

        var blank = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => fixture.Orchestrator.GenerateEmbeddingsAsync([string.Empty, "  "], CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => fixture.Orchestrator.GenerateEmbeddingsAsync(null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => fixture.Orchestrator.GenerateTextAsync(null!, new AiPrompt("x"), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => fixture.Orchestrator.GenerateTextAsync(TaskCapabilities.ChatCopilot, null!, CancellationToken.None));

        Assert.Equal(AiOrchestratorErrors.EmbeddingInputRequired, blank.Code);
    }

    [Fact]
    public async Task GenerateText_WithoutAnActivePolicy_FailsWithAMissingPolicy()
    {
        var fixture = new Fixture();

        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => fixture.Orchestrator.GenerateTextAsync(TaskCapabilities.ChatCopilot, new AiPrompt("x"), CancellationToken.None));

        Assert.Equal(AiOrchestratorErrors.RoutingPolicyMissing, missing.Code);
    }

    [Fact]
    public async Task GenerateText_DropsAFallbackTheResidencyModeDoesNotAllow()
    {
        var policy = new TenantAiProviderRouting(TaskCapabilities.ChatCopilot, OrchestratorProviders.LocalOllama, "llama3.3:70b")
        {
            DataResidencyMode = DataResidencyModes.EuChRegionOnly,
            FallbackProvider = OrchestratorProviders.OpenAi,
            FallbackModelIdentifier = "gpt-4o",
        };
        var fixture = new Fixture(policy);
        _ = fixture.Driver
            .Setup(d => d.ChatAsync(It.IsAny<ProviderEndpoint>(), It.IsAny<AiPrompt>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(AiOrchestratorErrors.Unavailable("LocalOllama", "down"));

        var failure = await Assert.ThrowsAsync<ServiceUnavailableException>(() => fixture.Orchestrator.GenerateTextAsync(TaskCapabilities.ChatCopilot, new AiPrompt("x"), CancellationToken.None));

        Assert.Equal(AiOrchestratorErrors.ProviderUnavailable, failure.Code);
        fixture.Driver.Verify(d => d.ChatAsync(It.IsAny<ProviderEndpoint>(), It.IsAny<AiPrompt>(), It.IsAny<CancellationToken>()), Times.Once);
        Assert.Equal([InvocationStatuses.Failed], fixture.Recorded.Select(r => r.Status));
    }

    [Fact]
    public async Task GenerateText_KeepsALocalPrimaryServingWhenTheBudgetIsSpent()
    {
        var policy = new TenantAiProviderRouting(TaskCapabilities.ChatCopilot, OrchestratorProviders.LocalOllama, "llama3.3:70b")
        {
            FallbackProvider = OrchestratorProviders.OpenAi,
            FallbackModelIdentifier = "gpt-4o",
            MonthlyTokenBudgetCapAmount = 1m,
        };
        var spent = new AiInvocationTelemetry(TaskCapabilities.ChatCopilot, OrchestratorProviders.OpenAi, "gpt-4o", InvocationStatuses.Success) { EstimatedCost = 5m, Currency = BudgetCurrencies.Eur };
        var fixture = new Fixture(policy) { Spent = [spent] };
        _ = fixture.Driver
            .Setup(d => d.ChatAsync(It.IsAny<ProviderEndpoint>(), It.IsAny<AiPrompt>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Answer);

        var result = await fixture.Orchestrator.GenerateTextAsync(TaskCapabilities.ChatCopilot, new AiPrompt("x"), CancellationToken.None);

        Assert.Equal("LocalOllama", result.Provider);
        Assert.Equal(InvocationStatuses.Success, result.Status);
        Assert.Equal("0.000000", result.Cost);
        Assert.False(result.CacheHit);
        Assert.False(result.FallbackUsed);
    }

    [Fact]
    public async Task GenerateEmbeddings_ReturnsTheVectorsOfTheProvider()
    {
        var policy = new TenantAiProviderRouting(TaskCapabilities.TextEmbeddingsRag, OrchestratorProviders.LocalOllama, "nomic-embed-text");
        var fixture = new Fixture(policy);
        _ = fixture.Driver
            .Setup(d => d.EmbedAsync(It.IsAny<ProviderEndpoint>(), It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Answer);

        var result = await fixture.Orchestrator.GenerateEmbeddingsAsync(["one", " ", "two"], CancellationToken.None);

        Assert.Equal([1.0, 0.0], Assert.Single(result.Embeddings));
        fixture.Driver.Verify(d => d.EmbedAsync(It.IsAny<ProviderEndpoint>(), It.Is<IReadOnlyList<string>>(t => t.Count == 2), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void Endpoints_PreferTheLocalModelOfThePolicyThenOfASiblingAndOpenTheStoredKeys()
    {
        var protector = new Mock<ISecretProtector>();
        _ = protector.Setup(p => p.Unprotect(It.IsAny<string>())).Returns<string>(value => "open-" + value);
        var endpoints = new RoutingEndpoints(new RoutingKeyVault(protector.Object));
        var cloud = new TenantAiProviderRouting(TaskCapabilities.ChatCopilot, OrchestratorProviders.OpenAi, "gpt-4o") { EncryptedApiKey = "k", EndpointBaseUrl = " https://eu.example/v1/ " };
        var withLocalFallback = new TenantAiProviderRouting(TaskCapabilities.ChatCopilot, OrchestratorProviders.OpenAi, "gpt-4o")
        {
            FallbackProvider = OrchestratorProviders.LocalVllm,
            FallbackEndpointBaseUrl = "http://gpu:8000/",
        };
        var sibling = new TenantAiProviderRouting(TaskCapabilities.AnomalyClassification, OrchestratorProviders.LocalOllama, "custom");

        var primary = endpoints.Primary(cloud);

        Assert.Equal("https://eu.example/v1", primary.BaseUrl);
        Assert.Equal("open-k", primary.ApiKey);
        Assert.Equal("gpt-4o", primary.ToString().Split('/')[1]);
        Assert.Null(endpoints.Fallback(cloud));
        Assert.Equal("http://gpu:8000", endpoints.LocalFor(TaskCapabilities.ChatCopilot, withLocalFallback, [])!.BaseUrl);
        Assert.Equal("gpt-4o", endpoints.Fallback(withLocalFallback)!.Model);
        var degraded = endpoints.LocalFor(TaskCapabilities.ChatCopilot, cloud, [sibling]);
        Assert.Equal("LocalOllama", degraded!.Provider);
        Assert.Equal("llama3.3:70b", degraded.Model);
        Assert.Null(endpoints.LocalFor(TaskCapabilities.ChatCopilot, cloud, [cloud]));
        _ = Assert.Throws<ArgumentNullException>(() => endpoints.Primary(null!));
        _ = Assert.Throws<ArgumentNullException>(() => endpoints.LocalFor(TaskCapabilities.ChatCopilot, null!, []));
    }

    [Theory]
    [InlineData(OrchestratorProviders.LocalOllama, "llama3.3:70b", 1_000_000, 1_000_000, "0.000000")]
    [InlineData(OrchestratorProviders.OpenAi, "gpt-4o", 1_000_000, 0, "2.200000")]
    [InlineData(OrchestratorProviders.OpenAi, "gpt-4o-mini", 1_000_000, 1_000_000, "0.660000")]
    [InlineData(OrchestratorProviders.OpenAi, "o9-unknown", 0, 1_000_000, "8.800000")]
    [InlineData(OrchestratorProviders.AnthropicClaude, "claude-3-5-haiku-latest", 1_000_000, 1_000_000, "4.224000")]
    [InlineData(OrchestratorProviders.GoogleGemini, "text-embedding-004", 1_000_000, 0, "0.132000")]
    [InlineData("Unknown", "model", 1_000_000, 1_000_000, "0.000000")]
    public void CostEstimator_PricesTheTokensInChf(string provider, string model, int input, int output, string expected) =>
        Assert.Equal(expected, CostEstimator.Format(CostEstimator.Estimate(provider, model, input, output, BudgetCurrencies.Chf)));

    [Fact]
    public void CostEstimator_KeepsUsdAsItIsAndRefusesNull()
    {
        Assert.Equal(2.5m, CostEstimator.Estimate(OrchestratorProviders.OpenAi, "gpt-4o", 1_000_000, 0, BudgetCurrencies.Usd));
        _ = Assert.Throws<ArgumentNullException>(() => CostEstimator.Estimate(null!, "m", 1, 1, BudgetCurrencies.Usd));
        _ = Assert.Throws<ArgumentNullException>(() => CostEstimator.Estimate("p", null!, 1, 1, BudgetCurrencies.Usd));
    }

    [Fact]
    public void Prompt_ExposesNeverNullLists()
    {
        var bare = new AiPrompt("x");
        var full = bare.WithText("y", "s", [new AiTurn("user", "u")]);

        Assert.Empty(bare.Turns);
        Assert.Empty(bare.Attachments);
        Assert.Empty(bare.KnownEntities);
        Assert.Equal(AiPrompt.DefaultTemperature, bare.Temperature);
        Assert.Equal("y", full.UserPrompt);
        Assert.Equal("s", full.System);
        _ = Assert.Single(full.Turns);
        Assert.Equal("llama/m", new ProviderEndpoint("llama", "m", "http://x", null).ToString());
    }

    private sealed class Fixture
    {
        public Fixture(params TenantAiProviderRouting[] policies)
        {
            var policyRepository = new Mock<IRepository<TenantAiProviderRouting>>();
            _ = policyRepository
                .Setup(r => r.ListAsync(It.IsAny<Expression<Func<TenantAiProviderRouting, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(policies);
            var telemetry = new Mock<IRepository<AiInvocationTelemetry>>();
            _ = telemetry
                .Setup(r => r.ListAsync(It.IsAny<Expression<Func<AiInvocationTelemetry, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() => Spent);
            _ = telemetry
                .Setup(r => r.AddAsync(It.IsAny<AiInvocationTelemetry>(), It.IsAny<CancellationToken>()))
                .Callback<AiInvocationTelemetry, CancellationToken>((row, _) => Recorded.Add(row))
                .Returns(Task.CompletedTask);
            var unitOfWork = new Mock<IUnitOfWork>();
            _ = unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
            var currentUser = new Mock<ICurrentUserService>();
            var clock = new Mock<IDateTimeProvider>();
            _ = clock.SetupGet(c => c.UtcNow).Returns(new DateTime(2026, 5, 15, 10, 0, 0, DateTimeKind.Utc));
            var protector = new Mock<ISecretProtector>();
            _ = protector.Setup(p => p.Unprotect(It.IsAny<string>())).Returns<string>(value => value);
            Orchestrator = new UnifiedAiOrchestrator(
                policyRepository.Object,
                Driver.Object,
                new RoutingEndpoints(new RoutingKeyVault(protector.Object)),
                new BudgetGuard(telemetry.Object, clock.Object),
                new TelemetryRecorder(telemetry.Object, unitOfWork.Object, currentUser.Object));
        }

        public Mock<IAiProviderDriver> Driver { get; } = new();

        public List<AiInvocationTelemetry> Recorded { get; } = [];

        public IReadOnlyList<AiInvocationTelemetry> Spent { get; set; } = [];

        public UnifiedAiOrchestrator Orchestrator { get; }
    }
}
