// <copyright file="ProjectReportsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Forecast, profitability, closure checks and closure of a project over HTTP, and the work in progress and revenue recognition listings.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectReportsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Projects = ProjectBillingTestSupport.Projects;

    /// <summary>The reports of a project answer and refuse an unknown project.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reports_AnswerForAProject()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjReports");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "RP-1");

        using var forecast = await client.GetAtAsync($"{Projects}/{project}/forecast");
        using var profitability = await client.GetAtAsync($"{Projects}/{project}/profitability");
        using var checks = await client.GetAtAsync($"{Projects}/{project}/closure-checks");
        using var unknown = await client.GetAtAsync($"{Projects}/{Guid.NewGuid()}/forecast");

        Assert.Equal(HttpStatusCode.OK, forecast.StatusCode);
        Assert.Equal(HttpStatusCode.OK, profitability.StatusCode);
        Assert.True((await checks.PayloadAsync()).GetProperty("can_close").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>A project with nothing pending closes, and closing it again is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Close_ClosesACleanProjectOnce()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjCloseClean");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "CC-1");

        using var closed = await client.PostAsJsonAsync($"{Projects}/{project}/close", new { reason = "Delivered" });
        using var again = await client.PostAsJsonAsync($"{Projects}/{project}/close", new { });

        Assert.True(closed.IsSuccessStatusCode, closed.StatusCode.ToString());
        Assert.Equal("closed", (await closed.PayloadAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("prj_closure_already_closed", await again.CodeAsync());
    }

    /// <summary>The valuation runs and the recognitions of a world without any are lists, and invalid requests are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task RevenueRoutes_ListAndValidate()
    {
        var world = await factory.SeedPurchasesWorldAsync("PrjRevenue");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var project = await client.CreateProjectAsync(world, "RV-1");

        using var runs = await client.GetAtAsync($"{Projects}/wip-valuations");
        using var recognitions = await client.GetAtAsync($"{Projects}/{project}/revenue-recognitions");
        using var future = await client.PostAsJsonAsync($"{Projects}/{project}/revenue-recognitions", new { accounting_period_date = "2099-01-31" });
        using var invalid = await client.PostAsJsonAsync($"{Projects}/{project}/wip-valuations", new { period_end_date = "2026-03-31", valuation_method = "nonsense" });

        Assert.Equal(HttpStatusCode.OK, runs.StatusCode);
        Assert.Equal(HttpStatusCode.OK, recognitions.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }
}
