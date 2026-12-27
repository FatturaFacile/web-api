// <copyright file="QualityNonconformityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Quality;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The non-conformities of the quality module.</summary>
/// <param name="factory">The API host.</param>
public sealed class QualityNonconformityTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/quality/nonconformities";

    [Fact]
    public async Task Nonconformities_AreRaised_Listed_Changed_AndReported()
    {
        var world = await factory.SeedPurchasesWorldAsync("QualityList");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await client.CreateAsync(Root, new { title = "Scratched housing", source = "supplier", contact_id = world.Supplier, due_date = "2020-01-01", lot_number = "LOT-7", affected_quantity = 4, non_quality_cost = 10.555, cost_currency = "eur" });
        var second = await client.CreateAsync(Root, new { title = "Late audit", source = "audit", severity = "major", priority = "high", owner_id = world.Owner });
        var id = first.Id();

        using var overdue = await client.GetAtAsync($"{Root}?overdue=1&q=scratched&source=supplier&severity=minor&priority=medium&status=open&open=true&from=2000-01-01&to=2999-01-01");
        using var owned = await client.GetAtAsync($"{Root}?owner_id={world.Owner}");
        using var changed = await client.PutAsJsonAsync($"{Root}/{id}", new { title = "Scratched cover", root_cause = "Handling", department = "Warehouse" });
        using var shown = await client.GetAtAsync($"{Root}/{id}");
        using var timeline = await client.GetAtAsync($"{Root}/{id}/timeline");
        using var report = await client.GetAtAsync($"{Root}/{id}/report");
        using var missing = await client.GetAtAsync($"{Root}/{Guid.NewGuid()}");

        Assert.EndsWith("-0001", first.GetProperty("number").GetString(), StringComparison.Ordinal);
        Assert.EndsWith("-0002", second.GetProperty("number").GetString(), StringComparison.Ordinal);
        Assert.True(first.GetProperty("is_overdue").GetBoolean());
        Assert.Equal(10.56m, first.GetProperty("non_quality_cost").AsDecimal());
        Assert.Equal("EUR", first.GetProperty("cost_currency").GetString());
        Assert.Equal(1, (await overdue.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await owned.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var detail = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Scratched cover", detail.GetProperty("title").GetString());
        Assert.Equal("Handling", detail.GetProperty("root_cause").GetString());
        Assert.Equal(2, detail.GetProperty("events").GetArrayLength());
        Assert.Equal(2, (await timeline.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("application/pdf", report.Content.Headers.ContentType!.MediaType);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Workflow_FollowsTheRules_AndClosesOnlyWhenActionsAreSettled()
    {
        var world = await factory.SeedPurchasesWorldAsync("QualityFlow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateAsync(Root, new { title = "Broken part", source = "internal", severity = "critical" })).Id();

        using var noContainment = await client.PostAtAsync($"{Root}/{id}/complete-containment");
        using var described = await client.PutAsJsonAsync($"{Root}/{id}", new { containment_type = "quarantine" });
        using var contained = await client.PostAtAsync($"{Root}/{id}/complete-containment");
        using var investigating = await client.PostAsJsonAsync($"{Root}/{id}/investigate", new { owner_id = world.Owner });
        using var investigatingAgain = await client.PostAtAsync($"{Root}/{id}/investigate");
        using var forbiddenMove = await client.PostAsJsonAsync($"{Root}/{id}/transition", new { to = "verification" });
        using var unknownMove = await client.PostAsJsonAsync($"{Root}/{id}/transition", new { to = "closed" });
        using var capa = await client.PostAsJsonAsync($"{Root}/{id}/transition", new { to = "capa_in_progress", notes = "Plan" });
        var action = await SeedActionAsync(world, Guid.Parse(id), "open");
        using var notImplemented = await client.PostAsJsonAsync($"{Root}/{id}/transition", new { to = "verification" });
        using var unsettled = await client.PostAtAsync($"{Root}/{id}/close");
        await SetStatusAsync(action, "cancelled");
        using var noRootCause = await client.PostAtAsync($"{Root}/{id}/close");
        using var rooted = await client.PutAsJsonAsync($"{Root}/{id}", new { root_cause = "Tooling" });
        using var noVerified = await client.PostAtAsync($"{Root}/{id}/close");
        _ = await SeedActionAsync(world, Guid.Parse(id), "verified");
        using var verification = await client.PostAsJsonAsync($"{Root}/{id}/transition", new { to = "verification" });
        using var closed = await client.PostAsJsonAsync($"{Root}/{id}/close", new { closure_notes = "Done" });
        using var locked = await client.PutAsJsonAsync($"{Root}/{id}", new { title = "Again" });
        using var cancelClosed = await client.PostAsJsonAsync($"{Root}/{id}/cancel", new { reason = "No" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noContainment.StatusCode);
        Assert.Equal(HttpStatusCode.OK, described.StatusCode);
        Assert.Equal(HttpStatusCode.OK, contained.StatusCode);
        Assert.Equal("investigating", (await investigating.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, investigatingAgain.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, forbiddenMove.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownMove.StatusCode);
        Assert.Equal(HttpStatusCode.OK, capa.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notImplemented.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unsettled.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noRootCause.StatusCode);
        Assert.Equal(HttpStatusCode.OK, rooted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noVerified.StatusCode);
        Assert.Equal(HttpStatusCode.OK, verification.StatusCode);
        var done = (await closed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("closed", done.GetProperty("status").GetString());
        Assert.Equal("Done", done.GetProperty("closure_notes").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelClosed.StatusCode);
    }

    [Fact]
    public async Task Forms_AreValidated_Cancelled_AndProtected()
    {
        var world = await factory.SeedPurchasesWorldAsync("QualityRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = (await client.CreateAsync(Root, new { title = "Dent", source = "internal" })).Id();

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var unknownLinks = await client.PostAsJsonAsync(Root, new { title = "X", source = "internal", owner_id = Guid.NewGuid(), contact_id = Guid.NewGuid(), product_id = Guid.NewGuid(), stock_lot_id = Guid.NewGuid(), purchase_order_id = Guid.NewGuid(), sales_order_id = Guid.NewGuid(), production_order_id = Guid.NewGuid(), inspection_plan_id = Guid.NewGuid(), cost_currency = "EURO" });
        using var wrongSource = await client.PostAsJsonAsync(Root, new { title = "X", source = "internal", mfg_non_conformance_id = Guid.NewGuid() });
        using var unknownReference = await client.PostAsJsonAsync(Root, new { title = "X", source = "manufacturing", mfg_non_conformance_id = Guid.NewGuid() });
        using var nullSeverity = await client.PutAsJsonAsync($"{Root}/{id}", new { severity = (string?)null });
        using var noReason = await client.PostAsJsonAsync($"{Root}/{id}/cancel", new { });
        using var cancelled = await client.PostAsJsonAsync($"{Root}/{id}/cancel", new { reason = "Duplicate" });
        using var read = await reader.GetAtAsync(Root);
        using var write = await reader.PostAsJsonAsync(Root, new { title = "X", source = "internal" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var errors = await unknownLinks.ReadJsonAsync();
        foreach (var key in new[] { "owner_id", "contact_id", "product_id", "stock_lot_id", "purchase_order_id", "sales_order_id", "production_order_id", "inspection_plan_id", "cost_currency" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongSource.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownReference.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullSeverity.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal("cancelled", (await cancelled.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
    }

    private Task<Guid> SeedActionAsync(PurchasesWorld world, Guid nonconformity, string status) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var action = new QualityCapaAction
            {
                NonconformityId = nonconformity,
                Number = "CAPA-" + Guid.NewGuid().ToString("N")[..8],
                Title = "Fix",
                OwnerId = world.Owner,
                DueDate = new DateOnly(2030, 1, 1),
                Status = status,
            };
            action.AssignTenant(world.Tenant);
            _ = context.Set<QualityCapaAction>().Add(action);
            _ = await context.SaveChangesAsync();
            return action.Id;
        });

    private Task<bool> SetStatusAsync(Guid id, string status) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var action = await context.Set<QualityCapaAction>().IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == id);
            action!.Status = status;
            return await context.SaveChangesAsync() > 0;
        });
}
