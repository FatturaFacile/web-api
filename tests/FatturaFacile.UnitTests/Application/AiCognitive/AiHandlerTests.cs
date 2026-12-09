// <copyright file="AiHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Settings;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AiCognitive;

public sealed class AiHandlerTests
{
    [Fact]
    public async Task ProviderHandler_CreatesAProviderWithoutEverReturningItsKey()
    {
        var h = new AiCognitiveHarness();

        var dto = await ProviderHandler(h).Handle(ProviderCommand(), default);

        Assert.Equal(AiProviders.Ollama, dto.Provider);
        Assert.True(dto.HasApiKey);
        Assert.True(dto.IsDefault);
        Assert.Equal(1000, dto.MonthlyTokenBudget);
        var stored = Assert.Single(h.Providers.Added);
        Assert.Equal("sk-secret", AiCredentialVault.ApiKey(h.Vault.Open(stored.CredentialsEncrypted)));
        Assert.Equal(AiAuditEvents.ProviderConfigured, h.Trails.Added.Single().EventType);
        Assert.DoesNotContain("sk-secret", h.Trails.Added.Single().PayloadJson ?? string.Empty, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ProviderHandler_UpdatesAnExistingProviderKeepingItsKeyAndMovingTheDefault()
    {
        var h = new AiCognitiveHarness();
        var existing = h.AddProvider(AiProviders.Ollama, p => p.CredentialsEncrypted = h.Vault.Seal(new Dictionary<string, string>(StringComparer.Ordinal) { ["api_key"] = "sk-old", ["deployment"] = "d1" }));
        var other = h.AddProvider(AiProviders.OpenAi, p => p.IsDefault = true);
        var command = new ConfigureAiProviderCommand(AiProviders.Ollama)
        {
            IsEnabled = new Optional<bool?>(false),
            IsDefault = new Optional<bool?>(true),
            MaxDataClassification = new Optional<string?>(DataClassifications.Public),
            PiiMaskingEnabled = new Optional<bool?>(true),
        };

        var dto = await ProviderHandler(h).Handle(command, default);

        Assert.Same(existing, h.Providers.Items[0]);
        Assert.Equal(existing.Id, dto.Id);
        Assert.True(dto.HasApiKey);
        Assert.False(dto.IsEnabled);
        Assert.Equal("d1", dto.Extra["deployment"]);
        Assert.False(other.IsDefault);
        Assert.Empty(h.Providers.Added);
    }

    [Fact]
    public async Task ProviderHandler_ReplacesTheExtraSettings()
    {
        var h = new AiCognitiveHarness();
        _ = h.AddProvider(AiProviders.AzureOpenAi, p => p.CredentialsEncrypted = h.Vault.Seal(new Dictionary<string, string>(StringComparer.Ordinal) { ["deployment"] = "d1" }));
        var command = ProviderCommand(AiProviders.AzureOpenAi) with
        {
            Extra = new Optional<IReadOnlyDictionary<string, string>?>(new Dictionary<string, string>(StringComparer.Ordinal) { ["deployment"] = "d2" }),
        };

        var dto = await ProviderHandler(h).Handle(command, default);

        Assert.Equal("d2", dto.Extra["deployment"]);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => ProviderHandler(h).Handle(null!, default));
    }

    [Fact]
    public async Task RuleHandler_CreatesAndThenUpdatesARule()
    {
        var h = new AiCognitiveHarness();
        var handler = new ConfigureAutomationRuleCommandHandler(h.Rules, h.Auditor, h.User.Object, h.UnitOfWork.Object, TestMapper.Create());
        var command = new ConfigureAutomationRuleCommand("extraction_contact")
        {
            IsEnabled = new Optional<bool?>(true),
            AutoApproveEnabled = new Optional<bool?>(true),
            AutoApproveMinConfidence = new Optional<decimal?>(0.876m),
            MaxAutoAmount = new Optional<decimal?>(250m),
            DataClassification = new Optional<string?>(DataClassifications.Internal),
        };

        var created = await handler.Handle(command, default);
        var updated = await handler.Handle(command with { AutoApproveEnabled = new Optional<bool?>(false) }, default);

        Assert.Equal(0.88m, created.AutoApproveMinConfidence);
        Assert.True(created.AutoApproveEnabled);
        Assert.False(updated.AutoApproveEnabled);
        Assert.Single(h.Rules.Items);
        Assert.Equal(2, h.Trails.Added.Count(t => string.Equals(t.EventType, AiAuditEvents.AutomationRuleConfigured, StringComparison.Ordinal)));
    }

    [Fact]
    public async Task RuleHandler_RefusesAnUnknownWorkflow()
    {
        var h = new AiCognitiveHarness();
        var handler = new ConfigureAutomationRuleCommandHandler(h.Rules, h.Auditor, h.User.Object, h.UnitOfWork.Object, TestMapper.Create());

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ConfigureAutomationRuleCommand("nope"), default));

