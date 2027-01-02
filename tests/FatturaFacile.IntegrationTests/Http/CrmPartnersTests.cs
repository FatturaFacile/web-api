// <copyright file="CrmPartnersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Partner tiers, partners, deal registrations and market development funds over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CrmPartnersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = CrmTestSupport.Root;

    [Fact]
    public async Task APartner_RegistersDealsClimbsTiersAndClaimsFunds()
    {
        var world = await factory.SeedCrmWorldAsync("Partners");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var tier = (await ReadAsync(await client.PostAsJsonAsync(Root + "/partner-tiers", new { code = "gold", name = "Gold", rank = 2, min_annual_revenue = 1000, mdf_percent = 10 }), HttpStatusCode.Created)).GetProperty("data");
        _ = await OkAsync(await client.PutAsJsonAsync($"{Root}/partner-tiers/{tier.Id()}", new { discount_percent = 15 }));
        _ = await OkAsync(await client.GetAtAsync($"{Root}/partner-tiers/{tier.Id()}"));
        Assert.Single((await OkAsync(await client.GetAtAsync(Root + "/partner-tiers"))).GetProperty("data").EnumerateArray());

        var partner = (await ReadAsync(await client.PostAsJsonAsync(Root + "/partners", new { name = "Reseller SA" }), HttpStatusCode.Created)).GetProperty("data");
        var id = partner.Id();
        using var early = await client.PostAsJsonAsync(Root + "/deal-registrations", new { partner_id = id, customer_name = "Acme AG" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        _ = await OkAsync(await client.PutAsJsonAsync($"{Root}/partners/{id}", new { status = "active" }));
        _ = await OkAsync(await client.GetAtAsync($"{Root}/partners/{id}"));
        Assert.Single((await OkAsync(await client.GetAtAsync(Root + "/partners?status=active"))).GetProperty("data").EnumerateArray());

        var deal = (await ReadAsync(await client.PostAsJsonAsync(Root + "/deal-registrations", new { partner_id = id, customer_name = "Acme AG", expected_amount = 5000 }), HttpStatusCode.Created)).GetProperty("data");
        _ = await OkAsync(await client.PostAsJsonAsync($"{Root}/deal-registrations/{deal.Id()}/approve", new { }));
        var rival = (await ReadAsync(await client.PostAsJsonAsync(Root + "/deal-registrations", new { partner_id = id, customer_name = "ACME-ag" }), HttpStatusCode.Created)).GetProperty("data");
        Assert.Equal(deal.Id(), rival.GetProperty("conflicts_with_id").GetString());
        using var protect = await client.PostAsJsonAsync($"{Root}/deal-registrations/{rival.Id()}/approve", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, protect.StatusCode);
        using var unexplained = await client.PostAsJsonAsync($"{Root}/deal-registrations/{rival.Id()}/reject", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unexplained.StatusCode);
        _ = await OkAsync(await client.PostAsJsonAsync($"{Root}/deal-registrations/{rival.Id()}/reject", new { reason = "Already protected" }));
        _ = await OkAsync(await client.PostAsJsonAsync($"{Root}/deal-registrations/{deal.Id()}/won", new { }));
        _ = await OkAsync(await client.GetAtAsync($"{Root}/deal-registrations/{deal.Id()}"));
        Assert.Equal(2, (await OkAsync(await client.GetAtAsync($"{Root}/deal-registrations?partner_id={id}"))).GetProperty("data").GetArrayLength());
        var expired = (await OkAsync(await client.PostAsJsonAsync(Root + "/deal-registrations/expire", new { }))).GetProperty("data");
        Assert.Equal(0, expired.GetProperty("expired").GetInt32());

        var evaluated = (await OkAsync(await client.PostAsJsonAsync($"{Root}/partners/{id}/evaluate-tier", new { }))).GetProperty("data");
        Assert.Equal(tier.Id(), evaluated.GetProperty("tier_id").GetString());
        var all = (await OkAsync(await client.PostAsJsonAsync(Root + "/partners/evaluate-tiers", new { }))).GetProperty("data");
        Assert.Equal(0, all.GetProperty("changed").GetInt32());

        var fund = (await ReadAsync(await client.PostAsJsonAsync(Root + "/mdf-funds", new { partner_id = id, fiscal_year = 2027 }), HttpStatusCode.Created)).GetProperty("data");
        var fundId = fund.Id();
        Assert.Equal(500m, fund.GetProperty("allocated_amount").GetDecimal());
        using var duplicate = await client.PostAsJsonAsync(Root + "/mdf-funds", new { partner_id = id, fiscal_year = 2027 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        using var excess = await client.PostAsJsonAsync($"{Root}/mdf-funds/{fundId}/claims", new { activity = "Fair", amount = 900 });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, excess.StatusCode);
        var claim = (await ReadAsync(await client.PostAsJsonAsync($"{Root}/mdf-funds/{fundId}/claims", new { activity = "Fair", amount = 400 }), HttpStatusCode.Created)).GetProperty("data");
        var second = (await ReadAsync(await client.PostAsJsonAsync($"{Root}/mdf-funds/{fundId}/claims", new { activity = "Mailing", amount = 50 }), HttpStatusCode.Created)).GetProperty("data");
        _ = await OkAsync(await client.PostAsJsonAsync($"{Root}/mdf-claims/{claim.Id()}/approve", new { }));
        _ = await OkAsync(await client.PostAsJsonAsync($"{Root}/mdf-claims/{claim.Id()}/pay", new { }));
        _ = await OkAsync(await client.PostAsJsonAsync($"{Root}/mdf-claims/{second.Id()}/reject", new { reason = "No receipt" }));
        var shown = (await OkAsync(await client.GetAtAsync($"{Root}/mdf-funds/{fundId}"))).GetProperty("data");
        Assert.Equal(100m, shown.GetProperty("summary").GetProperty("remaining").GetDecimal());
        Assert.Equal(2, (await OkAsync(await client.GetAtAsync($"{Root}/mdf-funds/{fundId}/claims"))).GetProperty("data").GetArrayLength());
        Assert.Single((await OkAsync(await client.GetAtAsync(Root + "/mdf-claims?status=paid"))).GetProperty("data").EnumerateArray());
        Assert.Single((await OkAsync(await client.GetAtAsync($"{Root}/mdf-funds?partner_id={id}&fiscal_year=2027"))).GetProperty("data").EnumerateArray());
        using var committed = await client.DeleteAtAsync($"{Root}/mdf-funds/{fundId}");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, committed.StatusCode);

        var spare = (await ReadAsync(await client.PostAsJsonAsync(Root + "/mdf-funds", new { partner_id = id, fiscal_year = 2028, allocated_amount = 10 }), HttpStatusCode.Created)).GetProperty("data");
        using var removedFund = await client.DeleteAtAsync($"{Root}/mdf-funds/{spare.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, removedFund.StatusCode);
        using var removedTier = await client.DeleteAtAsync($"{Root}/partner-tiers/{tier.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, removedTier.StatusCode);
        using var removedPartner = await client.DeleteAtAsync($"{Root}/partners/{id}");
        Assert.Equal(HttpStatusCode.NoContent, removedPartner.StatusCode);
    }

    private static Task<JsonElement> OkAsync(HttpResponseMessage response) => ReadAsync(response, HttpStatusCode.OK);

    private static Task<JsonElement> ReadAsync(HttpResponseMessage response, HttpStatusCode expected) =>
        response.ReadJsonExpectingAsync(expected);
}
