// <copyright file="AiVocabularyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;

namespace FatturaFacile.UnitTests.Domain.AiCognitive;

public sealed class AiVocabularyTests
{
    [Fact]
    public void Providers_AreKnownAndOnlyOllamaIsLocal()
    {
        Assert.Equal(["ollama", "openai", "anthropic", "gemini", "azure_openai"], AiProviders.All);
        Assert.All(AiProviders.All, provider => Assert.True(AiProviders.IsKnown(provider)));
        Assert.False(AiProviders.IsKnown("OpenAI"));
        Assert.False(AiProviders.IsKnown(null));
        Assert.True(AiProviders.IsLocal(AiProviders.Ollama));
        Assert.False(AiProviders.IsLocal(AiProviders.OpenAi));
        Assert.False(AiProviders.IsLocal(null));
    }

    [Fact]
    public void Classifications_AreRankedFromPublicToConfidential()
    {
        Assert.Equal(["public", "internal", "confidential_pii"], DataClassifications.All);
        Assert.True(DataClassifications.IsKnown(DataClassifications.Internal));
        Assert.False(DataClassifications.IsKnown("secret"));
        Assert.False(DataClassifications.IsKnown(null));
        Assert.Equal(0, DataClassifications.Rank(DataClassifications.Public));
        Assert.Equal(1, DataClassifications.Rank(DataClassifications.Internal));
        Assert.Equal(2, DataClassifications.Rank(DataClassifications.ConfidentialPii));
        Assert.Equal(2, DataClassifications.Rank("unknown"));
        Assert.True(DataClassifications.AtMost(DataClassifications.Public, DataClassifications.Internal));
        Assert.True(DataClassifications.AtMost(DataClassifications.Internal, DataClassifications.Internal));
        Assert.False(DataClassifications.AtMost(DataClassifications.ConfidentialPii, DataClassifications.Internal));
    }

    [Theory]
    [InlineData(SuggestionKinds.SalesQuote, "extraction_sales_quote", true)]
    [InlineData(SuggestionKinds.PurchaseOrder, "extraction_purchase_order", true)]
    [InlineData(SuggestionKinds.SupportTicket, "extraction_support_ticket", true)]
    [InlineData(SuggestionKinds.Contact, "extraction_contact", true)]
    [InlineData(SuggestionKinds.AccountingCoding, "accounting_coding", false)]
    [InlineData(SuggestionKinds.ReconciliationMatch, "reconciliation", false)]
    [InlineData(SuggestionKinds.Anomaly, "anomaly_guard", false)]
    [InlineData(SuggestionKinds.LatePaymentRisk, "predictive_insight", false)]
    [InlineData(SuggestionKinds.ChurnRisk, "predictive_insight", false)]
    [InlineData(SuggestionKinds.Reorder, "predictive_insight", false)]
    [InlineData(SuggestionKinds.CashFlowAlert, "predictive_insight", false)]
    public void Kinds_MapToTheirWorkflow(string kind, string workflow, bool draft)
    {
        Assert.True(SuggestionKinds.IsKnown(kind));
        Assert.Equal(workflow, SuggestionKinds.WorkflowOf(kind));
        Assert.Equal(draft, SuggestionKinds.IsDraftEntity(kind));
    }

    [Fact]
    public void Kinds_ListTheWorkflowsWithoutRepetition()
    {
        Assert.Equal(11, SuggestionKinds.All.Count);
        Assert.False(SuggestionKinds.IsKnown("other"));
        Assert.False(SuggestionKinds.IsKnown(null));
        Assert.False(SuggestionKinds.IsDraftEntity(null));
        Assert.Equal(
            ["extraction_sales_quote", "extraction_purchase_order", "extraction_support_ticket", "extraction_contact", "accounting_coding", "reconciliation", "anomaly_guard", "predictive_insight"],
            SuggestionKinds.Workflows);
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => SuggestionKinds.WorkflowOf("other"));
    }

    [Fact]
    public void Statuses_TellTheOpenQueue()
    {
        Assert.Equal(7, SuggestionStatuses.All.Count);
        Assert.Equal(["pending", "failed"], SuggestionStatuses.Open);
        Assert.True(SuggestionStatuses.IsOpen(SuggestionStatuses.Pending));
        Assert.True(SuggestionStatuses.IsOpen(SuggestionStatuses.Failed));
        Assert.False(SuggestionStatuses.IsOpen(SuggestionStatuses.Approved));
        Assert.False(SuggestionStatuses.IsOpen(null));
        Assert.True(SuggestionStatuses.IsKnown(SuggestionStatuses.Expired));
        Assert.False(SuggestionStatuses.IsKnown("done"));
        Assert.False(SuggestionStatuses.IsKnown(null));
    }

    [Fact]
    public void Priorities_AreLowNormalHigh()
    {
        Assert.Equal(["low", "normal", "high"], SuggestionPriorities.All);
        Assert.True(SuggestionPriorities.IsKnown(SuggestionPriorities.High));
        Assert.False(SuggestionPriorities.IsKnown("urgent"));
        Assert.False(SuggestionPriorities.IsKnown(null));
    }
}
