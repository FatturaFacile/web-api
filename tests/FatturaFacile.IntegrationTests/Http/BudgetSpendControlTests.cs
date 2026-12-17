// <copyright file="BudgetSpendControlTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The spend lock over HTTP: rules, availability, commitments, checks and overrides.</summary>
/// <param name="factory">The API factory.</param>
public sealed class BudgetSpendControlTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/budgeting/spend-control";
    private const string Rules = Root + "/rules";
    private const string Overrides = Root + "/overrides";
    private const string Requisitions = "/api/v1/procurement/purchase-requisitions";
    private const string Orders = "/api/v1/procurement/purchase-orders";

    [Fact]
    public async Task Rules_AreManagedAndValidated()
    {
        var world = await factory.SeedPurchasesWorldAsync("SpendRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var created = await owner.CreateAsync(Rules, Rule("hard_block"));
        using var invalid = await owner.PostAsJsonAsync(Rules, new { mode = "nope", document_types = new[] { "x" }, stages = Array.Empty<string>() });
        using var unknownAccount = await owner.PostAsJsonAsync(Rules, Rule("warning", Guid.CreateVersion7()));
        using var forbidden = await reader.PostAsJsonAsync(Rules, Rule("warning"));
        using var updated = await owner.PutAsJsonAsync($"{Rules}/{created.Id()}", new { threshold_percent = 90, priority = 5 });
        using var missing = await owner.PutAsJsonAsync($"{Rules}/{Guid.CreateVersion7()}", new { priority = 1 });
        using var listed = await reader.GetAtAsync(Rules);
        using var deleted = await owner.DeleteAtAsync($"{Rules}/{created.Id()}");
        using var gone = await owner.DeleteAtAsync($"{Rules}/{created.Id()}");

        (await invalid.ReadJsonAsync()).AssertErrors("name", "mode", "threshold_percent", "document_types", "stages");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownAccount.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal("90.00", Text((await updated.ReadJsonAsync()).GetProperty("data"), "threshold_percent"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task HardBlock_StopsTheRequisitionUntilAWarningRuleLetsItPass()
    {
        var world = await factory.SeedPurchasesWorldAsync("SpendLock");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rule = await owner.CreateAsync(Rules, Rule("hard_block", stages: ["submit"]));
        var requisition = await owner.CreateAsync(Requisitions, new { title = "Laptops", lines = new[] { new { description = "Laptop", quantity = 1, estimated_unit_price = 500 } } });
        var submit = $"{Requisitions}/{requisition.Id()}/submit";

        using var blocked = await owner.PostAsJsonAsync(submit, new { });
        using var checkedOnly = await owner.PostAsJsonAsync(Root + "/check", new { source_type = "requisition", amount = 10 });
        using var badCheck = await owner.PostAsJsonAsync(Root + "/check", new { });
        using var available = await owner.GetAtAsync(Root + "/availability?date=2026-05-01");
        using var badDate = await owner.GetAtAsync(Root + "/availability?date=x");
        using var relaxed = await owner.PutAsJsonAsync($"{Rules}/{rule.Id()}", new { mode = "warning" });
        using var passed = await owner.PostAsJsonAsync(submit, new { });
        using var checks = await owner.GetAtAsync(Root + "/checks?outcome=warning&source_type=requisition");
        using var badFilter = await owner.GetAtAsync(Root + "/checks?outcome=ok");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        Assert.Equal("blocked", Text((await checkedOnly.ReadJsonAsync()).GetProperty("data"), "outcome"));
        (await badCheck.ReadJsonAsync()).AssertErrors("source_type", "amount");
        Assert.Equal("0.00", Text((await available.ReadJsonAsync()).GetProperty("data"), "budget"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, passed.StatusCode);
        Assert.Equal("500.00", Text((await checks.ReadJsonAsync()).GetProperty("data")[0], "requested_amount"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
    }

    [Fact]
    public async Task Orders_CommitTheBudgetAndReleaseItWhenCancelled()
    {
        var world = await factory.SeedPurchasesWorldAsync("SpendCommit");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var supplier = await owner.CreateAsync("/api/v1/procurement/suppliers", new { supplier_code = "S1", company_name = "Acme", vat_number = "IT00743110157", country = "IT" });
        var order = await owner.CreateAsync(Orders, new
        {
            supplier_id = supplier.Id(),
            order_date = "2026-05-04",
            expected_delivery_date = "2026-06-04",
            lines = new[] { new { description = "Desk", quantity_ordered = 2, unit_price = 100 } },
        });

        using var approved = await owner.PostAsJsonAsync($"{Orders}/{order.Id()}/submit-approval", new { });
        using var open = await owner.GetAtAsync(Root + "/commitments?status=open&source_type=purchase_order&fiscal_year=2026");
        using var cancelled = await owner.PostAsJsonAsync($"{Orders}/{order.Id()}/cancel", new { });
        using var released = await owner.GetAtAsync(Root + "/commitments?status=released");
        using var badFilter = await owner.GetAtAsync(Root + "/commitments?status=x");

        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal("200.00", Text((await open.ReadJsonAsync()).GetProperty("data")[0], "open_amount"));
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal("cancelled", Text((await released.ReadJsonAsync()).GetProperty("data")[0], "release_reason"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
    }

    [Fact]
    public async Task Overrides_FollowFourEyesAndKeepTheirHistory()
    {
        var world = await factory.SeedPurchasesWorldAsync("SpendOverride");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var own = await owner.CreateAsync(Overrides, new { source_type = "requisition", source_id = Guid.CreateVersion7(), requested_amount = 500, reason = "Urgent replacement" });
        var other = await SeedOverrideAsync(world.Tenant);
        var third = await SeedOverrideAsync(world.Tenant);

        using var invalid = await owner.PostAsJsonAsync(Overrides, new { reason = "no" });
        using var past = await owner.PostAsJsonAsync(Overrides, new { scope = "allowance", requested_amount = 10, reason = "Allowance", valid_until = "2000-01-01" });
        using var ownDecision = await owner.PostAsJsonAsync($"{Overrides}/{own.Id()}/approve", new { });
        using var notAllowed = await reader.PostAsJsonAsync($"{Overrides}/{other}/approve", new { });
        using var approved = await owner.PostAsJsonAsync($"{Overrides}/{other}/approve", new { approved_amount = 50 });
        using var again = await owner.PostAsJsonAsync($"{Overrides}/{other}/approve", new { });
        using var noComment = await owner.PostAsJsonAsync($"{Overrides}/{third}/reject", new { });
        using var rejected = await owner.PostAsJsonAsync($"{Overrides}/{third}/reject", new { comment = "Not now" });
        using var cancelled = await owner.PostAsJsonAsync($"{Overrides}/{own.Id()}/cancel", new { });
        using var closed = await owner.PostAsJsonAsync($"{Overrides}/{own.Id()}/cancel", new { });
        using var listed = await reader.GetAtAsync(Overrides + "?status=approved&scope=allowance");
        using var shown = await reader.GetAtAsync($"{Overrides}/{other}");
        using var missing = await reader.GetAtAsync($"{Overrides}/{Guid.CreateVersion7()}");
        using var history = await reader.GetAtAsync($"{Overrides}/{other}/history");

        (await invalid.ReadJsonAsync()).AssertErrors("source_type", "source_id", "requested_amount", "reason");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, past.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, ownDecision.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, notAllowed.StatusCode);
        Assert.Equal("50.00", Text((await approved.ReadJsonAsync()).GetProperty("data"), "approved_amount"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noComment.StatusCode);
        Assert.Equal("rejected", Text((await rejected.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal("cancelled", Text((await cancelled.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closed.StatusCode);
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("50.00", Text((await shown.ReadJsonAsync()).GetProperty("data"), "remaining_amount"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("approve", Text((await history.ReadJsonAsync()).GetProperty("data")[0], "action"));
    }

    private static object Rule(string mode, Guid? account = null, string[]? stages = null) => new
    {
        name = "Default",
        mode,
        account_id = account,
        threshold_percent = 100,
        document_types = new[] { "requisition", "purchase_order" },
        stages = stages ?? ["create", "submit", "approve"],
        enforce_without_budget = true,
    };

    private static string Text(JsonElement element, string name) => element.GetProperty(name).GetString()!;

    private Task<Guid> SeedOverrideAsync(Guid tenant) => factory.InGlobalScopeAsync(async context =>
    {
        var value = new BudgetOverride { Scope = BudgetOverrideScopes.Allowance, FiscalYear = 2026, RequestedAmount = 100m, Reason = "Seeded", RequestedBy = Guid.CreateVersion7() };
        value.AssignTenant(tenant);
        _ = context.Add(value);
        _ = await context.SaveChangesAsync();
        return value.Id;
    });
}
