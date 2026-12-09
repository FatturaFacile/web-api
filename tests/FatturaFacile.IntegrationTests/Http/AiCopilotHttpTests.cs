// <copyright file="AiCopilotHttpTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Copilot;
using FatturaFacile.Application.AiCognitive.Insights;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AiCopilotHttpTests(AiGatewayFactory factory) : IClassFixture<AiGatewayFactory>
{
    private const string Root = AiCognitiveTestSupport.Root;

    private const string CodingAnswer = /*lang=json,strict*/ "{\"account_code\":\"6500\",\"vat_code\":\"MWST81\",\"cost_center_code\":\"CC1\",\"overall_confidence\":0.9,\"reasoning\":\"Office supplies\"}";

    private static readonly object CodingBody = new { description = "Papeterie Muller office paper", amount = 120.5, counterparty = "Papeterie Muller", source_type = "bank_transaction", source_reference = "tx-1" };

    public static TheoryData<string, string> Posts { get; } = new()
    {
        { "/accounting/coding", "POST" },
        { "/accounting/reconciliation", "POST" },
        { "/copilot/query", "POST" },
        { "/copilot/drafts", "POST" },
        { "/copilot/index/rebuild", "POST" },
        { "/insights/generate", "POST" },
        { "/insights", "GET" },
    };

    [Theory]
    [MemberData(nameof(Posts))]
    public async Task EveryEndpoint_RequiresAuthentication(string path, string method)
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.SendAsync(new HttpRequestMessage(new HttpMethod(method), Root + path));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Coding_ProposesTheCodesOfTheCompanyAndReusesTheOpenSuggestion()
    {
        var world = await factory.SeedAiWorldAsync("Coding");
        await factory.SeedCodingListsAsync(world.Tenant);
        factory.Gateway.Answer = CodingAnswer;
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);

        using var first = await sales.PostAsJsonAsync(Root + "/accounting/coding", CodingBody);
        using var second = await sales.PostAsJsonAsync(Root + "/accounting/coding", CodingBody);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var data = (await first.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("accounting_coding", data.GetProperty("kind").GetString());
        Assert.Equal("6500", data.GetProperty("proposed_payload").GetProperty("account_code").GetString());
        Assert.Equal("MWST81", data.GetProperty("proposed_payload").GetProperty("vat_code").GetString());
        Assert.Equal(data.Id(), (await second.ReadJsonAsync()).GetProperty("data").Id());
    }

    [Fact]
    public async Task Coding_RefusesEmptyListsUnreadableAnswersAndInvalidBodies()
    {
        var empty = await factory.SeedAiWorldAsync("CodingEmpty");
        var seeded = await factory.SeedAiWorldAsync("CodingBad");
        await factory.SeedCodingListsAsync(seeded.Tenant);
        using var emptySales = await factory.CreateBearerClientAsync(empty.SalesEmail);
        using var sales = await factory.CreateBearerClientAsync(seeded.SalesEmail);

        factory.Gateway.Answer = CodingAnswer;
        using var noLists = await emptySales.PostAsJsonAsync(Root + "/accounting/coding", CodingBody);
        factory.Gateway.Answer = "no json here";
        using var unreadable = await sales.PostAsJsonAsync(Root + "/accounting/coding", CodingBody);
        using var missing = await sales.PostAsJsonAsync(Root + "/accounting/coding", new { });
        using var types = await sales.PostAsJsonAsync(Root + "/accounting/coding", new { description = "valid text", amount = "abc", source_type = "document" });
        using var kind = await sales.PostAsJsonAsync(Root + "/accounting/coding", new { description = "valid text", source_type = "other" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noLists.StatusCode);
        Assert.Equal("ai_coding_lists_empty", await noLists.ProblemCodeAsync());
        Assert.Equal("ai_unreadable_coding", await unreadable.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, kind.StatusCode);
    }

    [Fact]
    public async Task Reconciliation_ProposesTheMatchOfTheCompanyOnly()
    {
        var world = await factory.SeedAiWorldAsync("Reconciliation");
        var invoice = await factory.SeedPayableInvoiceAsync(world.Tenant, "INV-2026-9", 250m);
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);

        using var found = await sales.PostAsJsonAsync(Root + "/accounting/reconciliation", new { });
        using var other = await foreign.PostAsJsonAsync(Root + "/accounting/reconciliation", new { });
        using var empty = await sales.SendAsync(new HttpRequestMessage(HttpMethod.Post, Root + "/accounting/reconciliation"));

        Assert.Equal(HttpStatusCode.OK, found.StatusCode);
        var match = Assert.Single((await found.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal("reconciliation_match", match.GetProperty("kind").GetString());
        Assert.Equal(invoice.ToString("D"), match.GetProperty("proposed_payload").GetProperty("invoice_id").GetString());
        Assert.Empty((await other.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
    }

    [Fact]
    public async Task JobEndpoints_RefuseAnInvalidLimitOrFlag()
    {
        var world = await factory.SeedAiWorldAsync("JobInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        foreach (var path in new[] { "/accounting/reconciliation", "/copilot/index/rebuild", "/insights/generate" })
        {
            using var low = await owner.PostAsJsonAsync(Root + path, new { limit = 0 });
            using var high = await owner.PostAsJsonAsync(Root + path, new { limit = 501 });
            using var flag = await owner.PostAsJsonAsync(Root + path, new { with_anomaly_scan = "maybe" });
            Assert.Equal(HttpStatusCode.UnprocessableEntity, low.StatusCode);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, high.StatusCode);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, flag.StatusCode);
        }
    }

    [Fact]
    public async Task Index_IsRebuiltOnlyByAdministratorsAndAnsweredFromTheCompanyOnly()
    {
        var world = await factory.SeedAiWorldAsync("Index");
        _ = await factory.SeedNotedInvoiceAsync(world.Tenant, "INV-Z", "ZEBRAFISH7781 special delivery");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);

        using var denied = await sales.PostAsJsonAsync(Root + "/copilot/index/rebuild", new { });
        using var first = await owner.PostAsJsonAsync(Root + "/copilot/index/rebuild", new { });
        using var second = await owner.PostAsJsonAsync(Root + "/copilot/index/rebuild", new { });
        using var foreignRebuild = await foreign.PostAsJsonAsync(Root + "/copilot/index/rebuild", new { });

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, first.StatusCode);
        var built = (await first.ReadJsonAsync()).GetProperty("data");
        Assert.False(built.GetProperty("queued").GetBoolean());
        Assert.True(built.GetProperty("indexed").GetInt32() >= 7);
        var again = (await second.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, again.GetProperty("indexed").GetInt32());
        Assert.Equal(built.GetProperty("indexed").GetInt32(), again.GetProperty("reused").GetInt32());
        Assert.Equal(HttpStatusCode.Accepted, foreignRebuild.StatusCode);
        Assert.Equal(2, await factory.CountAuditAsync(world.Tenant, AiAuditEvents.IndexRebuilt));

        factory.Gateway.Answer = /*lang=json,strict*/ "{\"answer\":\"Delivered.\",\"used_refs\":[]}";
        var question = new { question = "ZEBRAFISH7781 special delivery invoice", mode = "knowledge" };
        using var own = await sales.PostAsJsonAsync(Root + "/copilot/query", question);
        using var theirs = await foreign.PostAsJsonAsync(Root + "/copilot/query", question);

        var ownData = (await own.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("knowledge", ownData.GetProperty("mode").GetString());
        Assert.Equal("Delivered.", ownData.GetProperty("answer").GetString());
        Assert.Contains(ownData.GetProperty("citations").EnumerateArray(), c => string.Equals(c.GetProperty("type").GetString(), "invoice", StringComparison.Ordinal));
        var theirData = (await theirs.ReadJsonAsync()).GetProperty("data");
        Assert.DoesNotContain(theirData.GetProperty("citations").EnumerateArray(), c => string.Equals(c.GetProperty("type").GetString(), "invoice", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Query_FallsBackToTheIndexInAutoModeAndRefusesAnalyticsWithoutARegistry()
    {
        var world = await factory.SeedAiWorldAsync("Query");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);

        using var auto = await sales.PostAsJsonAsync(Root + "/copilot/query", new { question = "What is the Swiss VAT rate?" });
        using var analytics = await sales.PostAsJsonAsync(Root + "/copilot/query", new { question = "Unpaid invoices", mode = "analytics" });
        using var invalid = await sales.PostAsJsonAsync(Root + "/copilot/query", new { question = "ab", mode = "sql" });
        using var wrongType = await sales.PostAsJsonAsync(Root + "/copilot/query", new { question = 5 });

        Assert.Equal(HttpStatusCode.OK, auto.StatusCode);
        var data = (await auto.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("knowledge", data.GetProperty("mode").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("answer").ValueKind);
        Assert.Equal("ai_query_refused", await analytics.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
    }

    [Fact]
    public async Task Drafts_AreReturnedForReviewAndRefuseBadInput()
    {
        var world = await factory.SeedAiWorldAsync("Drafts");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var body = new { purpose = "payment_reminder", language = "de-CH", facts = new { customer = "Mario Rossi", amount = "CHF 100" }, instructions = "short" };

        factory.Gateway.Answer = /*lang=json,strict*/ "{\"subject\":\"Zahlungserinnerung\",\"body\":\"Guten Tag\"}";
        using var ok = await sales.PostAsJsonAsync(Root + "/copilot/drafts", body);
        factory.Gateway.Answer = "{}";
        using var unusable = await sales.PostAsJsonAsync(Root + "/copilot/drafts", body);
        using var invalid = await sales.PostAsJsonAsync(Root + "/copilot/drafts", new { purpose = "spam", language = "xx", facts = new { } });
        using var missing = await sales.PostAsJsonAsync(Root + "/copilot/drafts", new { });
        using var list = await sales.PostAsJsonAsync(Root + "/copilot/drafts", new { purpose = "customer_email", language = "en", facts = Array.Empty<string>().Append("a") });

        var data = (await ok.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Zahlungserinnerung", data.GetProperty("subject").GetString());
        Assert.Equal("de-CH", data.GetProperty("locale").GetString());
        Assert.Equal("ai_unreadable_draft", await unusable.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, list.StatusCode);
    }

    [Fact]
    public async Task Insights_GenerateTheRecommendationsAndAnomaliesAndShowThemOnTheDashboard()
    {
        var world = await factory.SeedAiWorldAsync("Insights");
        var customer = await factory.SeedLostCustomerAsync(world.Tenant);
        _ = await factory.SeedSwappedIbanInvoiceAsync(world.Tenant);
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var generated = await sales.PostAsJsonAsync(Root + "/insights/generate", new { });
        using var again = await sales.PostAsJsonAsync(Root + "/insights/generate", new { with_anomaly_scan = false });
        using var dashboard = await reader.GetAtAsync(Root + "/insights?horizon_days=30");
        using var readOnly = await reader.PostAsJsonAsync(Root + "/insights/generate", new { });

        var counts = (await generated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, counts.GetProperty("churn").GetInt32());
        Assert.Equal(1, counts.GetProperty("anomalies").GetInt32());
        Assert.Equal(0, (await again.ReadJsonAsync()).GetProperty("data").GetProperty("anomalies").GetInt32());
        var data = (await dashboard.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, data.GetProperty("cash_flow").ValueKind);
        Assert.Empty(data.GetProperty("payment_risk").EnumerateArray());
        var churn = Assert.Single(data.GetProperty("recommendations").EnumerateArray());
        Assert.Equal(customer.ToString("D"), churn.GetProperty("proposed_payload").GetProperty("customer_id").GetString());
        var anomaly = Assert.Single(data.GetProperty("anomalies").EnumerateArray());
        Assert.Equal("iban_change", anomaly.GetProperty("proposed_payload").GetProperty("rule").GetString());
        Assert.DoesNotContain("CH4431999123", anomaly.ToString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(2, await factory.CountAuditAsync(world.Tenant, AiAuditEvents.InsightsGenerated));
    }

    [Fact]
    public async Task Dashboard_RefusesAnInvalidFilterAndIsClosedToMembersWithoutAccess()
    {
        var world = await factory.SeedAiWorldAsync("Dashboard");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        using var horizon = await owner.GetAtAsync(Root + "/insights?horizon_days=0");
        using var status = await owner.GetAtAsync(Root + "/insights?status=nope");
        using var forbidden = await denied.GetAtAsync(Root + "/insights");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, horizon.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, status.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task TheDefaultsOfTheMissingModules_RefuseQueriesAndHaveNoSignals()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var executor = scope.ServiceProvider.GetRequiredService<IGovernedQueryExecutor>();
        var signals = scope.ServiceProvider.GetRequiredService<IPredictiveSignals>();

        Assert.Empty(executor.Entities);
        var failure = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => executor.ExecuteAsync(EmptyQuery(), default));
        Assert.Equal(AiCognitiveErrors.QueryRefused, failure.Code);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => executor.ExecuteAsync(null!, default));
        Assert.Null(await signals.CashFlowAsync(null, default));
        Assert.Empty(await signals.PaymentBehavioursAsync(default));
        Assert.Empty(await signals.ReorderCandidatesAsync(default));
        Assert.IsType<LocalHashEmbedder>(scope.ServiceProvider.GetRequiredService<IAiEmbedder>());
    }

#pragma warning disable IDE0028 // A JsonObject is not a collection expression target.
    private static System.Text.Json.Nodes.JsonObject EmptyQuery() => new();
#pragma warning restore IDE0028
}
