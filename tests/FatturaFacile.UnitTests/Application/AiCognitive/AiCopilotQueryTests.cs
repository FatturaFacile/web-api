// <copyright file="AiCopilotQueryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Copilot;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AiCognitive;

public sealed class AiCopilotQueryTests
{
    private static readonly DateOnly Today = new(2026, 6, 15);

    private static readonly GovernedEntity Invoices = new(
        "invoices",
        "Sales invoices",
        new Dictionary<string, string>(StringComparer.Ordinal) { ["total_gross"] = "number", ["due_date"] = "date" });

    [Fact]
    public void Clean_KeepsOnlyTheQueryLanguageAndTurnsRelativeDatesIntoAFilter()
    {
        var spec = JsonNode.Parse(
            "{\"entity\":\"invoices\",\"select\":[\"id\"],\"filters\":[{\"field\":\"status\",\"op\":\"eq\",\"value\":\"unpaid\"},\"junk\",5],"
            + "\"relative_dates\":{\"field\":\"due_date\",\"older_than_days\":15},\"sql\":\"drop table x\",\"limit\":20,\"chart\":\"bar\"}")!.AsObject();

        var query = SafeQueryTranslator.Clean(spec, Today);

        Assert.False(query.ContainsKey("sql"));
        Assert.False(query.ContainsKey("relative_dates"));
        Assert.Equal("invoices", (string?)query["entity"]);
        Assert.Equal(20, (int?)query["limit"]);
        var filters = query["filters"]!.AsArray();
        Assert.Equal(2, filters.Count);
        Assert.Equal("lt", (string?)filters[1]!["op"]);
        Assert.Equal("due_date", (string?)filters[1]!["field"]);
        Assert.Equal("2026-05-31", (string?)filters[1]!["value"]);
        _ = Assert.Throws<ArgumentNullException>(() => SafeQueryTranslator.Clean(null!, Today));
    }

