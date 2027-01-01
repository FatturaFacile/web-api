// <copyright file="SupplierVendorRatingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsignmentStockTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP integration tests of the vendor rating.</summary>
/// <param name="factory">The API factory.</param>
public sealed class SupplierVendorRatingTests(CustomerPortalTests.PortalApiFactory factory) : IClassFixture<CustomerPortalTests.PortalApiFactory>
{
    private const string Rating = "/api/v1/supplier-portal/vendor-rating";

    /// <summary>A recalculation stores a snapshot that the dashboard and scorecard show.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Recalculate_FeedsDashboardScorecardAndHistory()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpRating");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-R1");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var recalculated = await client.PostJsonAsync($"{Rating}/suppliers/{supplier}/recalculate", new { });
        _ = await recalculated.ReadJsonExpectingAsync(HttpStatusCode.OK);
        var dashboard = await DataAsync(client, $"{Rating}/dashboard?sort=name");
        Assert.NotEqual(JsonValueKind.Undefined, dashboard.ValueKind);
        var scorecard = await DataAsync(client, $"{Rating}/suppliers/{supplier}");
        Assert.Equal(supplier, scorecard.GetProperty("supplier").GetProperty("id").GetGuid());
        Assert.Equal("MANUAL", scorecard.GetProperty("current").GetProperty("trigger").GetString());
        _ = await DataAsync(client, $"{Rating}/suppliers/{supplier}/snapshots");
        using var all = await client.PostJsonAsync($"{Rating}/recalculate", new { });
        Assert.Equal(HttpStatusCode.Accepted, all.StatusCode);
        using var missing = await client.GetAsync($"{Rating}/suppliers/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>The profile is saved by managers only and must add up.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Profile_IsValidatedAndRestricted()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpRatingProfile");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "rater", TenantRoles.Member, "supplier_portal.write");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        var valid = new
        {
            weights = new { delivery = 25, quality = 25, price = 25, compliance = 25 },
            thresholds = new { a = 90, b = 75, c = 60 },
            window_months = 6,
        };

        Assert.Equal(12, (await DataAsync(owner, $"{Rating}/profile")).GetProperty("window_months").GetInt32());
        using var forbidden = await member.PutJsonAsync($"{Rating}/profile", valid);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        using var invalid = await owner.PutJsonAsync($"{Rating}/profile", new { weights = new { delivery = 50, quality = 25, price = 25, compliance = 25 }, thresholds = valid.thresholds, window_months = 6 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        using var saved = await owner.PutJsonAsync($"{Rating}/profile", valid);
        _ = await saved.ReadJsonExpectingAsync(HttpStatusCode.OK);
        Assert.Equal(6, (await DataAsync(owner, $"{Rating}/profile")).GetProperty("window_months").GetInt32());
    }

    /// <summary>The supplier reads its own rating only with a session.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task OwnRating_NeedsASupplierSession()
    {
        var world = await factory.SeedInvoicingWorldAsync("SpRatingSelf");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SP-R2");
        using var anonymous = factory.CreateHttpsClient();
        using var refused = await anonymous.GetAsync("/api/v1/supplier-self-service/vendor-rating");
        Assert.Equal(HttpStatusCode.Unauthorized, refused.StatusCode);

        using var portal = await factory.SignInSupplierAsync(world, supplier);
        var own = await DataAsync(portal, "/api/v1/supplier-self-service/vendor-rating");
        Assert.False(own.GetProperty("rated").GetBoolean());
    }
}
