// <copyright file="QualityProcedureSpcChartTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Quality;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>SPC samples and chart, controlled procedures and quality indicators over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class QualityProcedureSpcChartTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/quality";
    private const string Characteristics = $"{Root}/spc/characteristics";
    private const string Procedures = $"{Root}/procedures";

    /// <summary>Samples are validated, recorded, charted and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Samples_AreRecorded_Charted_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("QualityChart");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = (await client.CreateAsync(Characteristics, new { code = "D1", name = "Diameter", subgroup_size = 2, lower_spec_limit = 0, upper_spec_limit = 40 })).Id();
        var samples = $"{Characteristics}/{id}/samples";

        using var invalid = await client.PostAsJsonAsync(samples, new { measurements = new[] { 1 }, instrument_id = Guid.NewGuid() });
        using var wrongSize = await client.PostAsJsonAsync(samples, new { measurements = new[] { 1, 2, 3 } });
        using var denied = await reader.PostAsJsonAsync(samples, new { measurements = new[] { 9, 11 } });
        for (var day = 1; day <= 4; day++)
        {
            _ = await client.CreateAsync(samples, new { measurements = new[] { 9, 11 }, sampled_at = new DateTime(2026, 1, day, 8, 0, 0, DateTimeKind.Utc) });
        }

        var outlier = await client.CreateAsync(samples, new { measurements = new[] { 29, 31 }, sampled_at = "2026-01-05T08:00:00Z", lot = "L-5" });
        using var chart = await reader.GetAtAsync($"{Characteristics}/{id}/chart?limit=4");
        using var list = await reader.GetAtAsync(samples);
        using var deleted = await client.DeleteAsync(new Uri($"{Root}/spc/samples/{outlier.Id()}", UriKind.Relative));
        using var missing = await client.DeleteAsync(new Uri($"{Root}/spc/samples/{outlier.Id()}", UriKind.Relative));
        _ = await client.PutAsJsonAsync($"{Characteristics}/{id}", new { status = "archived" });
        using var archived = await client.PostAsJsonAsync(samples, new { measurements = new[] { 9, 11 } });

        var errors = await invalid.ReadJsonAsync();
        Assert.True(errors.HasError("measurements"));
        Assert.True(errors.HasError("instrument_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongSize.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.NotEqual(0, outlier.GetProperty("violations").GetArrayLength());
        var data = (await chart.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(4, data.GetProperty("subgroup_count").GetInt32());
        Assert.False(data.GetProperty("in_control").GetBoolean());
        Assert.Equal(5, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, archived.StatusCode);
    }

    /// <summary>A procedure is drafted, submitted, rejected, approved by another user, revised and withdrawn.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Procedures_FollowTheApprovalLifecycle()
    {
        var world = await factory.SeedPurchasesWorldAsync("QualityProcedure");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var invalid = await client.PostAsJsonAsync(Procedures, new { document_id = Guid.NewGuid(), owner_id = Guid.NewGuid() });
        var id = (await client.CreateAsync(Procedures, new { code = "P-1", title = "Purchasing" })).Id();
        var item = $"{Procedures}/{id}";
        using var duplicate = await client.PostAsJsonAsync(Procedures, new { code = "P-1", title = "x" });
        using var withoutText = await client.PostAtAsync($"{item}/submit");
        using var updated = await client.PutAsJsonAsync(item, new { description = "Text", review_due_date = "2026-01-01" });
        using var submitted = await client.PostAtAsync($"{item}/submit");
        using var locked = await client.PutAsJsonAsync(item, new { title = "x" });
        using var forbidden = await reader.PostAtAsync($"{item}/approve");
        using var own = await client.PostAtAsync($"{item}/approve");
        using var rejected = await client.PostAsJsonAsync($"{item}/reject", new { reason = "Incomplete" });
        using var earlyRevision = await client.PostAtAsync($"{item}/revise");
        using var earlyWithdrawal = await client.PostAtAsync($"{item}/obsolete");
        using var shown = await reader.GetAtAsync(item);
        using var list = await reader.GetAtAsync($"{Procedures}?status=rejected&code=P-1");
        using var effective = await reader.GetAtAsync($"{Procedures}?effective=1");
        using var missing = await client.GetAtAsync($"{Procedures}/{Guid.NewGuid()}");
        using var kpis = await reader.GetAtAsync($"{Root}/kpis");
        using var dashboard = await reader.GetAtAsync($"{Root}/area10/dashboard");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withoutText.StatusCode);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("pending_approval", (await submitted.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, own.StatusCode);
        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, earlyRevision.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, earlyWithdrawal.StatusCode);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(["P-1"], (await list.ReadJsonAsync()).Strings("code"));
        Assert.Empty((await effective.ReadJsonAsync()).Strings("code"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, kpis.StatusCode);
        Assert.Equal("0.00", (await dashboard.ReadJsonAsync()).GetProperty("data").GetProperty("qms").GetProperty("copq").GetProperty("CHF").GetString());
    }

    /// <summary>Approving a revision makes the previous version obsolete.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Procedures_ApprovedRevisionReplacesThePreviousVersion()
    {
        var world = await factory.SeedPurchasesWorldAsync("QualityRevision");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = (await client.CreateAsync(Procedures, new { code = "P-2", title = "Sales", description = "Text" })).Id();
        using var submitted = await client.PostAtAsync($"{Procedures}/{first}/submit");
        await ChangeAuthorAsync(Guid.Parse(first));
        using var approved = await client.PostAtAsync($"{Procedures}/{first}/approve");

        using var revised = await client.PostAtAsync($"{Procedures}/{first}/revise");
        var second = (await revised.ReadJsonAsync()).GetProperty("data").Id();
        using var resubmitted = await client.PostAtAsync($"{Procedures}/{second}/submit");
        await ChangeAuthorAsync(Guid.Parse(second));
        using var replaced = await client.PostAtAsync($"{Procedures}/{second}/approve");
        using var previous = await client.GetAtAsync($"{Procedures}/{first}");
        using var withdrawn = await client.PostAtAsync($"{Procedures}/{second}/obsolete");

        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal(HttpStatusCode.Created, revised.StatusCode);
        Assert.Equal(2, (await replaced.ReadJsonAsync()).GetProperty("data").GetProperty("version").GetInt32());
        Assert.Equal("obsolete", (await previous.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("obsolete", (await withdrawn.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    private Task<int> ChangeAuthorAsync(Guid id) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var procedure = await ctx.Set<QualityProcedure>().IgnoreQueryFilters().SingleAsync(x => x.Id == id);
            procedure.AuthorId = Guid.NewGuid();
            return await ctx.SaveChangesAsync();
        });
}
