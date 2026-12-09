// <copyright file="AiCommonTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AiCognitive;

public sealed class AiCommonTests
{
    [Fact]
    public void Json_ReadsStoredTextAndFallsBackToEmptyValues()
    {
        Assert.Equal(/*lang=json,strict*/ "{\"a\":1}", AiJson.ObjectOrEmpty(/*lang=json,strict*/ "{\"a\":1}").GetRawText());
        Assert.Equal("{}", AiJson.ObjectOrEmpty(null).GetRawText());
        Assert.Equal("{}", AiJson.ObjectOrEmpty("[1]").GetRawText());
        Assert.Equal("{}", AiJson.ObjectOrEmpty("not json").GetRawText());
        Assert.Equal("[1]", AiJson.ArrayOrEmpty("[1]").GetRawText());
        Assert.Equal("[]", AiJson.ArrayOrEmpty(" ").GetRawText());
        Assert.Equal("[]", AiJson.ArrayOrEmpty("{}").GetRawText());
        Assert.Null(AiJson.ObjectOrNull(null));
        Assert.Null(AiJson.ObjectOrNull("[]"));
        Assert.Equal(/*lang=json,strict*/ "{\"b\":2}", AiJson.ObjectOrNull(/*lang=json,strict*/ "{\"b\":2}")!.Value.GetRawText());
    }

    [Fact]
    public void Json_ConvertsBetweenElementsAndObjects()
    {
        var parsed = AiJson.ToObject(/*lang=json,strict*/ "{\"a\":{\"b\":1}}");
        using var document = JsonDocument.Parse("{\"x\":true}");

        Assert.Equal(1, parsed["a"]!["b"]!.GetValue<int>());
        Assert.Empty(AiJson.ToObject("nonsense"));
        Assert.Empty(AiJson.ToObject(null));
        Assert.Empty(AiJson.ToObject("[1]"));
        Assert.True(AiJson.ToObject(document.RootElement)!["x"]!.GetValue<bool>());
        using var array = JsonDocument.Parse("[1]");
        Assert.Null(AiJson.ToObject(array.RootElement));
        Assert.Equal("null", AiJson.Write(null));
        Assert.Equal(/*lang=json,strict*/ "{\"name\":\"Zürich/Bern\"}", AiJson.Write(new JsonObject { ["name"] = "Zürich/Bern" }));
        Assert.Equal("[\"a\",\"b\"]", AiJson.Write(AiJson.Strings(["a", "b"])));
        _ = Assert.Throws<ArgumentNullException>(() => AiJson.Strings(null!));
    }

    [Fact]
    public void Answer_IsReadFromPlainOrFencedJson()
    {
        Assert.Equal(1, AiAnswerReader.ReadObject(/*lang=json,strict*/ "{\"a\":1}")!["a"]!.GetValue<int>());
        Assert.Equal(2, AiAnswerReader.ReadObject("```json\n{\"a\":2}\n```")!["a"]!.GetValue<int>());
        Assert.Equal(3, AiAnswerReader.ReadObject("Here:\n```\n{\"a\":3}\n```\nDone")!["a"]!.GetValue<int>());
        Assert.Null(AiAnswerReader.ReadObject("[1,2]"));
        Assert.Null(AiAnswerReader.ReadObject("plain text"));
        Assert.Null(AiAnswerReader.ReadObject("```json\nnot json\n```"));
        Assert.Null(AiAnswerReader.ReadObject(null));
    }

    [Fact]
    public void CompletionResult_AddsTheTokensAndReadsItsJson()
    {
        var result = new AiCompletionResult(/*lang=json,strict*/ "{\"ok\":true}", "openai", "gpt", PromptTokens: 7, CompletionTokens: 3);

        Assert.Equal(10, result.TotalTokens);
        Assert.True(result.Json()!["ok"]!.GetValue<bool>());
        Assert.Null(new AiCompletionResult("nope", "openai", "gpt").Json());
        var request = new AiCompletionRequest(AiTaskTypes.Extraction, "system", "prompt", DataClassifications.Internal, UserId: null);
        Assert.Equal(1024, request.MaxTokens);
        Assert.True(request.Cacheable);
    }

