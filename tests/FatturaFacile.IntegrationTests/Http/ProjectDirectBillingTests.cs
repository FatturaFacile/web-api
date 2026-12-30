// <copyright file="ProjectDirectBillingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Billing of a project without a billing contract over HTTP: time and materials and milestones.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectDirectBillingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Projects = ProjectBillingTestSupport.Projects;

    /// <summary>A project without a contract bills its queued hours directly, and a second request finds nothing left.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TimeAndMaterials_BillsAProjectWithoutContract()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjDirectTm");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "DT-1");
        _ = await factory.AddQueuedHoursAsync(world, project, "2026-03-02", 3m, 100m);

        using var drafted = await client.PostAsJsonAsync($"{Projects}/{project}/billing/time-and-materials", new { tax_rate = 0, up_to_date = "2026-03-31" });
        using var again = await client.PostAsJsonAsync($"{Projects}/{project}/billing/time-and-materials", new { tax_rate = 0, up_to_date = "2026-03-31" });

        Assert.Equal(HttpStatusCode.Created, drafted.StatusCode);
        Assert.Equal(300m, (await drafted.PayloadAsync()).GetProperty("total_net").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
    }

    /// <summary>A project with a billing contract is billed through the contract: the direct routes refuse.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DirectRoutes_RefuseWhenAContractExists()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjDirectContract");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "DC-1");
        var milestone = await client.CreateAsync($"{Projects}/{project}/milestones", new { name = "Design", milestone_date = "2026-04-01", billing_amount = 400 });
        _ = await client.ActivateContractAsync(project, new { billing_model = "time_and_materials" });

        // The tax rate is required: without it the request is refused before the contract is looked at
        using var tm = await client.PostAsJsonAsync($"{Projects}/{project}/billing/time-and-materials", new { tax_rate = 22 });
        using var ms = await client.PostAsJsonAsync($"{Projects}/{project}/billing/milestones/{milestone.Id()}", new { tax_rate = 22 });

        Assert.Equal(HttpStatusCode.Conflict, tm.StatusCode);
        Assert.Equal("prj_billing_contract_exists", await tm.CodeAsync());
        Assert.Equal(HttpStatusCode.Conflict, ms.StatusCode);
    }

    /// <summary>A completed milestone is invoiced once, an open or unknown one is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Milestone_BillsACompletedMilestoneOnce()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjDirectMs");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "DM-1");
        var milestone = await client.CreateAsync($"{Projects}/{project}/milestones", new { name = "Design", milestone_date = "2026-04-01", billing_amount = 400 });

        using var open = await client.PostAsJsonAsync($"{Projects}/{project}/billing/milestones/{milestone.Id()}", new { tax_rate = 0 });
        using var unknown = await client.PostAsJsonAsync($"{Projects}/{project}/billing/milestones/{Guid.NewGuid()}", new { tax_rate = 0 });
        using var done = await client.PostAtAsync($"{Projects}/milestones/{milestone.Id()}/complete");
        using var billed = await client.PostAsJsonAsync($"{Projects}/{project}/billing/milestones/{milestone.Id()}", new { tax_rate = 0 });
        using var twice = await client.PostAsJsonAsync($"{Projects}/{project}/billing/milestones/{milestone.Id()}", new { tax_rate = 0 });

        Assert.Equal("prj_billing_milestone_not_completed", await open.CodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.True(done.IsSuccessStatusCode, done.StatusCode.ToString());
        Assert.Equal(HttpStatusCode.Created, billed.StatusCode);
        Assert.Equal(400m, (await billed.PayloadAsync()).GetProperty("total_net").GetDecimal());
        Assert.Equal("prj_billing_milestone_already_billed", await twice.CodeAsync());
    }
}
