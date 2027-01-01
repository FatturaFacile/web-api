// <copyright file="CrmMarketingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Campaigns, segments, consents and contact merges over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CrmMarketingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = CrmTestSupport.Root;

    [Fact]
    public async Task ACampaign_CollectsMembersAndHonoursConsent()
    {
        var world = await factory.SeedCrmWorldAsync("Campaigns");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var campaign = (await ReadAsync(await client.PostAsJsonAsync(Root + "/campaigns", new { name = "Spring", budgeted_cost = 100, actual_cost = 50, actual_revenue = 200 }), HttpStatusCode.Created)).GetProperty("data");
        var id = campaign.Id();
        Assert.StartsWith("CMP-", campaign.GetProperty("code").GetString(), StringComparison.Ordinal);
        using var taken = await client.PostAsJsonAsync(Root + "/campaigns", new { name = "Again", code = campaign.GetProperty("code").GetString() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);

        var lead = (await ReadAsync(await client.PostAsJsonAsync(Root + "/leads", new { company_name = "Alfa SA", email = "info@alfa.test", campaign_id = id }), HttpStatusCode.Created)).GetProperty("data");
        Assert.Equal(id, lead.GetProperty("campaign_id").GetString());
        using var unknown = await client.PostAsJsonAsync(Root + "/leads", new { company_name = "Beta", campaign_id = Guid.NewGuid() });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);

        var added = (await ReadAsync(await client.PostAsJsonAsync($"{Root}/campaigns/{id}/members", new { lead_id = lead.Id() }), HttpStatusCode.Created)).GetProperty("data");
        Assert.Equal(1, added.GetProperty("added").GetInt32());
        var twice = (await ReadAsync(await client.PostAsJsonAsync($"{Root}/campaigns/{id}/members", new { lead_id = lead.Id() }), HttpStatusCode.Created)).GetProperty("data");
        Assert.Equal(0, twice.GetProperty("added").GetInt32());

        var sent = (await OkAsync(await client.PostAsJsonAsync($"{Root}/campaigns/{id}/send", new { subject = "Hello", body = "News" }))).GetProperty("data");
        Assert.Equal(0, sent.GetProperty("sent").GetInt32());
        Assert.Equal(1, sent.GetProperty("suppressed").GetInt32());

        var members = (await OkAsync(await client.GetAtAsync($"{Root}/campaigns/{id}/members?status=suppressed"))).GetProperty("data");
        var member = Assert.Single(members.EnumerateArray().ToList());
        _ = await OkAsync(await client.GetAtAsync($"{Root}/campaigns/{id}/roi"));
        Assert.Single((await OkAsync(await client.GetAtAsync(Root + "/campaigns"))).GetProperty("data").EnumerateArray());
        _ = await OkAsync(await client.GetAtAsync($"{Root}/campaigns/{id}"));
        using var removed = await client.DeleteAtAsync($"{Root}/campaigns/{id}/members/{member.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        using var missing = await client.GetAtAsync($"{Root}/campaigns/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task ASegment_FollowsItsConditionsAndTheConsentRegister()
    {
        var world = await factory.SeedCrmWorldAsync("Segments");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var contact = await factory.AddContactAsync(world.TenantId, "Gamma SA");
        _ = await factory.AddContactAsync(world.TenantId, "Delta SA", country: "IT");

        var segment = (await ReadAsync(
            await client.PostAsJsonAsync(Root + "/segments", new { name = "Swiss", entity = "contacts", filters = new[] { new { field = "country", @operator = "eq", value = "CH" } } }),
            HttpStatusCode.Created)).GetProperty("data");
        var id = segment.Id();
        Assert.Equal(1, segment.GetProperty("members_count").GetInt32());
        using var invalid = await client.PostAsJsonAsync(Root + "/segments", new { name = "Bad", entity = "contacts", filters = new[] { new { field = "password", @operator = "eq", value = "x" } } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);

        var changed = (await OkAsync(await client.PutAsJsonAsync(
            $"{Root}/segments/{id}",
            new { filters = new object[] { new { field = "consent", channel = "email", purpose = "marketing" } } }))).GetProperty("data");
        Assert.Equal(0, changed.GetProperty("members_count").GetInt32());

        var granted = await ReadAsync(await client.PostAsJsonAsync(Root + "/consents", new { contact_id = contact, channel = "email", purpose = "marketing", status = "granted", source = "web_form" }), HttpStatusCode.Created);
        Assert.Equal("granted", granted.GetProperty("status").GetString());
        var preview = (await OkAsync(await client.GetAtAsync($"{Root}/segments/{id}/members"))).GetProperty("data");
        Assert.Equal("Gamma SA", Assert.Single(preview.EnumerateArray().ToList()).GetProperty("name").GetString());

        _ = await ReadAsync(await client.PostAsJsonAsync(Root + "/consents", new { contact_id = contact, channel = "email", purpose = "marketing", status = "withdrawn", source = "phone" }), HttpStatusCode.Created);
        var register = await OkAsync(await client.GetAtAsync($"{Root}/consents?contact_id={contact}"));
        Assert.Equal(2, register.GetProperty("history").GetArrayLength());
        Assert.Equal("withdrawn", Assert.Single(register.GetProperty("effective").EnumerateArray().ToList()).GetProperty("status").GetString());

        Assert.Single((await OkAsync(await client.GetAtAsync(Root + "/segments"))).GetProperty("data").EnumerateArray());
        _ = await OkAsync(await client.GetAtAsync($"{Root}/segments/{id}"));
        using var removed = await client.DeleteAtAsync($"{Root}/segments/{id}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
    }

    [Fact]
    public async Task AMerge_KeepsOneContactAndFillsItsGaps()
    {
        var world = await factory.SeedCrmWorldAsync("ContactMerge");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var survivor = await factory.AddContactAsync(world.TenantId, "Epsilon SA");
        var merged = await factory.AddContactAsync(world.TenantId, "Epsilon", configure: c => c.SetChannels("info@epsilon.test", "+41911234567"));
        _ = await client.CreateAddressAsync(merged);

        var merge = await ReadAsync(await client.PostAsJsonAsync(Root + "/contact-merges", new { survivor_id = survivor, merged_id = merged }), HttpStatusCode.Created);
        Assert.Equal(survivor.ToString(), merge.GetProperty("survivor_contact_id").GetString());
        var kept = (await OkAsync(await client.GetAtAsync($"{Root}/contacts/{survivor}"))).GetProperty("data");
        Assert.Equal("info@epsilon.test", kept.GetProperty("email").GetString());
        using var gone = await client.GetAtAsync($"{Root}/contacts/{merged}");
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Single((await OkAsync(await client.GetAtAsync(Root + "/contact-merges"))).GetProperty("data").EnumerateArray());
        using var itself = await client.PostAsJsonAsync(Root + "/contact-merges", new { survivor_id = survivor, merged_id = survivor });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, itself.StatusCode);
    }

    private static Task<JsonElement> OkAsync(HttpResponseMessage response) => ReadAsync(response, HttpStatusCode.OK);

    private static Task<JsonElement> ReadAsync(HttpResponseMessage response, HttpStatusCode expected) =>
        response.ReadJsonExpectingAsync(expected);
}