    [Theory]
    [InlineData(AiTaskTypes.Classification, true)]
    [InlineData(AiTaskTypes.Tagging, true)]
    [InlineData(AiTaskTypes.AccountingCoding, true)]
    [InlineData(AiTaskTypes.QueryTranslation, true)]
    [InlineData(AiTaskTypes.Extraction, false)]
    [InlineData(AiTaskTypes.Drafting, false)]
    [InlineData(AiTaskTypes.AnomalyReasoning, false)]
    [InlineData(AiTaskTypes.ContractAnalysis, false)]
    [InlineData(AiTaskTypes.Chat, false)]
    [InlineData(null, false)]
    public void Tasks_AreLightOrHeavy(string? task, bool light) => Assert.Equal(light, AiTaskTypes.IsLight(task));

    [Fact]
    public void Text_IsCleanedAndBounded()
    {
        Assert.Equal("abc", AiText.Truncate("abc", 5));
        Assert.Equal("ab", AiText.Truncate("abcdef", 2));
        Assert.Equal("a", AiText.Truncate("a😀b", 2));
        Assert.Equal(string.Empty, AiText.Truncate("abc", 0));
        _ = Assert.Throws<ArgumentNullException>(() => AiText.Truncate(null!, 1));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => AiText.Truncate("a", -1));
        Assert.Null(AiText.Clean(null, 10));
        Assert.Null(AiText.Clean("  <b></b> ", 10));
        Assert.Equal("Hello", AiText.Clean("<b>Hello</b>  ", 10));
        Assert.Equal("Hel", AiText.Clean("Hello", 3));
        Assert.True(AiText.TryNumber(" 12.5 ", out var number));
        Assert.Equal(12.5m, number);
        Assert.False(AiText.TryNumber("abc", out _));
        Assert.False(AiText.TryNumber(null, out _));
    }

    [Fact]
    public void ProviderDefaults_ListEveryProvider()
    {
        Assert.Equal(AiProviders.All, AiProviderDefaults.All.Select(d => d.Provider));
        Assert.Equal(AiProviders.Ollama, AiProviderDefaults.All.Single(d => d.IsLocal).Provider);
        Assert.Null(AiProviderDefaults.All.Single(d => string.Equals(d.Provider, AiProviders.AzureOpenAi, StringComparison.Ordinal)).Endpoint);
        Assert.Null(AiProviderDefaults.All.Single(d => string.Equals(d.Provider, AiProviders.Anthropic, StringComparison.Ordinal)).EmbeddingModel);
        Assert.Equal("suggestion_approved", AiAuditEvents.SuggestionDecided("approved"));
    }

    [Fact]
    public void Vault_ProtectsTheCredentialsAndNeverReturnsTheKeyAsAnOption()
    {
        var h = new AiCognitiveHarness();
        var credentials = new Dictionary<string, string>(StringComparer.Ordinal) { ["api_key"] = "sk-secret", ["deployment"] = "gpt4" };

        var sealedText = h.Vault.Seal(credentials);
        var opened = h.Vault.Open(sealedText);

        Assert.StartsWith("enc:", sealedText, StringComparison.Ordinal);
        Assert.Equal("sk-secret", AiCredentialVault.ApiKey(opened));
        Assert.Equal(new Dictionary<string, string>(StringComparer.Ordinal) { ["deployment"] = "gpt4" }, AiCredentialVault.Extra(opened));
        Assert.Null(h.Vault.Seal(new Dictionary<string, string>(StringComparer.Ordinal)));
        Assert.Empty(h.Vault.Open(null));
        Assert.Empty(h.Vault.Open(" "));
        Assert.Empty(h.Vault.Open("tampered"));
        Assert.Empty(h.Vault.Open("enc:not json"));
        Assert.Null(AiCredentialVault.ApiKey(new Dictionary<string, string>(StringComparer.Ordinal) { ["api_key"] = string.Empty }));
        Assert.Null(AiCredentialVault.ApiKey(new Dictionary<string, string>(StringComparer.Ordinal)));
        _ = Assert.Throws<ArgumentNullException>(() => AiCredentialVault.ApiKey(null!));
        _ = Assert.Throws<ArgumentNullException>(() => AiCredentialVault.Extra(null!));
        _ = Assert.Throws<ArgumentNullException>(() => h.Vault.Seal(null!));
    }

    [Fact]
    public async Task Consent_FollowsTheStoredChoice_AndNoRowMeansNoConsent()
    {
        var h = new AiCognitiveHarness();

        Assert.False(await h.Consent.AllowsExternalProvidersAsync(default));
        var setting = new TenantAiSetting { ExternalProvidersEnabled = false };
        h.Settings.Items.Add(setting);
        Assert.False(await h.Consent.AllowsExternalProvidersAsync(default));
        setting.ExternalProvidersEnabled = true;
        Assert.True(await h.Consent.AllowsExternalProvidersAsync(default));
    }

    [Fact]
    public async Task Policy_IsSafeByDefault_AndFollowsTheRuleOfTheTenant()
    {
        var h = new AiCognitiveHarness();

        var contact = await h.Policy.RuleAsync("extraction_contact", default);
        var coding = await h.Policy.RuleAsync("accounting_coding", default);
        var insight = await h.Policy.RuleAsync("predictive_insight", default);

        Assert.True(contact.Enabled);
        Assert.False(contact.AutoApprove);
        Assert.False(contact.Configured);
        Assert.Equal(0.95m, contact.MinConfidence);
        Assert.Equal(1000m, contact.MaxAmount);
        Assert.Equal(DataClassifications.ConfidentialPii, contact.Classification);
        Assert.Equal(DataClassifications.ConfidentialPii, coding.Classification);
        Assert.Equal(DataClassifications.Internal, insight.Classification);
        Assert.False(await h.Policy.AllowsAutoApprovalAsync(SuggestionKinds.Contact, 1m, null, default));

        _ = h.AddRule("extraction_contact", r =>
        {
            r.AutoApproveEnabled = true;
            r.AutoApproveMinConfidence = 0.9m;
            r.MaxAutoAmount = 500m;
            r.PreferredProvider = AiProviders.Ollama;
            r.DataClassification = DataClassifications.Public;
        });
        var configured = await h.Policy.RuleAsync("extraction_contact", default);

        Assert.True(configured.Configured);
        Assert.True(configured.AutoApprove);
        Assert.Equal(0.9m, configured.MinConfidence);
        Assert.Equal(AiProviders.Ollama, configured.PreferredProvider);
        Assert.Equal(DataClassifications.Public, configured.Classification);
        await Assert.ThrowsAsync<ArgumentException>(() => h.Policy.RuleAsync(" ", default));
    }

    [Fact]
    public async Task Policy_AutoApprovalNeedsEnoughConfidenceAndASmallAmount()
    {
        var h = new AiCognitiveHarness();
        var rule = h.AddRule("extraction_sales_quote", r =>
        {
            r.AutoApproveEnabled = true;
            r.AutoApproveMinConfidence = 0.9m;
            r.MaxAutoAmount = 500m;
        });

        Assert.True(await h.Policy.AllowsAutoApprovalAsync(SuggestionKinds.SalesQuote, 0.9m, 499.99m, default));
        Assert.True(await h.Policy.AllowsAutoApprovalAsync(SuggestionKinds.SalesQuote, 0.95m, null, default));
        Assert.False(await h.Policy.AllowsAutoApprovalAsync(SuggestionKinds.SalesQuote, 0.89m, 10m, default));
        Assert.False(await h.Policy.AllowsAutoApprovalAsync(SuggestionKinds.SalesQuote, 0.95m, 500m, default));
        rule.MaxAutoAmount = null;
        Assert.True(await h.Policy.AllowsAutoApprovalAsync(SuggestionKinds.SalesQuote, 0.95m, 1_000_000m, default));
        rule.IsEnabled = false;
        Assert.False(await h.Policy.AllowsAutoApprovalAsync(SuggestionKinds.SalesQuote, 0.95m, null, default));
        rule.IsEnabled = true;
        rule.AutoApproveEnabled = false;
        Assert.False(await h.Policy.AllowsAutoApprovalAsync(SuggestionKinds.SalesQuote, 0.95m, null, default));
    }

    [Fact]
    public async Task Policy_NeverApprovesAnAlertWithoutAPerson()
    {
        var h = new AiCognitiveHarness();
        _ = h.AddRule("anomaly_guard", r => r.AutoApproveEnabled = true);
        _ = h.AddRule("predictive_insight", r => r.AutoApproveEnabled = true);

        Assert.False(await h.Policy.AllowsAutoApprovalAsync(SuggestionKinds.Anomaly, 1m, null, default));
        Assert.False(await h.Policy.AllowsAutoApprovalAsync(SuggestionKinds.ChurnRisk, 1m, null, default));
        Assert.True(AutomationPolicy.IsAutomatable(SuggestionKinds.AccountingCoding));
        Assert.True(AutomationPolicy.IsAutomatable(SuggestionKinds.ReconciliationMatch));
        Assert.True(AutomationPolicy.IsAutomatable(SuggestionKinds.Contact));
        Assert.False(AutomationPolicy.IsAutomatable(SuggestionKinds.Reorder));
    }

    [Fact]
    public async Task Auditor_ChainsTheEntriesOfTheTenant()
    {
        var h = new AiCognitiveHarness();

        var first = await h.Auditor.RecordAsync("a", new AiAuditDetails(PayloadJson: /*lang=json,strict*/ "{\"n\":1}"), default);
        var second = await h.Auditor.RecordAsync("b", new AiAuditDetails(PayloadJson: /*lang=json,strict*/ "{\"n\":2}"), default);
        var chain = await h.Auditor.VerifyAsync(default);

        Assert.Equal(1, first.Sequence);
        Assert.Equal(2, second.Sequence);
        Assert.Equal(first.Hash, second.PreviousHash);
        Assert.Equal(h.TenantId, first.TenantId);
        Assert.Equal(2, h.Trails.Added.Count);
        Assert.True(chain.Valid);
        Assert.Equal(2, chain.Checked);
    }

    [Fact]
    public async Task Auditor_ContinuesAnExistingChain_AndSpotsABrokenOne()
    {
        var h = new AiCognitiveHarness();
        var seeded = AiAuditTrail.Create(h.TenantId, 1, "seed", AiCognitiveHarness.Now.AddDays(-1), previousHash: null, new AiAuditDetails());
        h.Trails.Items.Add(seeded);

        var next = await h.Auditor.RecordAsync("next", new AiAuditDetails(), default);
        var intact = await h.Auditor.VerifyAsync(default);
        var tampered = AiAuditTrail.Create(h.TenantId, 3, "x", AiCognitiveHarness.Now, "badbad", new AiAuditDetails());
        h.Trails.Items.Add(tampered);
        var broken = await h.Auditor.VerifyAsync(default);

        Assert.Equal(2, next.Sequence);
        Assert.Equal(seeded.Hash, next.PreviousHash);
        Assert.True(intact.Valid);
        Assert.False(broken.Valid);
        Assert.Equal(3, broken.BrokenAt);
    }

    [Fact]
    public void Errors_CarryTheirCodesAndParameters()
    {
        var id = Guid.CreateVersion7();

        var notFound = AiCognitiveErrors.Suggestion(id);
        var workflow = AiCognitiveErrors.Workflow("nope");
        var closed = AiCognitiveErrors.Closed("approved");
        var incomplete = AiCognitiveErrors.Incomplete("the contact id field is required.");

        Assert.Equal(AiCognitiveErrors.SuggestionNotFound, notFound.Code);
        Assert.Equal(id, notFound.Parameters["id"]);
        Assert.Equal(AiCognitiveErrors.WorkflowNotFound, workflow.Code);
        Assert.Equal("nope", workflow.Parameters["workflow"]);
        Assert.Equal(AiCognitiveErrors.SuggestionClosed, closed.Code);
        Assert.Equal("approved", closed.Parameters["status"]);
        Assert.Equal(AiCognitiveErrors.ProposalIncomplete, incomplete.Code);
        Assert.Contains("contact id", incomplete.Message, StringComparison.Ordinal);
        Assert.Equal(AiCognitiveErrors.NoProvider, AiCognitiveErrors.NoProviderEnabled().Code);
        Assert.Equal(AiCognitiveErrors.GatewayUnavailable, AiCognitiveErrors.Unavailable().Code);
        Assert.Equal(AiCognitiveErrors.WorkflowDisabled, AiCognitiveErrors.Disabled().Code);
        Assert.Equal(AiCognitiveErrors.NoText, AiCognitiveErrors.EmptySource().Code);
        Assert.Equal(AiCognitiveErrors.UnreadableProposal, AiCognitiveErrors.Unreadable().Code);
        Assert.Equal(AiCognitiveErrors.NotDraftKind, AiCognitiveErrors.NotDraft().Code);
        Assert.Equal(AiCognitiveErrors.TicketsUnavailable, AiCognitiveErrors.TicketsNotSupported().Code);
        Assert.Equal(AiCognitiveErrors.NoExecutor, AiCognitiveErrors.MissingExecutor("x").Code);
        Assert.Equal(AiCognitiveErrors.MatchGone, AiCognitiveErrors.GoneMatch().Code);
        Assert.Equal(AiCognitiveErrors.MatchAlreadyDone, AiCognitiveErrors.AlreadyMatched().Code);
        Assert.IsType<ConflictException>(closed);
        Assert.IsType<EntityNotFoundException>(notFound);
    }
}
