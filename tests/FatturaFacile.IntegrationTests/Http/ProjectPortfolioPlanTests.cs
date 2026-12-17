// <copyright file="ProjectPortfolioPlanTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Projects, templates and baselines of the project portfolio over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ProjectPortfolioPlanTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/project-portfolio";

    /// <summary>A project is created, listed, shown, changed and deleted, and stays in its tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Projects_AreManaged_AndIsolated()
    {
        var world = await factory.SeedPurchasesWorldAsync("PflCrud");
        var other = await factory.SeedPurchasesWorldAsync("PflOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient();

        var created = await client.CreateAsync(Root, Body("P-1", new { customer_id = world.Supplier, project_manager_id = world.Owner }));
        var item = $"{Root}/{created.Id()}";
        using var duplicate = await client.PostAsJsonAsync(Root, Body("P-1"));
        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var references = await client.PostAsJsonAsync(Root, Body("P-2", new { customer_id = Guid.NewGuid(), cost_center_id = Guid.NewGuid(), project_manager_id = Guid.NewGuid() }));
        using var backwards = await client.PostAsJsonAsync(Root, Body("P-3", new { start_date = "2026-02-01", target_end_date = "2026-01-01" }));
        using var changed = await client.PutAsJsonAsync(item, new { name = "Renamed", status = "Active", planned_revenue = 1500.005, project_code = "P-1" });
        using var invalid = await client.PutAsJsonAsync(item, new { percent_complete = 101, name = (string?)null });
        using var listed = await client.GetAtAsync($"{Root}?status=Active&project_type=ClientBillable&search=renam");
        using var none = await client.GetAtAsync($"{Root}?search=absent");
        using var foreignShow = await stranger.GetAtAsync(item);
        using var foreignDelete = await stranger.DeleteAtAsync(item);
        using var unauthenticated = await anonymous.GetAtAsync(Root);
        using var deleted = await client.DeleteAtAsync(item);
        using var gone = await client.GetAtAsync(item);

        Assert.Equal("Planning", created.GetProperty("status").GetString());
        foreach (var response in new[] { duplicate, empty, references, backwards, invalid })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var data = (await listed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, data.GetProperty("kpis").GetProperty("total_projects").GetInt32());
        Assert.Equal(1, data.GetProperty("kpis").GetProperty("active_projects").GetInt32());
        Assert.Equal(1500.01m, data.GetProperty("kpis").GetProperty("total_planned_revenue").GetDecimal());
        Assert.Equal("Renamed", data.GetProperty("projects")[0].GetProperty("name").GetString());
        Assert.Equal(0, (await none.ReadJsonAsync()).GetProperty("data").GetProperty("projects").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>A template is instantiated with its plan, then baselined and compared.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Templates_AreInstantiated_AndBaselined()
    {
        var world = await factory.SeedPurchasesWorldAsync("PflTemplate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var template = await client.CreateAsync(Root, Body("T-1", new { is_template = true, template_name = "Standard", start_date = "2026-01-01", target_end_date = "2026-01-31" }));
        var plain = await client.CreateAsync(Root, Body("N-1"));
        await SeedPlanAsync(Guid.Parse(template.Id()));
        var instantiate = $"{Root}/templates/{template.Id()}/instantiate";

        var project = await client.CreateAsync(instantiate, new { project_code = "C-1", start_date = "2026-03-01" });
        var item = $"{Root}/{project.Id()}";
        using var missingCode = await client.PostAsJsonAsync(instantiate, new { });
        using var notTemplate = await client.PostAsJsonAsync($"{Root}/templates/{plain.Id()}/instantiate", new { project_code = "C-2" });
        using var templates = await client.GetAtAsync($"{Root}/templates");
        using var tree = await client.GetAtAsync(item);
        var baseline = await client.CreateAsync($"{item}/baselines", new { name = "Plan" });
        var second = await client.CreateAsync($"{item}/baselines", new { name = "Replan" });
        using var unnamed = await client.PostAsJsonAsync($"{item}/baselines", new { });
        using var variance = await client.GetAtAsync($"{item}/baselines/{baseline.Id()}/variance");
        using var foreignBaseline = await client.GetAtAsync($"{Root}/{plain.Id()}/baselines/{baseline.Id()}/variance");
        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/baselines", new { name = "x" });

        Assert.Equal("2026-03-31", project.GetProperty("target_end_date").GetString());
        Assert.Equal(8m, project.GetProperty("planned_hours").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingCode.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unnamed.StatusCode);
        foreach (var response in new[] { notTemplate, foreignBaseline, unknown })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Equal(["T-1"], (await templates.ReadJsonAsync()).Strings("project_code"));
        var plan = (await tree.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, plan.GetProperty("nodes").GetArrayLength());
        Assert.Equal(1, plan.GetProperty("dependencies").GetArrayLength());
        Assert.Equal(1, baseline.GetProperty("baseline_number").GetInt32());
        Assert.Equal(2, second.GetProperty("baseline_number").GetInt32());
        Assert.Equal(2, baseline.GetProperty("snapshot_json").GetProperty("nodes").GetArrayLength());
        var summary = (await variance.ReadJsonAsync()).GetProperty("data").GetProperty("summary");
        Assert.Equal(2, summary.GetProperty("nodes_compared").GetInt32());
        Assert.Equal(0m, summary.GetProperty("total_hours_variance").GetDecimal());
    }

    private static Dictionary<string, object?> Body(string code, object? extra = null)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["project_code"] = code,
            ["name"] = "Project " + code,
            ["project_type"] = "ClientBillable",
            ["billing_model"] = "FixedPrice",
        };
        if (extra is not null)
        {
            foreach (var property in JsonSerializer.SerializeToElement(extra).EnumerateObject())
            {
                body[property.Name] = property.Value;
            }
        }

        return body;
    }

    private static PflWbsNode Node(PflProject project, int order, int duration)
    {
        var node = new PflWbsNode { ProjectId = project.Id, SortOrder = order, Title = "Step", DurationDays = duration, PlannedHours = 4m };
        node.AssignTenant(project.TenantId);
        node.AssignCompany(project.CompanyId);
        return node;
    }

    /// <summary>Stores a plan: WBS nodes and links get their endpoints with the second half of the module.</summary>
    /// <param name="templateId">The template.</param>
    /// <returns>The rows written.</returns>
    private Task<int> SeedPlanAsync(Guid templateId) => factory.InGlobalScopeAsync(async db =>
    {
        var template = await db.Set<PflProject>().IgnoreQueryFilters().SingleAsync(p => p.Id == templateId);
        var first = Node(template, 1, 5);
        var second = Node(template, 2, 3);
        var link = new PflDependency { ProjectId = template.Id, PredecessorNodeId = first.Id, SuccessorNodeId = second.Id };
        link.AssignTenant(template.TenantId);
        link.AssignCompany(template.CompanyId);
        db.AddRange(first, second, link);
        return await db.SaveChangesAsync();
    });
}