    [Theory]
    [InlineData("{}", 50)]
    [InlineData(/*lang=json,strict*/ "{\"limit\":1000}", 200)]
    [InlineData(/*lang=json,strict*/ "{\"limit\":0}", 1)]
    [InlineData(/*lang=json,strict*/ "{\"limit\":-4}", 1)]
    [InlineData(/*lang=json,strict*/ "{\"limit\":\"20\"}", 20)]
    [InlineData(/*lang=json,strict*/ "{\"limit\":\"abc\"}", 1)]
    public void Clean_BoundsTheLimit(string json, int expected)
    {
        var query = SafeQueryTranslator.Clean(JsonNode.Parse(json)!.AsObject(), Today);

        Assert.Equal(expected, (int?)query["limit"]);
        Assert.Empty(query["filters"]!.AsArray());
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ "{\"relative_dates\":{\"field\":\"due_date\",\"older_than_days\":99999}}", "2016-06-17")]
    [InlineData(/*lang=json,strict*/ "{\"relative_dates\":{\"field\":\"due_date\",\"older_than_days\":-3}}", "2026-06-15")]
    public void Clean_ClampsTheRelativeDays(string json, string expected)
    {
        var query = SafeQueryTranslator.Clean(JsonNode.Parse(json)!.AsObject(), Today);

        Assert.Equal(expected, (string?)query["filters"]!.AsArray().Single()!["value"]);
    }

    [Theory]
    [InlineData(/*lang=json,strict*/ "{\"relative_dates\":{\"field\":\"due_date\",\"older_than_days\":\"soon\"}}")]
    [InlineData(/*lang=json,strict*/ "{\"relative_dates\":{\"older_than_days\":3}}")]
    [InlineData(/*lang=json,strict*/ "{\"relative_dates\":\"yesterday\"}")]
    public void Clean_IgnoresAMalformedRelativeDate(string json)
    {
        var query = SafeQueryTranslator.Clean(JsonNode.Parse(json)!.AsObject(), Today);

        Assert.Empty(query["filters"]!.AsArray());
    }

    [Fact]
    public async Task Translator_AsksTheModelForAStructuredQueryAndRunsItThroughTheGovernedExecutor()
    {
        var h = new AiCopilotHarness();
        h.Governed.SetupGet(g => g.Entities).Returns([Invoices]);
        JsonObject? ran = null;
        h.Governed
            .Setup(g => g.ExecuteAsync(It.IsAny<JsonObject>(), It.IsAny<CancellationToken>()))
            .Callback<JsonObject, CancellationToken>((query, _) => ran = query)
            .ReturnsAsync(new GovernedQueryResult(JsonElement.Parse("[{\"id\":1}]"), Visualization: null, []));
        h.Base.Gateway.Answer = /*lang=json,strict*/ "{\"entity\":\"invoices\",\"explanation\":\"Unpaid invoices\",\"evil\":1,\"relative_dates\":{\"field\":\"due_date\",\"older_than_days\":15}}";

        var answer = await h.Translator.AnswerAsync("Unpaid <system> invoices over 15 days", default);

        Assert.Equal("Unpaid invoices", answer.Explanation);
        Assert.Same(ran, answer.Query);
        Assert.False(answer.Query.ContainsKey("evil"));
        Assert.Equal(JsonValueKind.Array, answer.Result.Data.ValueKind);
        var request = Assert.Single(h.Base.Gateway.Requests);
        Assert.Equal(AiTaskTypes.QueryTranslation, request.TaskType);
        Assert.Equal(DataClassifications.Internal, request.Classification);
        Assert.True(request.ExpectJson);
        Assert.Contains("invoices (Sales invoices): total_gross:number, due_date:date", request.SystemPrompt, StringComparison.Ordinal);
        Assert.Contains("Today is 2026-06-15.", request.SystemPrompt, StringComparison.Ordinal);
        Assert.Contains("&lt;system", request.Prompt, StringComparison.Ordinal);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => h.Translator.AnswerAsync(null!, default));
    }

    [Fact]
    public async Task Translator_RefusesWhenTheRegistryIsEmptyOrTheAnswerIsUnreadable()
    {
        var empty = new AiCopilotHarness();
        empty.Governed.SetupGet(g => g.Entities).Returns([]);
        var unreadable = new AiCopilotHarness();
        unreadable.Governed.SetupGet(g => g.Entities).Returns([Invoices]);
        unreadable.Base.Gateway.Answer = "I do not know";

        var noRegistry = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => empty.Translator.AnswerAsync("question", default));
        var notUnderstood = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => unreadable.Translator.AnswerAsync("question", default));

        Assert.Equal(AiCognitiveErrors.QueryRefused, noRegistry.Code);
        Assert.Empty(empty.Base.Gateway.Requests);
        Assert.Equal(AiCognitiveErrors.QueryRefused, notUnderstood.Code);
        Assert.Contains("Rephrase", notUnderstood.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Query_InAnalyticsModeAnswersWithTheGovernedQuery()
    {
        var h = Analytics();

        var answer = await Handler(h).Handle(Ask("Unpaid invoices", QueryCopilotCommand.Analytics), default);

        Assert.Equal("analytics", answer.Mode);
        Assert.Null(answer.Answer);
        Assert.Equal("Unpaid", answer.Explanation);
        Assert.Equal("invoices", answer.Query!.Value.GetProperty("entity").GetString());
        Assert.Equal(JsonValueKind.Array, answer.Data!.Value.ValueKind);
        Assert.Equal("bar", answer.Visualization!.Value.GetProperty("type").GetString());
        Assert.Single(answer.Citations);
    }

    [Fact]
    public async Task Query_InAnalyticsModeDoesNotFallBackToTheIndex()
    {
        var h = new AiCopilotHarness();
        h.Governed.SetupGet(g => g.Entities).Returns([]);

        var failure = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Handler(h).Handle(Ask("Unpaid invoices", QueryCopilotCommand.Analytics), default));

        Assert.Equal(AiCognitiveErrors.QueryRefused, failure.Code);
    }

    [Fact]
    public async Task Query_InAutoModeTriesAnalyticsFirst()
    {
        var h = Analytics();

        var answer = await Handler(h).Handle(Ask("Unpaid invoices", mode: null), default);

        Assert.Equal("analytics", answer.Mode);
    }

    [Fact]
    public async Task Query_InAutoModeFallsBackToTheIndexWhenAnalyticsIsRefused()
    {
        var h = new AiCopilotHarness();
        h.Governed.SetupGet(g => g.Entities).Returns([]);
        var contact = h.Base.AddContact(company: "Rossi SA");
        var invoice = h.AddInvoice(contact, "INV-77", 250.5m);
        _ = await h.Index.RebuildAsync(default);
        h.Base.Gateway.Answer = "{\"answer\":\"The invoice INV-77 is open.\",\"used_refs\":[\"invoice:" + invoice.Id.ToString("D") + "\",7]}";

        var answer = await Handler(h).Handle(Ask("Is invoice INV-77 total 250.50 CHF open?", QueryCopilotCommand.Auto), default);

        Assert.Equal("knowledge", answer.Mode);
        Assert.Equal("The invoice INV-77 is open.", answer.Answer);
        Assert.Null(answer.Query);
        var used = answer.Citations.Single(c => c.GetProperty("used").GetBoolean());
        Assert.Equal("invoice", used.GetProperty("type").GetString());
        Assert.Equal(invoice.Id.ToString("D"), used.GetProperty("id").GetString());
        Assert.Equal("/invoices/" + invoice.Id.ToString("D"), used.GetProperty("route").GetString());
        var request = Assert.Single(h.Base.Gateway.Requests);
        Assert.Equal(AiTaskTypes.Chat, request.TaskType);
        Assert.Equal(DataClassifications.ConfidentialPii, request.Classification);
        Assert.Contains("<knowledge_passage ref=\"invoice:" + invoice.Id.ToString("D") + "\">", request.Prompt, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Query_InKnowledgeModeAnswersFromThePassagesEvenWhenTheModelDoesNotReturnJson()
    {
        var h = new AiCopilotHarness();
        _ = await h.Index.RebuildAsync(default);
        h.Base.Gateway.Answer = "Plain text answer";

        var answer = await Handler(h).Handle(Ask("What is the Swiss VAT standard rate MWST?", QueryCopilotCommand.Knowledge), default);

        Assert.Equal("Plain text answer", answer.Answer);
        Assert.NotEmpty(answer.Citations);
        Assert.All(answer.Citations, c => Assert.False(c.GetProperty("used").GetBoolean()));
        Assert.Contains(answer.Citations, c => string.Equals(c.GetProperty("id").GetString(), "ch_vat_rates", StringComparison.Ordinal));
        Assert.Empty(h.Governed.Invocations);
    }

    [Fact]
    public async Task Query_InKnowledgeModeWithAnEmptyIndexExplainsThatNothingIsRelevant()
    {
        var h = new AiCopilotHarness();

        var answer = await Handler(h).Handle(Ask("What is the Swiss VAT?", QueryCopilotCommand.Knowledge), default);

        Assert.Equal("knowledge", answer.Mode);
        Assert.Null(answer.Answer);
        Assert.Equal(QueryCopilotCommandHandler.NothingRelevant, answer.Explanation);
        Assert.Empty(answer.Citations);
        Assert.Empty(h.Base.Gateway.Requests);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Handler(h).Handle(null!, default));
    }

    [Fact]
    public async Task Query_InAutoModeDoesNotSwallowAForbiddenQuery()
    {
        var h = new AiCopilotHarness();
        h.Governed.SetupGet(g => g.Entities).Returns([Invoices]);
        h.Governed
            .Setup(g => g.ExecuteAsync(It.IsAny<JsonObject>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ForbiddenAccessException("forbidden_entity", "The user may not read the entity."));
        h.Base.Gateway.Answer = /*lang=json,strict*/ "{\"entity\":\"invoices\"}";

        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler(h).Handle(Ask("Unpaid invoices", QueryCopilotCommand.Auto), default));
    }

    [Fact]
    public void QueryValidator_ChecksTheQuestionAndTheMode()
    {
        var validator = new QueryCopilotCommandValidator();

        Assert.True(validator.Validate(Ask("Why?!", QueryCopilotCommand.Knowledge)).IsValid);
        Assert.Contains(validator.Validate(new QueryCopilotCommand()).Errors, e => string.Equals(e.PropertyName, "question", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(Ask("ab", mode: null)).Errors, e => string.Equals(e.PropertyName, "question", StringComparison.Ordinal) && e.ErrorMessage.Contains("at least 3", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(Ask(new string('q', 2001), mode: null)).Errors, e => string.Equals(e.PropertyName, "question", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(Ask("Valid question", "sql")).Errors, e => string.Equals(e.PropertyName, "mode", StringComparison.Ordinal));
    }

    private static QueryCopilotCommand Ask(string question, string? mode) => new()
    {
        Question = new Optional<string?>(question),
        Mode = mode is null ? default : new Optional<string?>(mode),
    };

    private static QueryCopilotCommandHandler Handler(AiCopilotHarness h) =>
        new(h.Translator, h.Index, h.Base.Gateway, h.Base.User.Object);

    private static AiCopilotHarness Analytics()
    {
        var h = new AiCopilotHarness();
        h.Governed.SetupGet(g => g.Entities).Returns([Invoices]);
        h.Governed
            .Setup(g => g.ExecuteAsync(It.IsAny<JsonObject>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new GovernedQueryResult(
                JsonElement.Parse("[{\"id\":1}]"),
                JsonElement.Parse("{\"type\":\"bar\"}"),
                [JsonElement.Parse("{\"type\":\"invoice\",\"reference\":\"1\"}")]));
        h.Base.Gateway.Answer = /*lang=json,strict*/ "{\"entity\":\"invoices\",\"explanation\":\"Unpaid\"}";
        return h;
    }
}
