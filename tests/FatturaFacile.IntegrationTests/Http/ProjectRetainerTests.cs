// <copyright file="ProjectRetainerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The prepaid retainer of a project over HTTP: balance, top-up and consumption of the queued hours.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectRetainerTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Projects = ProjectBillingTestSupport.Projects;

    /// <summary>A project without a billing contract has no retainer, and a contract that is not a retainer refuses the top-up.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Retainer_RequiresARetainerContract()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjRetNone");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "RN-1");

        using var missing = await client.GetAtAsync($"{Projects}/{project}/retainer");
        _ = await client.ActivateContractAsync(project, new { billing_model = "time_and_materials" });
        using var topUp = await client.PostAsJsonAsync($"{Projects}/{project}/retainer/top-up", new { hours = 5 });
        using var consume = await client.PostAsJsonAsync($"{Projects}/{project}/retainer/consume", new { });

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, topUp.StatusCode);
        Assert.Equal("prj_billing_not_a_retainer_contract", await topUp.CodeAsync());
        Assert.Equal(HttpStatusCode.Conflict, consume.StatusCode);
    }

    /// <summary>Top-ups add to the allowance, an empty top-up is refused and the queued hours burn the bank.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Retainer_TopsUpAndConsumes()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjRetBank");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "RB-1");
        _ = await client.ActivateContractAsync(project, new { billing_model = "prepaid_retainer", prepaid_hours_allowance = 10, low_balance_alert_threshold_percent = 20 });

        using var empty = await client.PostAsJsonAsync($"{Projects}/{project}/retainer/top-up", new { note = "nothing" });
        using var topUp = await client.PostAsJsonAsync($"{Projects}/{project}/retainer/top-up", new { hours = 5, note = "Extra bank" });
        using var before = await client.GetAtAsync($"{Projects}/{project}/retainer");
        _ = await factory.AddQueuedHoursAsync(world, project, "2026-03-02", 4m, 100m);
        using var consume = await client.PostAsJsonAsync($"{Projects}/{project}/retainer/consume", new { up_to_date = "2026-03-31" });
        using var again = await client.PostAsJsonAsync($"{Projects}/{project}/retainer/consume", new { up_to_date = "2026-03-31" });
        using var after = await client.GetAtAsync($"{Projects}/{project}/retainer");
        using var preview = await client.GetAtAsync($"{Projects}/{project}/billing/contract/time-and-materials?up_to_date=2026-03-31");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(topUp.IsSuccessStatusCode, topUp.StatusCode.ToString());
        Assert.Equal(15m, (await before.PayloadAsync()).GetProperty("balance").GetProperty("remaining_hours").GetDecimal());
        Assert.True(consume.IsSuccessStatusCode, consume.StatusCode.ToString());
        Assert.True(again.IsSuccessStatusCode, again.StatusCode.ToString());
        var balance = (await after.PayloadAsync()).GetProperty("balance");
        Assert.Equal(4m, balance.GetProperty("consumed_hours").GetDecimal());
        Assert.Equal(11m, balance.GetProperty("remaining_hours").GetDecimal());
        Assert.Equal(0m, (await preview.PayloadAsync()).GetProperty("hours_total").GetDecimal());
    }
}
