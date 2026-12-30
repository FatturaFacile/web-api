// <copyright file="ProcurementRfqsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementRequisitionsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementRfqsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementRfqsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_Returns201WithTheDraftItsLinesAndInvitations()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqStore");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Rfqs, Draft([supplier]));
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("draft", data.GetProperty("status").GetString());
        Assert.StartsWith("RFQ-", data.GetProperty("rfq_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(1, data.GetProperty("lines").GetArrayLength());
        Assert.Equal(1, data.GetProperty("invitations").GetArrayLength());
        Assert.Equal("EUR", data.GetProperty("currency_code").GetString());
        Assert.Equal(60, data.GetProperty("evaluation_weights").GetProperty("price_weight").GetInt32());
        Assert.Equal([("draft", 1, 1)], (await factory.RfqsOfTenantAsync(world.Tenant)).Select(r => (r.Status, r.Lines, r.Invitations)));
    }

    [Fact]
    public async Task Store_AcceptsAResponseDeadlineAndSealedBiddingAndCustomWeights()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqStoreAlt");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Rfqs, new
        {
            title = "Sealed",
            response_deadline = DateTime.UtcNow.AddDays(5).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            sealed_bidding = true,
            incoterms = "DAP",
            notes = "Handle with care",
            evaluation_weights = new { price_weight = 50, lead_time_weight = 30, supplier_rating_weight = 20 },
            supplier_ids = new[] { supplier },
            lines = new[] { new { description = "Crate", quantity = 2, required_by_date = DateTime.UtcNow.AddDays(30).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) } },
        });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.True(data.GetProperty("sealed_bidding").GetBoolean());
        Assert.Equal("DAP", data.GetProperty("incoterms").GetString());
        Assert.Equal(50, data.GetProperty("evaluation_weights").GetProperty("price_weight").GetInt32());
    }

    [Fact]
    public async Task Store_RejectsAnEmptyBodyWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqStoreInvalid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Rfqs, new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["lines", "response_deadline", "submission_deadline", "supplier_ids", "title"], await response.ErrorKeysAsync());
        Assert.Empty(await factory.RfqsOfTenantAsync(world.Tenant));
    }

    [Fact]
    public async Task Store_RejectsWeightsThatDoNotSumToOneHundredAndWrongTypes()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqStoreWeights");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var weights = await http.PostAsJsonAsync(Rfqs, new
        {
            title = "W",
            submission_deadline = DateTime.UtcNow.AddDays(5).ToString("o", System.Globalization.CultureInfo.InvariantCulture),
            evaluation_weights = new { price_weight = 10, lead_time_weight = 10, supplier_rating_weight = 10 },
            supplier_ids = new[] { supplier },
            lines = new[] { new { description = "L", quantity = 1 } },
        });
        using var types = await http.PostAsJsonAsync(Rfqs, new { title = 5, sealed_bidding = "maybe", supplier_ids = "x", lines = "y" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, weights.StatusCode);
        Assert.Equal(["evaluation_weights"], await weights.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
    }

    [Fact]
    public async Task Store_RejectsASupplierOfAnotherTenant()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqStoreForeign");
        var foreign = await factory.SeedProcurementWorldAsync("RfqStoreForeignOther");
        var foreignSupplier = await factory.AddSupplierAsync(foreign.Tenant, "FOR-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Rfqs, Draft([foreignSupplier]));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("supplier_ids.0", await response.ErrorKeysAsync());
        Assert.Empty(await factory.RfqsOfTenantAsync(world.Tenant));
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheSameResponse()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqStoreIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = Guid.NewGuid().ToString("N");

        // The same body twice: a new draft would carry another deadline, and the key would be refused
        var draft = Draft([supplier]);

        using var first = await http.PostIdempotentAsync(Rfqs, draft, key);
        using var second = await http.PostIdempotentAsync(Rfqs, draft, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await second.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Single(await factory.RfqsOfTenantAsync(world.Tenant));
    }

    [Fact]
    public async Task Index_FiltersSearchesSortsAndPages()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqIndex");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.CreateRfqAsync([supplier], "Alpha laptops");
        var published = await http.CreateRfqAsync([supplier], "Beta monitors");
        await http.PublishRfqAsync(published);
        _ = await http.CreateRfqAsync([supplier], "Gamma chairs");

        var all = await http.ReadDataAsync(Rfqs);
        var drafts = await http.ReadDataAsync(Rfqs + "?status=draft");
        var search = await http.ReadDataAsync(Rfqs + "?search=monitors");
        var sorted = await http.ReadDataAsync(Rfqs + "?sort=-title");
        var paged = await http.ReadDataAsync(Rfqs + "?per_page=1&page=2");
        var future = await http.ReadDataAsync(Rfqs + "?date_from=2999-01-01");
        var past = await http.ReadDataAsync(Rfqs + "?date_to=2000-01-01");

        Assert.Equal(3, all.GetArrayLength());
        Assert.Equal(2, drafts.GetArrayLength());
        Assert.Equal(published.ToString(), search[0].Id());
        Assert.Equal("Gamma chairs", sorted[0].GetProperty("title").GetString());
        Assert.Equal(1, paged.GetArrayLength());
        Assert.Equal(0, future.GetArrayLength());
        Assert.Equal(0, past.GetArrayLength());
    }

    [Fact]
    public async Task Index_ListsOnlyTheRfqsOfTheTenant()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqIndexTenancy");
        var foreign = await factory.SeedProcurementWorldAsync("RfqIndexTenancyOther");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var foreignSupplier = await factory.AddSupplierAsync(foreign.Tenant, "FOR-1");
        using var own = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var other = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var mine = await own.CreateRfqAsync([supplier]);
        _ = await other.CreateRfqAsync([foreignSupplier]);

        var list = await own.ReadDataAsync(Rfqs);

        Assert.Equal([mine.ToString()], list.EnumerateArray().Select(r => r.Id()));
    }

    [Fact]
    public async Task Show_ReturnsTheRfqWithLinesAndSuppliers()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqShow");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1", "Acme");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRfqAsync([supplier]);

        var data = await http.ReadDataAsync($"{Rfqs}/{id}");

        Assert.Equal(id.ToString(), data.Id());
        Assert.Equal(1, data.GetProperty("lines").GetArrayLength());
        Assert.Equal(1, data.GetProperty("suppliers").GetArrayLength());
        Assert.Equal("Acme", data.GetProperty("suppliers")[0].GetProperty("supplier_name").GetString());
    }

    [Fact]
    public async Task Show_ReturnsNotFoundForAnUnknownRfq()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqShowMissing");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{Rfqs}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesTheDraftHeaderLinesAndSuppliers()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqUpdate");
        var first = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var second = await factory.AddSupplierAsync(world.Tenant, "SUP-2");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRfqAsync([first]);

        using var response = await http.PutAsJsonAsync($"{Rfqs}/{id}", new
        {
            title = "Renamed",
            notes = "New notes",
            sealed_bidding = true,
            currency_code = "CHF",
            supplier_ids = new[] { second },
            lines = new[] { new { description = "Replacement", quantity = 9 }, new { description = "Extra", quantity = 1 } },
        });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Renamed", data.GetProperty("title").GetString());
        Assert.Equal("CHF", data.GetProperty("currency_code").GetString());
        Assert.True(data.GetProperty("sealed_bidding").GetBoolean());
        Assert.Equal(2, data.GetProperty("lines").GetArrayLength());
        Assert.Equal(1, data.GetProperty("invitations").GetArrayLength());
        Assert.Equal(2, (await factory.RfqLineIdsAsync(id)).Length);
    }

    [Fact]
    public async Task Update_WithAnEmptyBody_KeepsTheRfq()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqUpdateEmpty");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRfqAsync([supplier], "Unchanged");

        using var response = await http.PutAsJsonAsync($"{Rfqs}/{id}", new { });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Unchanged", (await response.ReadJsonAsync()).GetProperty("data").GetProperty("title").GetString());
    }

    [Fact]
    public async Task Update_RejectsInvalidValuesWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqUpdateInvalid");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRfqAsync([supplier]);

        using var response = await http.PutAsJsonAsync($"{Rfqs}/{id}", new { title = string.Empty, currency_code = "EU", supplier_ids = Array.Empty<Guid>(), lines = Array.Empty<object>() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(["currency_code", "lines", "supplier_ids", "title"], await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task Update_RejectsAnRfqThatIsNoLongerADraft()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqUpdatePublished");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRfqAsync([supplier]);
        await http.PublishRfqAsync(id);

        using var response = await http.PutAsJsonAsync($"{Rfqs}/{id}", new { title = "Late" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("status", await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task Update_ReturnsNotFoundForAnUnknownRfq()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqUpdateMissing");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PutAsJsonAsync($"{Rfqs}/{Guid.NewGuid()}", new { title = "X" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task FromRequisitions_BuildsADraftFromTheApprovedRequisitionsAndLocksTheQuantity()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqFromReq");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var requisition = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved, new RequisitionSeed { Quantity = 10m, Price = 5m });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Rfqs + "/from-requisitions", new
        {
            purchase_requisition_ids = new[] { requisition },
            title = "From requisitions",
            submission_deadline = DateTime.UtcNow.AddDays(10).ToString("o", System.Globalization.CultureInfo.InvariantCulture),
            supplier_ids = new[] { supplier },
        });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(1, data.GetProperty("lines").GetArrayLength());
        var lines = await factory.RequisitionLinesAsync(requisition);
        Assert.Equal(10m, lines[0].Quoted);
    }

    [Fact]
    public async Task FromRequisitions_ConsolidatesMatchingLinesAcrossRequisitions()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqFromReqMerge");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var one = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved, new RequisitionSeed { Quantity = 4m });
        var two = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved, new RequisitionSeed { Quantity = 6m });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Rfqs + "/from-requisitions", new
        {
            purchase_requisition_ids = new[] { one, two },
            title = "Merged",
            consolidate_matching_items = true,
            submission_deadline = DateTime.UtcNow.AddDays(10).ToString("o", System.Globalization.CultureInfo.InvariantCulture),
            supplier_ids = new[] { supplier },
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task FromRequisitions_RejectsARequisitionThatIsNotApproved()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqFromReqDraft");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var requisition = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Draft);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Rfqs + "/from-requisitions", new
        {
            purchase_requisition_ids = new[] { requisition },
            title = "Nope",
            submission_deadline = DateTime.UtcNow.AddDays(10).ToString("o", System.Globalization.CultureInfo.InvariantCulture),
            supplier_ids = new[] { supplier },
        });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("purchase_requisition_ids", await response.ErrorKeysAsync());
        Assert.Empty(await factory.RfqsOfTenantAsync(world.Tenant));
    }

    [Fact]
    public async Task FromRequisitions_RejectsAnEmptyBodyAndAnUnknownRequisition()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqFromReqInvalid");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await http.PostAsJsonAsync(Rfqs + "/from-requisitions", new { });
        using var unknown = await http.PostAsJsonAsync(Rfqs + "/from-requisitions", new
        {
            purchase_requisition_ids = new[] { Guid.NewGuid() },
            title = "Unknown",
            submission_deadline = DateTime.UtcNow.AddDays(10).ToString("o", System.Globalization.CultureInfo.InvariantCulture),
            supplier_ids = new[] { supplier },
        });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(["purchase_requisition_ids", "submission_deadline", "supplier_ids", "title"], await empty.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
    }

    [Fact]
    public async Task FromRequisitions_WithAnIdempotencyKey_ReplaysTheSameResponse()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqFromReqIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var requisition = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new
        {
            purchase_requisition_ids = new[] { requisition },
            title = "Idempotent",
            submission_deadline = DateTime.UtcNow.AddDays(10).ToString("o", System.Globalization.CultureInfo.InvariantCulture),
            supplier_ids = new[] { supplier },
        };
        var key = Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(Rfqs + "/from-requisitions", body, key);
        using var second = await http.PostIdempotentAsync(Rfqs + "/from-requisitions", body, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Single(await factory.RfqsOfTenantAsync(world.Tenant));
    }

    [Fact]
    public async Task RfqsOfAnotherTenant_AreInvisibleAndUntouchable()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqTenancy");
        var foreign = await factory.SeedProcurementWorldAsync("RfqTenancyOther");
        var foreignSupplier = await factory.AddSupplierAsync(foreign.Tenant, "FOR-1");
        using var other = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var foreignRfq = await other.CreateRfqAsync([foreignSupplier]);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var responses = new[]
        {
            await http.GetAtAsync($"{Rfqs}/{foreignRfq}"),
            await http.PutAsJsonAsync($"{Rfqs}/{foreignRfq}", new { title = "X" }),
            await http.PostAsJsonAsync($"{Rfqs}/{foreignRfq}/publish", new { }),
            await http.PostAsJsonAsync($"{Rfqs}/{foreignRfq}/issue", new { }),
            await http.PostAsJsonAsync($"{Rfqs}/{foreignRfq}/cancel", new { }),
            await http.PostAsJsonAsync($"{Rfqs}/{foreignRfq}/extend-deadline", new { submission_deadline = DateTime.UtcNow.AddDays(30).ToString("o", System.Globalization.CultureInfo.InvariantCulture) }),
            await http.PostAsJsonAsync($"{Rfqs}/{foreignRfq}/award", new { }),
            await http.GetAtAsync($"{Rfqs}/{foreignRfq}/comparison"),
            await http.GetAtAsync($"{Rfqs}/{foreignRfq}/comparison-matrix"),
        };

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
        Assert.Equal("draft", (await factory.RfqStateAsync(foreignRfq)).Status);
        foreach (var response in responses)
        {
            response.Dispose();
        }
    }

    [Fact]
    public async Task Anonymous_RequestsAreRejectedWith401()
    {
        var id = Guid.NewGuid();
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var statuses = await SendAllAsync(anonymous, id);

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.Unauthorized, status));
    }

    [Fact]
    public async Task DeniedUser_IsRejectedWith403OnEveryEndpoint()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqDenied");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var statuses = await SendAllAsync(denied, Guid.NewGuid());

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.Forbidden, status));
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqReader");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await owner.CreateRfqAsync([supplier]);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var list = await reader.GetAtAsync(Rfqs);
        using var show = await reader.GetAtAsync($"{Rfqs}/{id}");
        using var matrix = await reader.GetAtAsync($"{Rfqs}/{id}/comparison-matrix");
        using var comparison = await reader.GetAtAsync($"{Rfqs}/{id}/comparison");
        using var store = await reader.PostAsJsonAsync(Rfqs, Draft([supplier]));
        using var fromRequisitions = await reader.PostAsJsonAsync(Rfqs + "/from-requisitions", new { });
        using var update = await reader.PutAsJsonAsync($"{Rfqs}/{id}", new { title = "X" });
        using var publish = await reader.PostAsJsonAsync($"{Rfqs}/{id}/publish", new { });
        using var issue = await reader.PostAsJsonAsync($"{Rfqs}/{id}/issue", new { });
        using var extend = await reader.PostAsJsonAsync($"{Rfqs}/{id}/extend-deadline", new { });
        using var quote = await reader.PostAsJsonAsync($"{Rfqs}/{id}/quotes", new { });
        using var award = await reader.PostAsJsonAsync($"{Rfqs}/{id}/award", new { });
        using var cancel = await reader.PostAsJsonAsync($"{Rfqs}/{id}/cancel", new { });

        Assert.All([list, show, matrix, comparison], response => Assert.Equal(HttpStatusCode.OK, response.StatusCode));
        Assert.All(
            [store, fromRequisitions, update, publish, issue, extend, quote, award, cancel],
            response => Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode));
        Assert.Equal("draft", (await factory.RfqStateAsync(id)).Status);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var store = await client.PostAsJsonAsync(Rfqs, new { });
        using var fromRequisitions = await client.PostAsJsonAsync(Rfqs + "/from-requisitions", new { });
        using var update = await client.PutAsJsonAsync($"{Rfqs}/{id}", new { });
        using var publish = await client.PostAsJsonAsync($"{Rfqs}/{id}/publish", new { });
        using var issue = await client.PostAsJsonAsync($"{Rfqs}/{id}/issue", new { });
        using var extend = await client.PostAsJsonAsync($"{Rfqs}/{id}/extend-deadline", new { });
        using var quote = await client.PostAsJsonAsync($"{Rfqs}/{id}/quotes", new { });
        using var award = await client.PostAsJsonAsync($"{Rfqs}/{id}/award", new { });
        using var cancel = await client.PostAsJsonAsync($"{Rfqs}/{id}/cancel", new { });
        using var upload = await client.PostAsync($"{Rfqs}/{id}/attachments", Form("a.pdf", "x"));
        using var patch = await client.PatchAsJsonAsync($"{Rfqs}/{id}/attachments/{Guid.NewGuid()}", new { });
        using var delete = await client.DeleteAsync($"{Rfqs}/{id}/attachments/{Guid.NewGuid()}");

        Assert.All(
            [store, fromRequisitions, update, publish, issue, extend, quote, award, cancel, upload, patch, delete],
            response => Assert.Equal(419, (int)response.StatusCode));
    }

    private static async Task<HttpStatusCode[]> SendAllAsync(HttpClient client, Guid id)
    {
        var attachment = Guid.NewGuid();
        var responses = new List<HttpResponseMessage>
        {
            await client.GetAtAsync(Rfqs),
            await client.GetAtAsync($"{Rfqs}/{id}"),
            await client.GetAtAsync($"{Rfqs}/{id}/comparison"),
            await client.GetAtAsync($"{Rfqs}/{id}/comparison-matrix"),
            await client.GetAtAsync($"{Rfqs}/{id}/attachments/{attachment}/download"),
            await client.PostAsJsonAsync(Rfqs, new { }),
            await client.PostAsJsonAsync(Rfqs + "/from-requisitions", new { }),
            await client.PutAsJsonAsync($"{Rfqs}/{id}", new { }),
            await client.PostAsJsonAsync($"{Rfqs}/{id}/publish", new { }),
            await client.PostAsJsonAsync($"{Rfqs}/{id}/issue", new { }),
            await client.PostAsJsonAsync($"{Rfqs}/{id}/extend-deadline", new { }),
            await client.PostAsJsonAsync($"{Rfqs}/{id}/quotes", new { }),
            await client.PostAsJsonAsync($"{Rfqs}/{id}/award", new { }),
            await client.PostAsJsonAsync($"{Rfqs}/{id}/cancel", new { }),
            await client.PostAsync($"{Rfqs}/{id}/attachments", Form("a.pdf", "x")),
            await client.PatchAsJsonAsync($"{Rfqs}/{id}/attachments/{attachment}", new { is_visible_to_suppliers = true }),
            await client.DeleteAsync($"{Rfqs}/{id}/attachments/{attachment}"),
        };
        var statuses = responses.ConvertAll(response => response.StatusCode).ToArray();
        foreach (var response in responses)
        {
            response.Dispose();
        }

        return statuses;
    }
}
