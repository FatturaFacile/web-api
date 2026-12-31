// <copyright file="AiOrchestratorRagTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Application.AiOrchestrator.Orchestration;
using FatturaFacile.Application.AiOrchestrator.Rag;
using FatturaFacile.Domain.AiOrchestrator;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AiOrchestratorRagTests(AiDriverFactory factory) : IClassFixture<AiDriverFactory>
{
    private const string Root = AiOrchestratorTestSupport.Root;
    private const string Upsert = Root + "/rag/embeddings/upsert";
    private const string Search = Root + "/rag/search";

    private static readonly object EmbeddingPolicy = new { primary_provider = "LocalOllama", model_identifier = "nomic-embed-text", data_residency_mode = "CloudAllowed" };

    [Fact]
    public async Task Upsert_StoresTheChunksAndSearchRanksThem()
    {
        var world = await factory.SeedAiWorldAsync("OrchRagRank");
        using var owner = await ReadyOwnerAsync(factory, world);

        using var invoice = await IndexAsync(owner, "invoice", "INV-1", "Invoice for the customer Rossi", metadata: new { number = "INV-1" });
        using var payroll = await IndexAsync(owner, "payslip", "PAY-1", "The payroll of March");
        using var search = await owner.PostAsJsonAsync(Search, new { query = "which invoice is open" });

        Assert.Equal(HttpStatusCode.OK, invoice.StatusCode);
        var stored = (await invoice.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, stored.GetProperty("chunks").GetInt32());
        Assert.Equal("LocalOllama", stored.GetProperty("provider").GetString());
        Assert.Equal("nomic-embed-text", stored.GetProperty("model").GetString());
        Assert.Equal("0.000000", stored.GetProperty("cost").GetString());
        Assert.Equal(HttpStatusCode.OK, payroll.StatusCode);
        var hits = (await search.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, hits.GetArrayLength());
        Assert.Equal("INV-1", hits[0].GetProperty("source_entity_id").GetString());
        Assert.Equal("invoice", hits[0].GetProperty("source_entity_type").GetString());
        Assert.Equal(0, hits[0].GetProperty("chunk_index").GetInt32());
        Assert.Equal("Invoice for the customer Rossi", hits[0].GetProperty("chunk_text").GetString());
        Assert.Equal("INV-1", hits[0].GetProperty("metadata").GetProperty("number").GetString());
        Assert.Equal("LocalOllama", hits[0].GetProperty("metadata").GetProperty("embedding_provider").GetString());
        Assert.Equal(JsonValueKind.Null, hits[0].GetProperty("required_rbac_permission").ValueKind);
        Assert.True(hits[0].GetProperty("score").GetDouble() > hits[1].GetProperty("score").GetDouble());
        Assert.Equal("PAY-1", hits[1].GetProperty("source_entity_id").GetString());
    }

    [Fact]
    public async Task Upsert_ReplacesTheEarlierChunksOfTheRecord()
    {
        var world = await factory.SeedAiWorldAsync("OrchRagReplace");
        using var owner = await ReadyOwnerAsync(factory, world);
        var longText = string.Join("\n\n", Enumerable.Range(0, 4).Select(i => "invoice paragraph " + i.ToString(CultureInfo.InvariantCulture) + " " + new string('x', 700)));

        using var many = await IndexAsync(owner, "invoice", "INV-9", longText);
        using var first = await owner.PostAsJsonAsync(Search, new { query = "invoice", limit = 50 });
        using var one = await IndexAsync(owner, "invoice", "INV-9", "A customer note");
        using var second = await owner.PostAsJsonAsync(Search, new { query = "invoice", limit = 50 });

        var chunks = (await many.ReadJsonAsync()).GetProperty("data").GetProperty("chunks").GetInt32();
        Assert.True(chunks > 1);
        Assert.Equal(chunks, (await first.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await one.ReadJsonAsync()).GetProperty("data").GetProperty("chunks").GetInt32());
        var remaining = (await second.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("A customer note", Assert.Single(remaining.EnumerateArray()).GetProperty("chunk_text").GetString());
    }

    [Fact]
    public async Task Upsert_OfABlankTextRemovesTheChunksWithoutCallingTheModel()
    {
        var world = await factory.SeedAiWorldAsync("OrchRagBlank");
        using var owner = await ReadyOwnerAsync(factory, world);
        using var stored = await IndexAsync(owner, "invoice", "INV-2", "an invoice");
        factory.Driver.EmbedCalls.Clear();

        using var cleared = await owner.PostAsJsonAsync(Upsert, new { source_entity_type = "invoice", source_entity_id = "INV-2", text = (string?)null });
        // The search below embeds its query: only the calls of the upsert count
        var embeddedByTheUpsert = factory.Driver.EmbedCalls.ToList();
        using var search = await owner.PostAsJsonAsync(Search, new { query = "invoice" });

        var data = (await cleared.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, data.GetProperty("chunks").GetInt32());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("provider").ValueKind);
        Assert.Equal("0.000000", data.GetProperty("cost").GetString());
        Assert.Empty(embeddedByTheUpsert);
        Assert.Equal(0, (await search.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Upsert_AcceptsAListAsMetadata()
    {
        var world = await factory.SeedAiWorldAsync("OrchRagMetadataList");
        using var owner = await ReadyOwnerAsync(factory, world);

        using var stored = await IndexAsync(owner, "note", "N-1", "a customer note", metadata: new[] { "a", "b" });
        using var search = await owner.PostAsJsonAsync(Search, new { query = "customer" });

        Assert.Equal(HttpStatusCode.OK, stored.StatusCode);
        var metadata = (await search.ReadJsonAsync()).GetProperty("data")[0].GetProperty("metadata");
        Assert.Equal("a", metadata.GetProperty("0").GetString());
        Assert.Equal("b", metadata.GetProperty("1").GetString());
    }

    [Fact]
    public async Task Search_NeverReturnsAChunkTheCallerMayNotRead()
    {
        var world = await factory.SeedAiWorldAsync("OrchRagPermissions");
        using var owner = await ReadyOwnerAsync(factory, world);
        var (_, plain) = await factory.AddMemberAsync(world.Tenant, "ragplain", "sales_manager");
        var (_, exact) = await factory.AddMemberAsync(world.Tenant, "ragexact", "sales_manager", "payroll.view");
        var (_, wildcard) = await factory.AddMemberAsync(world.Tenant, "ragwild", "sales_manager", "payroll.*");
        var (_, everything) = await factory.AddMemberAsync(world.Tenant, "ragall", "sales_manager", "*");
        var (_, admin) = await factory.AddMemberAsync(world.Tenant, "ragadmin", TenantRoles.Admin);
        using var open = await IndexAsync(owner, "invoice", "OPEN", "an open invoice");
        using var restricted = await IndexAsync(owner, "payslip", "SECRET", "an invoice of payroll", "payroll.view");
        using var other = await IndexAsync(owner, "payslip", "OTHER", "an invoice of payroll again", "payroll.export");

        async Task<List<string>> VisibleTo(string email)
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var response = await client.PostAsJsonAsync(Search, new { query = "invoice payroll", limit = 50 });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(h => h.GetProperty("source_entity_id").GetString()!).Order(StringComparer.Ordinal)];
        }

        Assert.Equal(["OPEN"], await VisibleTo(plain));
        Assert.Equal(["OPEN", "SECRET"], await VisibleTo(exact));
        Assert.Equal(["OPEN", "OTHER", "SECRET"], await VisibleTo(wildcard));
        Assert.Equal(["OPEN", "OTHER", "SECRET"], await VisibleTo(everything));
        Assert.Equal(["OPEN", "OTHER", "SECRET"], await VisibleTo(admin));
        Assert.Equal(["OPEN", "OTHER", "SECRET"], await VisibleTo(world.OwnerEmail));
    }

    [Fact]
    public async Task Search_FiltersByRecordTypeAndLimit()
    {
        var world = await factory.SeedAiWorldAsync("OrchRagFilters");
        using var owner = await ReadyOwnerAsync(factory, world);
        foreach (var index in Enumerable.Range(0, 3))
        {
            using var invoice = await IndexAsync(owner, "invoice", "I-" + index.ToString(CultureInfo.InvariantCulture), "an invoice " + index.ToString(CultureInfo.InvariantCulture));
            using var customer = await IndexAsync(owner, "customer", "C-" + index.ToString(CultureInfo.InvariantCulture), "a customer " + index.ToString(CultureInfo.InvariantCulture));
        }

        using var typed = await owner.PostAsJsonAsync(Search, new { query = "customer", entity_types = new[] { "customer" }, limit = 50 });
        using var limited = await owner.PostAsJsonAsync(Search, new { query = "customer", limit = 2 });
        using var defaults = await owner.PostAsJsonAsync(Search, new { query = "customer" });
        using var empty = await owner.PostAsJsonAsync(Search, new { query = "customer", entity_types = Array.Empty<string>() });

        var typedHits = (await typed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(3, typedHits.GetArrayLength());
        Assert.All(typedHits.EnumerateArray(), h => Assert.Equal("customer", h.GetProperty("source_entity_type").GetString()));
        Assert.Equal(2, (await limited.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(6, (await defaults.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(6, (await empty.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Rag_IsIsolatedBetweenCompanies()
    {
        var world = await factory.SeedAiWorldAsync("OrchRagIsolation");
        using var owner = await ReadyOwnerAsync(factory, world);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        await foreign.SetPolicyAsync("TextEmbeddingsRag", EmbeddingPolicy);
        using var own = await IndexAsync(owner, "invoice", "SHARED-ID", "an invoice of ours");
        using var theirs = await IndexAsync(foreign, "invoice", "SHARED-ID", "an invoice of theirs");

        using var ourSearch = await owner.PostAsJsonAsync(Search, new { query = "invoice" });
        using var theirSearch = await foreign.PostAsJsonAsync(Search, new { query = "invoice" });

        Assert.Equal("an invoice of ours", Assert.Single((await ourSearch.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("chunk_text").GetString());
        Assert.Equal("an invoice of theirs", Assert.Single((await theirSearch.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("chunk_text").GetString());
        var rows = await factory.InGlobalScopeAsync(context => context.Set<RagVectorDocumentChunk>().IgnoreQueryFilters().CountAsync(c => c.SourceEntityId == "SHARED-ID"));
        Assert.Equal(2, rows);
    }

    [Fact]
    public async Task Upsert_ValidatesTheBody()
    {
        var world = await factory.SeedAiWorldAsync("OrchRagValidation");
        using var owner = await ReadyOwnerAsync(factory, world);

        var cases = new (object Body, string Field)[]
        {
            (new { }, "source_entity_type"),
            (new { source_entity_type = "invoice", text = "x" }, "source_entity_id"),
            (new { source_entity_type = "invoice", source_entity_id = "1" }, "text"),
            (new { source_entity_type = new string('a', 81), source_entity_id = "1", text = "x" }, "source_entity_type"),
            (new { source_entity_type = "invoice", source_entity_id = new string('1', 65), text = "x" }, "source_entity_id"),
            (new { source_entity_type = "invoice", source_entity_id = "1", text = new string('a', 500001) }, "text"),
            (new { source_entity_type = "invoice", source_entity_id = "1", text = "x", required_rbac_permission = new string('a', 121) }, "required_rbac_permission"),
            (new { source_entity_type = "invoice", source_entity_id = "1", text = 5 }, "text"),
            (new { source_entity_type = "invoice", source_entity_id = "1", text = "x", metadata = "scalar" }, "metadata"),
        };
        foreach (var (body, field) in cases)
        {
            using var response = await owner.PostAsJsonAsync(Upsert, body);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).GetProperty("errors").TryGetProperty(field, out _), field);
        }

        Assert.Empty(factory.Driver.EmbedCalls);
    }

    [Fact]
    public async Task Upsert_AppliesTheDomainRulesOfTheReference()
    {
        var world = await factory.SeedAiWorldAsync("OrchRagRules");
        using var owner = await ReadyOwnerAsync(factory, world);
        var manyParagraphs = string.Join("\n\n", Enumerable.Range(0, 201).Select(i => "paragraph " + i.ToString(CultureInfo.InvariantCulture) + " " + new string('y', 1000)));

        using var badType = await IndexAsync(owner, "1invoice", "1", "x");
        using var badId = await IndexAsync(owner, "invoice", "   ", "x");
        using var badPermission = await IndexAsync(owner, "invoice", "1", "x", "pay roll");
        using var tooMany = await IndexAsync(owner, "invoice", "1", manyParagraphs);

        Assert.Equal(AiOrchestratorErrors.RagEntityInvalid, await badType.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badId.StatusCode);
        Assert.Equal(AiOrchestratorErrors.RagPermissionInvalid, await badPermission.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        Assert.Equal(AiOrchestratorErrors.RagTooManyChunks, await tooMany.ProblemCodeAsync());
        Assert.Empty(factory.Driver.EmbedCalls);
    }

    [Fact]
    public async Task Upsert_RefusesWhatTheProviderReturnsWrong()
    {
        var world = await factory.SeedAiWorldAsync("OrchRagProvider");
        using var owner = await ReadyOwnerAsync(factory, world);

        factory.Driver.Embed = (_, _) => new ProviderResponse(string.Empty, 1, 0, []);
        using var missing = await IndexAsync(owner, "invoice", "1", "an invoice");
        factory.Driver.Embed = (_, texts) => new ProviderResponse(string.Empty, 1, 0, [.. texts.Select(_ => (IReadOnlyList<double>)[])]);
        using var empty = await IndexAsync(owner, "invoice", "1", "an invoice");
        factory.Driver.Embed = (_, texts) => new ProviderResponse(string.Empty, 1, 0, [.. texts.Select(_ => (IReadOnlyList<double>)new double[RagChunkStore.Dimension + 1])]);
        using var tooLong = await IndexAsync(owner, "invoice", "1", "an invoice");
        factory.Driver.Embed = (_, _) => throw AiOrchestratorErrors.Unavailable("LocalOllama", "down");
        using var down = await IndexAsync(owner, "invoice", "1", "an invoice");

        Assert.Equal(HttpStatusCode.BadGateway, missing.StatusCode);
        Assert.Equal(AiOrchestratorErrors.ProviderBadResponse, await missing.ProblemCodeAsync());
        Assert.Equal(AiOrchestratorErrors.EmbeddingEmpty, await empty.ProblemCodeAsync());
        Assert.Equal(AiOrchestratorErrors.EmbeddingDimensionExceeded, await tooLong.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.ServiceUnavailable, down.StatusCode);
    }

    [Fact]
    public async Task Upsert_WithoutAnEmbeddingPolicy_IsNotFound()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchRagNoPolicy");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var index = await IndexAsync(owner, "invoice", "1", "an invoice");
        using var search = await owner.PostAsJsonAsync(Search, new { query = "invoice" });

        Assert.Equal(HttpStatusCode.NotFound, index.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, search.StatusCode);
    }

    [Fact]
    public async Task Upsert_OnAHostedProvider_ScrubsThePersonalDataOfTheText()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchRagScrub");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("TextEmbeddingsRag", new { primary_provider = "OpenAi", model_identifier = "text-embedding-3-small", api_key = "sk-test-1234", data_residency_mode = "CloudAllowed" });

        using var response = await IndexAsync(owner, "customer", "C-1", "The customer writes from mario@rossi.ch");

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, data.GetProperty("pii_redacted_count").GetInt32());
        Assert.Equal("The customer writes from [EMAIL_01]", Assert.Single(Assert.Single(factory.Driver.EmbedCalls).Texts));
        using var search = await owner.PostAsJsonAsync(Search, new { query = "customer" });
        Assert.Equal("The customer writes from mario@rossi.ch", Assert.Single((await search.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("chunk_text").GetString());
    }

    [Fact]
    public async Task Search_RefusesWhatTheProviderReturnsWrong()
    {
        var world = await factory.SeedAiWorldAsync("OrchRagSearchProvider");
        using var owner = await ReadyOwnerAsync(factory, world);
        factory.Driver.Embed = (_, _) => new ProviderResponse(string.Empty, 1, 0, []);

        using var response = await owner.PostAsJsonAsync(Search, new { query = "invoice" });

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.Equal(AiOrchestratorErrors.ProviderBadResponse, await response.ProblemCodeAsync());
    }

    [Fact]
    public async Task Search_ValidatesTheBody()
    {
        var world = await factory.SeedAiWorldAsync("OrchRagSearchValidation");
        using var owner = await ReadyOwnerAsync(factory, world);

        var cases = new (object Body, string Field)[]
        {
            (new { }, "query"),
            (new { query = new string('a', 20001) }, "query"),
            (new { query = "x", entity_types = Enumerable.Range(0, 21).Select(i => "t" + i.ToString(CultureInfo.InvariantCulture)).ToArray() }, "entity_types"),
            (new { query = "x", entity_types = new[] { new string('a', 81) } }, "entity_types.0"),
            (new { query = "x", entity_types = new[] { 1 } }, "entity_types.0"),
            (new { query = "x", limit = 0 }, "limit"),
            (new { query = "x", limit = 51 }, "limit"),
            (new { query = "x", limit = "many" }, "limit"),
        };
        foreach (var (body, field) in cases)
        {
            using var response = await owner.PostAsJsonAsync(Search, body);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).GetProperty("errors").TryGetProperty(field, out _), field);
        }

        Assert.Empty(factory.Driver.EmbedCalls);
    }

    [Fact]
    public async Task Rag_IsGuardedByTheModules()
    {
        factory.Driver.Reset();
        var world = await factory.SeedAiWorldAsync("OrchRagAccess");
        using var owner = await ReadyOwnerAsync(factory, world);
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "ragdenied", TenantRoles.Admin, "deny:ai_orchestrator_invoke");
        var upsertBody = new { source_entity_type = "invoice", source_entity_id = "1", text = "an invoice" };
        var searchBody = new { query = "invoice" };

        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var anonymousUpsert = await anonymous.PostAsJsonAsync(Upsert, upsertBody);
        using var anonymousSearch = await anonymous.PostAsJsonAsync(Search, searchBody);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousUpsert.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousSearch.StatusCode);
        foreach (var email in new[] { world.MemberEmail, world.ReaderEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var index = await client.PostAsJsonAsync(Upsert, upsertBody);
            using var find = await client.PostAsJsonAsync(Search, searchBody);
            Assert.Equal(HttpStatusCode.Forbidden, index.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, find.StatusCode);
        }

        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var deniedSearch = await denied.PostAsJsonAsync(Search, searchBody);
        Assert.Equal(HttpStatusCode.Forbidden, deniedSearch.StatusCode);
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var salesIndex = await sales.PostAsJsonAsync(Upsert, upsertBody);
        using var salesSearch = await sales.PostAsJsonAsync(Search, searchBody);
        Assert.Equal(HttpStatusCode.Forbidden, salesIndex.StatusCode);
        Assert.Equal(HttpStatusCode.OK, salesSearch.StatusCode);
    }

    [Fact]
    public async Task Upsert_HonoursAnIdempotencyKey()
    {
        var world = await factory.SeedAiWorldAsync("OrchRagIdempotent");
        using var owner = await ReadyOwnerAsync(factory, world);
        var key = Guid.NewGuid().ToString("N");
        var body = new { source_entity_type = "invoice", source_entity_id = "IDEM", text = "an invoice" };

        using var first = await owner.PostIdempotentAsync(Upsert, body, key);
        using var second = await owner.PostIdempotentAsync(Upsert, body, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        _ = Assert.Single(factory.Driver.EmbedCalls);
    }

    [Fact]
    public async Task Rag_WithoutAProviderDriver_ReportsTheServiceAsUnavailable()
    {
        await using var plain = new ApiFactory();
        var world = await plain.SeedAiWorldAsync("OrchRagDefaultDriver");
        using var owner = await plain.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("TextEmbeddingsRag", EmbeddingPolicy);

        using var index = await IndexAsync(owner, "invoice", "1", "an invoice");
        using var search = await owner.PostAsJsonAsync(Search, new { query = "invoice" });

        Assert.Equal(HttpStatusCode.ServiceUnavailable, index.StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, search.StatusCode);
    }

    private static async Task<HttpClient> ReadyOwnerAsync(AiDriverFactory factory, AiWorld world)
    {
        factory.Driver.Reset();
        var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await owner.SetPolicyAsync("TextEmbeddingsRag", EmbeddingPolicy);
        return owner;
    }

    private static Task<HttpResponseMessage> IndexAsync(HttpClient client, string type, string id, string text, string? permission = null, object? metadata = null) =>
        client.PostAsJsonAsync(Upsert, new { source_entity_type = type, source_entity_id = id, text, required_rbac_permission = permission, metadata });
}
