// <copyright file="ProjectCostingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Budgets, costs, expenses and change orders of the projects over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectCostingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Projects = "/api/v1/projects";

    /// <summary>A budget is saved, approved and baselined again; only managers write it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Budget_IsSavedApprovedAndBaselined()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjBudget");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var project = $"{Projects}/{(await client.CreateAsync(Projects, Body(world, "B-1"))).Id()}";
        var budget = $"{project}/budget";
        var body = new
        {
            total_revenue_budget = 1000,
            labour_budget = 400,
            expense_budget = 100,
            lines = new[] { new { cost_category = "labour", description = "Dev", planned_quantity = 4, planned_unit_cost = 100 } },
        };

        using var missing = await client.GetAtAsync(budget);
        using var summary = await client.GetAtAsync($"{project}/financial-summary");
        using var early = await client.PostAtAsync($"{budget}/approve");
        using var invalid = await client.PostAsJsonAsync(budget, new { lines = new[] { new { cost_category = "x", planned_quantity = "many" } } });
        using var phase = await client.PostAsJsonAsync(budget, new { total_revenue_budget = 1, lines = new[] { new { cost_category = "labour", description = "x", phase_id = Guid.NewGuid(), planned_quantity = 1, planned_unit_cost = 1 } } });
        using var denied = await member.PostAsJsonAsync(budget, body);
        var saved = await client.CreateAsync(budget, body);
        using var tooEarly = await client.PostAtAsync($"{budget}/baseline");
        using var approved = await client.PostAtAsync($"{budget}/approve");
        using var twice = await client.PostAtAsync($"{budget}/reject", new { reason = "too late" });
        using var baselined = await client.PostAtAsync($"{budget}/baseline");
        using var shown = await member.GetAtAsync(budget);
        _ = await client.CreateAsync(budget, new { total_revenue_budget = 900 });
        using var noReason = await client.PostAtAsync($"{budget}/reject");
        using var rejected = await client.PostAtAsync($"{budget}/reject", new { reason = "too low" });

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, summary.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, early.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, phase.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal("draft", saved.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, tooEarly.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Equal(HttpStatusCode.OK, baselined.StatusCode);
        var row = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, row.GetProperty("current_version_number").GetInt32());
        Assert.Equal(500m, row.GetProperty("total_cost_budget").GetDecimal());
        Assert.Equal(6, row.GetProperty("category_report").GetProperty("categories").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal("rejected", (await rejected.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    /// <summary>Costs and approved expenses roll up and lock the project.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CostsAndExpenses_RollUp_AndLockTheProject()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjCosts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = await client.EnsureFiscalYearAsync(2026);
        _ = await client.EnsureFiscalPeriodAsync(year.Id(), 2026, 1);
        var id = (await client.CreateAsync(Projects, Body(world, "K-1"))).Id();
        var project = $"{Projects}/{id}";
        var task = (await client.CreateAsync($"{project}/tasks", new { task_number = "T-1", title = "Work", planned_start_date = "2026-01-02", planned_end_date = "2026-01-09" })).Id();
        var costs = $"{project}/costs";
        var booking = new
        {
            cost_category = "material",
            cost_source_type = "manual",
            cost_source_id = Guid.NewGuid(),
            quantity = 3,
            unit_cost = 33.335m,
            incurred_date = "2026-01-10",
            allocations = new[] { new { task_id = task, percentage = 100 } },
        };
        var expense = new { expense_category = "travel_lodging", description = "Train", amount = 80, incurred_date = "2026-01-11" };

        var booked = await client.CreateAsync(costs, booking);
        var again = await client.CreateAsync(costs, booking);
        using var invalid = await client.PostAsJsonAsync(costs, new { cost_source_type = "project_expense", allocations = new[] { new { percentage = 0 } } });
        using var listed = await client.GetAtAsync($"{costs}?cost_category=material&approval_status=approved");
        var first = await client.CreateAsync($"{project}/expenses", expense);
        var second = await client.CreateAsync($"{project}/expenses", expense);
        using var future = await client.PostAsJsonAsync($"{project}/expenses", new { expense_category = "expense", description = "x", amount = 1, incurred_date = "2999-01-01" });
        using var approved = await client.PostAtAsync($"{Projects}/expenses/{first.Id()}/approve");
        using var twice = await client.PostAtAsync($"{Projects}/expenses/{first.Id()}/approve");
        using var noReason = await client.PostAtAsync($"{Projects}/expenses/{second.Id()}/reject");
        using var rejected = await client.PostAtAsync($"{Projects}/expenses/{second.Id()}/reject", new { reason = "duplicate" });
        using var notExpense = await client.PostAtAsync($"{Projects}/expenses/{booked.Id()}/approve");
        using var summary = await client.GetAtAsync($"{project}/financial-summary");
        using var method = await client.PutAsJsonAsync(project, new { revenue_recognition_method = "percentage_of_completion" });
        using var keptTask = await client.DeleteAtAsync($"{Projects}/tasks/{task}");
        using var kept = await client.DeleteAtAsync(project);

        Assert.Equal(booked.Id(), again.Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, notExpense.StatusCode);
        Assert.Equal(180.01m, (await summary.ReadJsonAsync()).GetProperty("data").GetProperty("total_actual_cost").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, method.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, keptTask.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, kept.StatusCode);
    }

    /// <summary>An approved change order moves contract value, schedule and budget once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ChangeOrders_ApplyOnce()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjChanges");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = $"{Projects}/{(await client.CreateAsync(Projects, Body(world, "O-1"))).Id()}";
        var orders = $"{project}/change-orders";
        _ = await client.CreateAsync($"{project}/budget", new { total_revenue_budget = 1000, fleet_budget = 100 });
        var change = Change("CO-1", 200, [new { cost_category = "equipment", description = "Crane", quantity_delta = 1, unit_cost_delta = 200, total_cost_delta = 200 }]);

        var first = await client.CreateAsync(orders, change);
        using var taken = await client.PostAsJsonAsync(orders, change);
        using var mismatch = await client.PostAsJsonAsync(orders, Change("CO-2", 1, [new { cost_category = "labour", description = "x", quantity_delta = 1, unit_cost_delta = 2, total_cost_delta = 2 }]));
        var plain = await client.CreateAsync(orders, Change("CO-3", 50, []));
        var dropped = await client.CreateAsync(orders, Change("CO-4", 1, []));
        using var approved = await client.PostAtAsync($"{Projects}/change-orders/{first.Id()}/approve");
        using var twice = await client.PostAtAsync($"{Projects}/change-orders/{first.Id()}/approve");
        using var contingency = await client.PostAtAsync($"{Projects}/change-orders/{plain.Id()}/approve");
        using var rejected = await client.PostAtAsync($"{Projects}/change-orders/{dropped.Id()}/reject", new { reason = "not needed" });
        using var unknown = await client.PostAtAsync($"{Projects}/change-orders/{Guid.NewGuid()}/approve");
        using var listed = await client.GetAtAsync($"{orders}?status=customer_approved");
        using var budget = await client.GetAtAsync($"{project}/budget");
        using var shown = await client.GetAtAsync(project);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mismatch.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Equal(HttpStatusCode.OK, contingency.StatusCode);
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(2, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var categories = (await budget.ReadJsonAsync()).GetProperty("data").GetProperty("categories");
        Assert.Equal(300m, categories.GetProperty("fleet").GetDecimal());
        Assert.Equal(50m, categories.GetProperty("contingency").GetDecimal());
        Assert.Equal(2000m, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("contract_value").GetDecimal());
    }

    private static object Change(string number, decimal cost, object[] lines) => new
    {
        order_number = number,
        title = "Extension",
        scope_description = "More work",
        cost_impact_amount = cost,
        revenue_impact_amount = 500,
        schedule_impact_days = 5,
        lines,
    };

    private static object Body(PurchasesWorld world, string number) => new
    {
        contact_id = world.Supplier,
        project_number = number,
        name = "Project " + number,
        project_type = "consulting",
        billing_method = "fixed_price",
        contract_value = 1000,
        planned_start_date = "2026-01-01",
        planned_end_date = "2026-12-31",
        project_manager_user_id = world.Owner,
    };
}
