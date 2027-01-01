// <copyright file="SupplierQualificationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsignmentStockTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP integration tests of supplier qualification, checks and risk.</summary>
/// <param name="factory">The API factory.</param>
public sealed class SupplierQualificationTests(CustomerPortalTests.PortalApiFactory factory) : IClassFixture<CustomerPortalTests.PortalApiFactory>
{
    private const string Staff = "/api/v1/supplier-portal";

    /// <summary>A checklist is scored, a completed assessment is frozen and checks raise the risk.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Assessment_AndChecks_DriveTheRisk()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpQual");
        var other = await factory.SeedInvoicingWorldAsync("SpQualOther");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-Q1");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);

        var quality = await PostCreatedAsync(client, $"{Staff}/qualification-criteria", new { code = "QUALITY", name = "Quality", weight = "3", max_score = 5 });
        var price = await PostCreatedAsync(client, $"{Staff}/qualification-criteria", new { code = "PRICE", name = "Price", weight = "1", max_score = 10 });
        using var duplicate = await client.PostJsonAsync($"{Staff}/qualification-criteria", new { code = "PRICE", name = "Again", weight = "1" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        using var renamed = await client.PutJsonAsync($"{Staff}/qualification-criteria/{price.Id()}", new { name = "Price level" });
        _ = await renamed.ReadJsonExpectingAsync(HttpStatusCode.OK);
        Assert.Equal(2, (await DataAsync(client, $"{Staff}/qualification-criteria?active=1")).GetArrayLength());

        var assessment = await PostCreatedAsync(client, $"{Staff}/qualification-assessments", new { supplier_id = supplier, scores = new[] { new { criterion_id = quality.Id(), score = 4 } } });
        using var partial = await client.PostJsonAsync($"{Staff}/qualification-assessments/{assessment.Id()}/complete", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, partial.StatusCode);
        using var high = await client.PutJsonAsync($"{Staff}/qualification-assessments/{assessment.Id()}/scores", new { scores = new[] { new { criterion_id = price.Id(), score = 11 } } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, high.StatusCode);
        using var recorded = await client.PutJsonAsync($"{Staff}/qualification-assessments/{assessment.Id()}/scores", new { notes = "visit", scores = new[] { new { criterion_id = price.Id(), score = 5 } } });
        _ = await recorded.ReadJsonExpectingAsync(HttpStatusCode.OK);
        using var completing = await client.PostJsonAsync($"{Staff}/qualification-assessments/{assessment.Id()}/complete", new { });
        var completed = (await completing.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("72.50", completed.GetProperty("total_score").GetString());
        Assert.Equal("B", completed.GetProperty("band").GetString());
        using var frozen = await client.PutJsonAsync($"{Staff}/qualification-assessments/{assessment.Id()}/scores", new { scores = new[] { new { criterion_id = price.Id(), score = 9 } } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, frozen.StatusCode);
        _ = await DataAsync(client, $"{Staff}/qualification-assessments/{assessment.Id()}");
        Assert.Equal(1, (await DataAsync(client, $"{Staff}/qualification-assessments?supplier_id={supplier}&status=completed")).GetArrayLength());
        using var hidden = await stranger.GetAsync(new Uri($"{Staff}/qualification-assessments/{assessment.Id()}", UriKind.Relative));
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);

        _ = await PostCreatedAsync(client, $"{Staff}/checks", new { supplier_id = supplier, check_type = "sanctions", result = "failed" });
        var detail = await DataAsync(client, $"{Staff}/suppliers/{supplier}/risk");
        Assert.Equal("critical", detail.GetProperty("risk").GetProperty("level").GetString());
        Assert.Equal(1, detail.GetProperty("checks").GetArrayLength());
        Assert.Equal(1, (await DataAsync(client, $"{Staff}/risk?min_level=high")).GetArrayLength());
        Assert.Equal(0, (await DataAsync(client, $"{Staff}/risk?level=low")).GetArrayLength());
        _ = await DataAsync(client, $"{Staff}/checks?supplier_id={supplier}&check_type=sanctions&result=failed");
        using var recalculated = await client.PostJsonAsync($"{Staff}/risk/recalculate", new { });
        Assert.Equal(1, (await recalculated.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("evaluated").GetInt32());
        using var foreign = await stranger.PostJsonAsync($"{Staff}/checks", new { supplier_id = supplier, check_type = "sanctions", result = "passed" });
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
    }
}