        Assert.Equal(AiCognitiveErrors.WorkflowNotFound, error.Code);
    }

    [Fact]
    public async Task SettingsHandler_ListsEveryWorkflowWithItsPolicy()
    {
        var h = new AiCognitiveHarness();
        _ = h.AddProvider(AiProviders.OpenAi);
        _ = h.AddProvider(AiProviders.Anthropic);
        h.Settings.Items.Add(new TenantAiSetting { ExternalProvidersEnabled = true });
        var handler = new GetAiSettingsQueryHandler(h.Providers, h.Policy, h.Consent, h.Presenter, TestMapper.Create());

        var dto = await handler.Handle(new GetAiSettingsQuery(), default);

        Assert.True(dto.ExternalProvidersAllowed);
        Assert.Equal([AiProviders.Anthropic, AiProviders.OpenAi], dto.Providers.Select(p => p.Provider));
        Assert.Equal(SuggestionKinds.Workflows.Count, dto.Rules.Count);
        Assert.Equal(AiProviderDefaults.All.Count, dto.SupportedProviders.Count);
        Assert.Equal(DataClassifications.All, dto.DataClassifications);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task GetHandler_ReturnsTheSuggestionOrNotFound()
    {
        var h = new AiCognitiveHarness();
        var suggestion = h.AddSuggestion();
        var handler = new GetSuggestionQueryHandler(h.Suggestions, TestMapper.Create());

        var dto = await handler.Handle(new GetSuggestionQuery(suggestion.Id), default);

        Assert.Equal(suggestion.Id, dto.Id);
        Assert.Equal(SuggestionKinds.Contact, dto.Kind);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetSuggestionQuery(Guid.CreateVersion7()), default));
    }

    [Fact]
    public async Task ApproveHandler_ApprovesAsProposedOrWithACorrection()
    {
        var h = new AiCognitiveHarness();
        var executor = new RecordingSuggestionExecutor(SuggestionKinds.Contact);
        h.Executors.Insert(0, executor);
        var handler = new ApproveSuggestionCommandHandler(h.Service, h.User.Object, TestMapper.Create());
        var first = h.AddSuggestion();
        var second = h.AddSuggestion();
        using var edited = System.Text.Json.JsonDocument.Parse("{\"company_name\":\"Bianchi\"}");

        var plain = await handler.Handle(new ApproveSuggestionCommand(first.Id), default);
        var corrected = await handler.Handle(new ApproveSuggestionCommand(second.Id) { EditedPayload = new Optional<System.Text.Json.JsonElement?>(edited.RootElement.Clone()), Feedback = new Optional<string?>("fixed") }, default);

        Assert.Equal(SuggestionStatuses.Approved, plain.Status);
        Assert.Equal(SuggestionStatuses.EditedApproved, corrected.Status);
        Assert.Equal("Bianchi", executor.Payloads[^1]["company_name"]!.GetValue<string>());
    }

    [Fact]
    public async Task RejectHandler_RejectsWithTheReason()
    {
        var h = new AiCognitiveHarness();
        var handler = new RejectSuggestionCommandHandler(h.Service, h.User.Object, TestMapper.Create());
        var suggestion = h.AddSuggestion();

        var dto = await handler.Handle(new RejectSuggestionCommand(suggestion.Id) { Reason = new Optional<string?>("duplicate") }, default);

        Assert.Equal(SuggestionStatuses.Rejected, dto.Status);
    }

    [Fact]
    public async Task ExtractHandler_RunsThePipelineForTheCaller()
    {
        var h = new AiCognitiveHarness();
        h.Gateway.Answer = /*lang=json,strict*/ "{\"company_name\":\"Rossi SA\",\"overall_confidence\":0.9}";
        var handler = new ExtractSuggestionCommandHandler(h.Pipeline, h.User.Object, TestMapper.Create());
        var command = new ExtractSuggestionCommand
        {
            Kind = new Optional<string?>(SuggestionKinds.Contact),
            SourceType = new Optional<string?>("email"),
            Text = new Optional<string?>("Please create the customer Rossi SA."),
            SourceReference = new Optional<string?>("mail-1"),
        };

        var dto = await handler.Handle(command, default);

        Assert.Equal(SuggestionKinds.Contact, dto.Kind);
        Assert.Equal(h.UserId, h.Gateway.Requests.Single().UserId);
    }

    private static ConfigureAiProviderCommandHandler ProviderHandler(AiCognitiveHarness h) =>
        new(h.Providers, h.Vault, h.Auditor, h.Presenter, h.User.Object, h.UnitOfWork.Object);

    private static ConfigureAiProviderCommand ProviderCommand(string provider = AiProviders.Ollama) => new(provider)
    {
        IsEnabled = new Optional<bool?>(true),
        IsDefault = new Optional<bool?>(true),
        MaxDataClassification = new Optional<string?>(DataClassifications.Internal),
        PiiMaskingEnabled = new Optional<bool?>(false),
        ApiKey = new Optional<string?>("sk-secret"),
        Label = new Optional<string?>("Local"),
        MonthlyTokenBudget = new Optional<decimal?>(1000m),
    };
}
