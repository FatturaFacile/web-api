// <copyright file="AiEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;

namespace FatturaFacile.UnitTests.Domain.AiCognitive;

public sealed class AiEntitiesTests
{
    private static readonly DateTime Noon = new(2026, 6, 15, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void ProviderConfig_StartsEnabledWithMaskingAndTheInternalClassification()
    {
        var config = new AiProviderConfig(AiProviders.OpenAi);
        var tenant = Guid.CreateVersion7();

        config.AssignTenant(tenant);

        Assert.Equal(AiProviders.OpenAi, config.Provider);
        Assert.Equal(tenant, config.TenantId);
        Assert.True(config.IsEnabled);
        Assert.False(config.IsDefault);
        Assert.True(config.PiiMaskingEnabled);
        Assert.Equal(DataClassifications.Internal, config.MaxDataClassification);
        Assert.Null(config.CredentialsEncrypted);
        _ = Assert.Throws<ArgumentException>(() => new AiProviderConfig(" "));
    }

    [Fact]
    public void AutomationRule_StartsSafe()
    {
        var rule = new AiAutomationRule("extraction_contact");

        Assert.Equal("extraction_contact", rule.Workflow);
        Assert.True(rule.IsEnabled);
        Assert.False(rule.AutoApproveEnabled);
        Assert.Equal(0.95m, rule.AutoApproveMinConfidence);
        Assert.Null(rule.MaxAutoAmount);
        Assert.Equal(DataClassifications.Internal, rule.DataClassification);
        rule.AssignTenant(Guid.CreateVersion7());
        Assert.NotNull(rule.TenantId);
        _ = Assert.Throws<ArgumentException>(() => new AiAutomationRule(string.Empty));
    }

    [Fact]
    public void Suggestion_StartsPendingInTheWorkflowOfItsKind()
    {
        var suggestion = new CognitiveSuggestion(SuggestionKinds.SalesQuote, "email", "{}", 0.9m);

        Assert.Equal("extraction_sales_quote", suggestion.Workflow);
        Assert.Equal(SuggestionStatuses.Pending, suggestion.Status);
        Assert.Equal(SuggestionPriorities.Normal, suggestion.Priority);
        Assert.True(suggestion.IsOpen);
        suggestion.AssignTenant(Guid.CreateVersion7());
        Assert.NotNull(suggestion.TenantId);
        _ = Assert.Throws<ArgumentException>(() => new CognitiveSuggestion(SuggestionKinds.SalesQuote, " ", "{}", 0.9m));
        _ = Assert.Throws<ArgumentException>(() => new CognitiveSuggestion(SuggestionKinds.SalesQuote, "email", " ", 0.9m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new CognitiveSuggestion("other", "email", "{}", 0.9m));
    }

    [Theory]
    [InlineData(SuggestionStatuses.AutoApproved)]
    [InlineData(SuggestionStatuses.Approved)]
    [InlineData(SuggestionStatuses.EditedApproved)]
    public void Suggestion_Approve_RecordsTheDecisionAndTheRecordItCreated(string status)
    {
        var suggestion = new CognitiveSuggestion(SuggestionKinds.Contact, "email", "{}", 0.9m);
        var user = Guid.CreateVersion7();
        var created = Guid.CreateVersion7();

        suggestion.Approve(status, user, Noon, "fine", /*lang=json,strict*/ "{\"a\":1}", "contacts", created);

        Assert.Equal(status, suggestion.Status);
        Assert.False(suggestion.IsOpen);
        Assert.Equal(user, suggestion.DecidedBy);
        Assert.Equal(Noon, suggestion.DecidedAt);
        Assert.Equal("fine", suggestion.DecisionFeedback);
        Assert.Equal(/*lang=json,strict*/ "{\"a\":1}", suggestion.FinalPayloadJson);
        Assert.Equal("contacts", suggestion.ResultingEntityType);
        Assert.Equal(created, suggestion.ResultingEntityId);
    }

    [Fact]
    public void Suggestion_Approve_RefusesOtherStatuses()
    {
        var suggestion = new CognitiveSuggestion(SuggestionKinds.Contact, "email", "{}", 0.9m);

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => suggestion.Approve(SuggestionStatuses.Rejected, null, Noon, null, "{}", null, null));
        _ = Assert.Throws<ArgumentException>(() => suggestion.Approve(SuggestionStatuses.Approved, null, Noon, null, " ", null, null));
        Assert.True(suggestion.IsOpen);
    }

    [Fact]
    public void Suggestion_Reject_KeepsTheReason()
    {
        var suggestion = new CognitiveSuggestion(SuggestionKinds.Contact, "email", "{}", 0.9m);
        var user = Guid.CreateVersion7();

        suggestion.Reject(user, Noon, "wrong customer");

        Assert.Equal(SuggestionStatuses.Rejected, suggestion.Status);
        Assert.Equal("wrong customer", suggestion.DecisionFeedback);
        Assert.Equal(user, suggestion.DecidedBy);
        _ = Assert.Throws<ArgumentException>(() => suggestion.Reject(user, Noon, " "));
    }

    [Fact]
    public void Suggestion_AppendReasoning_JoinsTheNotes()
    {
        var suggestion = new CognitiveSuggestion(SuggestionKinds.Contact, "email", "{}", 0.9m);

        suggestion.AppendReasoning("First.");
        suggestion.AppendReasoning("Second.");

        Assert.Equal("First. Second.", suggestion.Reasoning);
        _ = Assert.Throws<ArgumentException>(() => suggestion.AppendReasoning(" "));
    }

    [Fact]
    public void UsageLog_KeepsTheTelemetry()
    {
        var log = new AiUsageLog(AiProviders.Ollama, "extraction", DataClassifications.Internal, AiUsageLog.StatusOk) { PromptTokens = 10, CompletionTokens = 5, TotalTokens = 15 };
        log.AssignTenant(Guid.CreateVersion7());

        Assert.Equal(15, log.TotalTokens);
        Assert.Equal(AiUsageLog.StatusOk, log.Status);
        Assert.NotNull(log.TenantId);
        _ = Assert.Throws<ArgumentException>(() => new AiUsageLog(" ", "extraction", DataClassifications.Internal, AiUsageLog.StatusOk));
        _ = Assert.Throws<ArgumentException>(() => new AiUsageLog(AiProviders.Ollama, " ", DataClassifications.Internal, AiUsageLog.StatusOk));
        _ = Assert.Throws<ArgumentException>(() => new AiUsageLog(AiProviders.Ollama, "extraction", " ", AiUsageLog.StatusOk));
        _ = Assert.Throws<ArgumentException>(() => new AiUsageLog(AiProviders.Ollama, "extraction", DataClassifications.Internal, " "));
    }

    [Fact]
    public void TenantSetting_IsAssignedToATenant()
    {
        var setting = new TenantAiSetting { ExternalProvidersEnabled = true };
        var tenant = Guid.CreateVersion7();

        setting.AssignTenant(tenant);

        Assert.Equal(tenant, setting.TenantId);
        Assert.True(setting.ExternalProvidersEnabled);
    }

    [Fact]
    public void Embedding_KeepsItsSourceAndIsReplacedWhenTheContentChanges()
    {
        var embedding = new AiEmbedding("invoice", "42", 1, "text", new string('a', 64), "[0.1,0.2]", 2);
        var tenant = Guid.CreateVersion7();

        embedding.AssignTenant(tenant);
        embedding.Replace("new text", new string('b', 64), "[0.3]", 1, "local-hash-256");

        Assert.Equal(tenant, embedding.TenantId);
        Assert.Equal(("invoice", "42", 1), (embedding.SourceType, embedding.SourceId, embedding.ChunkIndex));
        Assert.Equal("new text", embedding.Content);
        Assert.Equal(new string('b', 64), embedding.ContentHash);
        Assert.Equal("[0.3]", embedding.EmbeddingJson);
        Assert.Equal(1, embedding.Dimension);
        Assert.Equal("local-hash-256", embedding.Model);
        Assert.Null(embedding.MetadataJson);
        Assert.Equal(AiEmbedding.DefaultModel, new AiEmbedding("x", "y", 0, "c", "h", "[1]", 1).Model);
    }

    [Fact]
    public void Embedding_RefusesIncompleteValues()
    {
        _ = Assert.Throws<ArgumentException>(() => new AiEmbedding(" ", "1", 0, "c", "h", "[1]", 1));
        _ = Assert.Throws<ArgumentException>(() => new AiEmbedding("t", " ", 0, "c", "h", "[1]", 1));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new AiEmbedding("t", "1", -1, "c", "h", "[1]", 1));
        _ = Assert.Throws<ArgumentException>(() => new AiEmbedding("t", "1", 0, " ", "h", "[1]", 1));
        _ = Assert.Throws<ArgumentException>(() => new AiEmbedding("t", "1", 0, "c", " ", "[1]", 1));
        _ = Assert.Throws<ArgumentException>(() => new AiEmbedding("t", "1", 0, "c", "h", " ", 1));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new AiEmbedding("t", "1", 0, "c", "h", "[1]", 0));
        var embedding = new AiEmbedding("t", "1", 0, "c", "h", "[1]", 1);
        _ = Assert.Throws<ArgumentException>(() => embedding.Replace(" ", "h", "[1]", 1, "m"));
        _ = Assert.Throws<ArgumentException>(() => embedding.Replace("c", " ", "[1]", 1, "m"));
        _ = Assert.Throws<ArgumentException>(() => embedding.Replace("c", "h", " ", 1, "m"));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => embedding.Replace("c", "h", "[1]", 0, "m"));
        _ = Assert.Throws<ArgumentException>(() => embedding.Replace("c", "h", "[1]", 1, " "));
    }
}
