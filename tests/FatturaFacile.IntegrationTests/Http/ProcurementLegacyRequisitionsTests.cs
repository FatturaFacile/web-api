// <copyright file="ProcurementLegacyRequisitionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementRequisitionsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementLegacyRequisitionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_ReturnsTheDraftInTheLegacyVocabulary()
    {
        var world = await factory.SeedProcurementWorldAsync("LegacyStore");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(Legacy, LegacyDraft("Chairs", 25m, 4m));
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("draft", 100m, "Chairs"), (data.GetProperty("status").GetString(), data.GetProperty("total_estimated_amount").AsDecimal(), data.GetProperty("title").GetString()));
        Assert.Equal(1, data.GetProperty("lines").GetArrayLength());
        Assert.NotNull(response.Headers.Location);
    }

    [Fact]
    public async Task Approve_OrdersTheSuggestedSuppliersOfTheRequisition()
    {
        var world = await factory.SeedProcurementWorldAsync("LegacyAutoOrder");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "AUTO-1");
        var (_, adminEmail) = await factory.AddRoleUserAsync(world.Tenant, "admin");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var admin = await factory.CreateBearerClientAsync(adminEmail);
        var id = await owner.CreateRequisitionAsync(
            new
            {
                title = "Restock",
                urgency = "medium",
                required_by_date = "2030-01-31",
                lines = new[] { new { description = "Paper", quantity_requested = 4, uom = "PCS", estimated_unit_price = 25, suggested_supplier_id = supplier } },
            },
            Legacy);
        using var submitted = await owner.PostAsJsonAsync($"{Legacy}/{id}/submit-approval", new { });

        using var approved = await admin.PostAsJsonAsync($"{Legacy}/{id}/approve", new { });

        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal("ordered", (await approved.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        var (_, _, status, lines, _) = Assert.Single(await factory.OrdersOfRequisitionAsync(id));
        Assert.Equal(("draft", 1), (status, lines));
    }

    [Fact]
    public async Task Store_RejectsInvalidPayloads()
    {
        var world = await factory.SeedProcurementWorldAsync("LegacyInvalid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var yesterday = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

        using var empty = await http.PostAsJsonAsync(Legacy, new { });
        using var past = await http.PostAsJsonAsync(Legacy, new { urgency = "low", required_by_date = yesterday, lines = new[] { new { description = "d", quantity_requested = 1, uom = "PCS", estimated_unit_price = 1 } } });
        using var v1Urgency = await http.PostAsJsonAsync(Legacy, new { urgency = "critical", required_by_date = "2030-01-31", lines = new[] { new { description = "d", quantity_requested = 1, uom = "PCS", estimated_unit_price = 1 } } });
        using var badLine = await http.PostAsJsonAsync(Legacy, new { urgency = "low", required_by_date = "2030-01-31", lines = new[] { new { quantity_requested = 0 } } });

        Assert.All([empty, past, v1Urgency, badLine], response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Equal(["lines", "required_by_date", "urgency"], await empty.ErrorKeysAsync());
        Assert.Equal(["required_by_date"], await past.ErrorKeysAsync());
        Assert.Equal(["urgency"], await v1Urgency.ErrorKeysAsync());
        Assert.Equal(["lines.0.description", "lines.0.estimated_unit_price", "lines.0.quantity_requested", "lines.0.uom"], await badLine.ErrorKeysAsync());
    }

    [Fact]
    public async Task Show_ReturnsTheRequisitionOr404()
    {
        var world = await factory.SeedProcurementWorldAsync("LegacyShow");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRequisitionAsync(LegacyDraft(), Legacy);

        using var response = await http.GetAtAsync($"{Legacy}/{id}");
        using var unknown = await http.GetAtAsync($"{Legacy}/{Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(id.ToString(), (await response.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Index_SupportsTheGridProtocol()
    {
        var world = await factory.SeedProcurementWorldAsync("LegacyIndex");
        var approved = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved, new RequisitionSeed { Description = "Zebra" });
        _ = await factory.AddRequisitionAsync(world.Tenant, seed: new RequisitionSeed { Price = 1m });
        _ = await factory.AddRequisitionAsync(world.Tenant, seed: new RequisitionSeed { Price = 2m });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var byStatus = await http.ReadDataAsync($"{Legacy}?status=approved");
        var search = await http.ReadDataAsync($"{Legacy}?search=zebra");
        using var page = await http.GetAtAsync($"{Legacy}?sort=total_estimated_amount&per_page=2&page=2");
        var meta = (await page.ReadJsonAsync()).GetProperty("meta");

        Assert.Equal([approved.ToString()], byStatus.EnumerateArray().Select(r => r.Id()));
        Assert.Equal([approved.ToString()], search.EnumerateArray().Select(r => r.Id()));
        Assert.Equal((2, 2, 3), (meta.GetProperty("current_page").GetInt32(), meta.GetProperty("per_page").GetInt32(), meta.GetProperty("total").GetInt32()));
    }

    [Fact]
    public async Task Update_ChangesADraftWithPutAndPatchAndReopensARejectedRequisition()
    {
        var world = await factory.SeedProcurementWorldAsync("LegacyUpdate");
        var rejected = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Rejected);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await http.CreateRequisitionAsync(LegacyDraft("Before"), Legacy);

        using var put = await http.PutAsJsonAsync($"{Legacy}/{draft}", new { title = "After put" });
        using var patch = await http.PatchAsJsonAsync($"{Legacy}/{draft}", new { notes = "Patched", lines = new[] { new { description = "New", quantity_requested = 2, uom = "BOX", estimated_unit_price = 10 } } });
        using var reopened = await http.PutAsJsonAsync($"{Legacy}/{rejected}", new { title = "Reopened" });

        Assert.Equal("After put", (await put.ReadJsonAsync()).GetProperty("data").GetProperty("title").GetString());
        var patched = (await patch.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((20m, "Patched"), (patched.GetProperty("total_estimated_amount").AsDecimal(), patched.GetProperty("notes").GetString()));
        Assert.Equal(HttpStatusCode.OK, reopened.StatusCode);
        Assert.Equal("draft", (await factory.RequisitionStateAsync(rejected)).Status);
    }

    [Fact]
    public async Task Update_FailsWith404And422AndRefusesLockedOrAdvancedRequisitions()
    {
        var world = await factory.SeedProcurementWorldAsync("LegacyUpdateFail");
        var approved = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved);
        var locked = await factory.AddRequisitionAsync(world.Tenant);
        await factory.ForceAsync<PurchaseRequisition>(locked, nameof(PurchaseRequisition.IsLocked), true);
        var draft = await factory.AddRequisitionAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await http.PutAsJsonAsync($"{Legacy}/{Guid.CreateVersion7()}", new { title = "x" });
        using var invalid = await http.PutAsJsonAsync($"{Legacy}/{draft}", new { urgency = "critical" });
        using var advanced = await http.PutAsJsonAsync($"{Legacy}/{approved}", new { title = "x" });
        using var lockedDraft = await http.PatchAsJsonAsync($"{Legacy}/{locked}", new { title = "x" });

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(["urgency"], await invalid.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, advanced.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lockedDraft.StatusCode);
    }

    [Fact]
    public async Task Destroy_DeletesAnUnlockedDraftOnly()
    {
        var world = await factory.SeedProcurementWorldAsync("LegacyDestroy");
        var approved = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved);
        var locked = await factory.AddRequisitionAsync(world.Tenant);
        await factory.ForceAsync<PurchaseRequisition>(locked, nameof(PurchaseRequisition.IsLocked), true);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await http.CreateRequisitionAsync(LegacyDraft(), Legacy);

        using var advanced = await http.DeleteAtAsync($"{Legacy}/{approved}");
        using var lockedDraft = await http.DeleteAtAsync($"{Legacy}/{locked}");
        using var deleted = await http.DeleteAtAsync($"{Legacy}/{draft}");
        using var unknown = await http.DeleteAtAsync($"{Legacy}/{Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, advanced.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lockedDraft.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.False((await factory.RequisitionStateAsync(draft)).Exists);
    }

    [Fact]
    public async Task SubmitApproval_LocksTheRequisitionAndFailsWhenNotSubmittable()
    {
        var world = await factory.SeedProcurementWorldAsync("LegacySubmit");
        var approved = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved);
        var noLines = await factory.AddRequisitionAsync(world.Tenant, seed: new RequisitionSeed { LineCount = 0 });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await http.CreateRequisitionAsync(LegacyDraft(), Legacy);

        using var submitted = await http.PostAsJsonAsync($"{Legacy}/{draft}/submit-approval", new { });
        using var again = await http.PostAsJsonAsync($"{Legacy}/{draft}/submit-approval", new { });
        using var wrongStatus = await http.PostAsJsonAsync($"{Legacy}/{approved}/submit-approval", new { });
        using var empty = await http.PostAsJsonAsync($"{Legacy}/{noLines}/submit-approval", new { });
        using var unknown = await http.PostAsJsonAsync($"{Legacy}/{Guid.CreateVersion7()}/submit-approval", new { });

        var data = (await submitted.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("pending_approval", true), (data.GetProperty("status").GetString(), data.GetProperty("is_locked").GetBoolean()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongStatus.StatusCode);
        Assert.Equal(["lines"], await empty.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Approve_ByAnotherApprover_ApprovesTheRequisition()
    {
        var world = await factory.SeedProcurementWorldAsync("LegacyApprove");
        var (_, approverEmail) = await factory.AddApproverAsync(world.Tenant);
        var (_, memberEmail) = await factory.AddRoleUserAsync(world.Tenant, TenantRoles.Member);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(approverEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        var id = await owner.CreateRequisitionAsync(LegacyDraft("Approve me", 10m, 1m), Legacy);
        using var submitted = await owner.PostAsJsonAsync($"{Legacy}/{id}/submit-approval", new { });

        using var own = await owner.PostAsJsonAsync($"{Legacy}/{id}/approve", new { });
        using var role = await member.PostAsJsonAsync($"{Legacy}/{id}/approve", new { });
        using var approved = await approver.PostAsJsonAsync($"{Legacy}/{id}/approve", new { comment = "Fine" });
        using var late = await approver.PostAsJsonAsync($"{Legacy}/{id}/approve", new { });
        using var unknown = await approver.PostAsJsonAsync($"{Legacy}/{Guid.CreateVersion7()}/approve", new { });

        Assert.Equal(HttpStatusCode.Forbidden, own.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, role.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal("approved", (await approved.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, late.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Reject_NeedsNoComment()
    {
        var world = await factory.SeedProcurementWorldAsync("LegacyReject");
        var (_, approverEmail) = await factory.AddApproverAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var approver = await factory.CreateBearerClientAsync(approverEmail);
        var id = await owner.CreateRequisitionAsync(LegacyDraft("Reject me", 10m, 1m), Legacy);
        using var submitted = await owner.PostAsJsonAsync($"{Legacy}/{id}/submit-approval", new { });

        using var own = await owner.PostAsJsonAsync($"{Legacy}/{id}/reject", new { });
        using var rejected = await approver.PostAsJsonAsync($"{Legacy}/{id}/reject", new { });
        using var late = await approver.PostAsJsonAsync($"{Legacy}/{id}/reject", new { });
        using var unknown = await approver.PostAsJsonAsync($"{Legacy}/{Guid.CreateVersion7()}/reject", new { });

        Assert.Equal(HttpStatusCode.Forbidden, own.StatusCode);
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal("rejected", (await rejected.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, late.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Cancel_CancelsUntilTheRequisitionIsConverted()
    {
        var world = await factory.SeedProcurementWorldAsync("LegacyCancel");
        var converted = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Converted);
        var cancelledAlready = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Cancelled);
        var approved = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await http.CreateRequisitionAsync(LegacyDraft(), Legacy);

        using var cancelledDraft = await http.PostAsJsonAsync($"{Legacy}/{draft}/cancel", new { });
        using var cancelledApproved = await http.PostAsJsonAsync($"{Legacy}/{approved}/cancel", new { });
        using var refusedConverted = await http.PostAsJsonAsync($"{Legacy}/{converted}/cancel", new { });
        using var refusedCancelled = await http.PostAsJsonAsync($"{Legacy}/{cancelledAlready}/cancel", new { });
        using var unknown = await http.PostAsJsonAsync($"{Legacy}/{Guid.CreateVersion7()}/cancel", new { });

        Assert.Equal("cancelled", (await cancelledDraft.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, cancelledApproved.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refusedConverted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refusedCancelled.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("converted", (await factory.RequisitionStateAsync(converted)).Status);
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedProcurementWorldAsync("LegacyReader");
        var id = await factory.AddRequisitionAsync(world.Tenant);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var list = await reader.GetAtAsync(Legacy);
        using var show = await reader.GetAtAsync($"{Legacy}/{id}");
        var writes = new[]
        {
            await reader.PostAsJsonAsync(Legacy, LegacyDraft()),
            await reader.PutAsJsonAsync($"{Legacy}/{id}", new { title = "x" }),
            await reader.PatchAsJsonAsync($"{Legacy}/{id}", new { title = "x" }),
            await reader.DeleteAtAsync($"{Legacy}/{id}"),
            await reader.PostAsJsonAsync($"{Legacy}/{id}/submit-approval", new { }),
            await reader.PostAsJsonAsync($"{Legacy}/{id}/approve", new { }),
            await reader.PostAsJsonAsync($"{Legacy}/{id}/reject", new { }),
            await reader.PostAsJsonAsync($"{Legacy}/{id}/cancel", new { }),
        };

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.All(writes, response => Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode));
        foreach (var response in writes)
        {
            response.Dispose();
        }

        Assert.Equal("draft", (await factory.RequisitionStateAsync(id)).Status);
    }

    [Fact]
    public async Task RequisitionsOfAnotherTenant_AreInvisibleAndUntouchable()
    {
        var world = await factory.SeedProcurementWorldAsync("LegacyTenancy");
        var foreignWorld = await factory.SeedProcurementWorldAsync("LegacyTenancyOther");
        var foreign = await factory.AddRequisitionAsync(foreignWorld.Tenant);
        var own = await factory.AddRequisitionAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var responses = new[]
        {
            await http.GetAtAsync($"{Legacy}/{foreign}"),
            await http.PutAsJsonAsync($"{Legacy}/{foreign}", new { title = "X" }),
            await http.PatchAsJsonAsync($"{Legacy}/{foreign}", new { title = "X" }),
            await http.DeleteAtAsync($"{Legacy}/{foreign}"),
            await http.PostAsJsonAsync($"{Legacy}/{foreign}/submit-approval", new { }),
            await http.PostAsJsonAsync($"{Legacy}/{foreign}/approve", new { }),
            await http.PostAsJsonAsync($"{Legacy}/{foreign}/reject", new { }),
            await http.PostAsJsonAsync($"{Legacy}/{foreign}/cancel", new { }),
        };
        var list = await http.ReadDataAsync(Legacy);

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
        foreach (var response in responses)
        {
            response.Dispose();
        }

        Assert.Equal([own.ToString()], list.EnumerateArray().Select(r => r.Id()));
        Assert.Equal("draft", (await factory.RequisitionStateAsync(foreign)).Status);
    }
}
