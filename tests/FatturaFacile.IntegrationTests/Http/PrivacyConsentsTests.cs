// <copyright file="PrivacyConsentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PrivacyConsentsTests(PrivacyFactory factory) : IClassFixture<PrivacyFactory>
{
    [Fact]
    public async Task Store_ChainsTheEntries()
    {
        var world = await factory.SeedPrivacyWorldAsync("consent-chain");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await client.CreateAsync(PrivacyTestSupport.Consents, PrivacyTestSupport.ConsentBody());
        var second = await client.CreateAsync(PrivacyTestSupport.Consents, PrivacyTestSupport.ConsentBody(granted: false));

        Assert.Equal((1, 2), (first.GetProperty("sequence").GetInt32(), second.GetProperty("sequence").GetInt32()));
        Assert.Equal(first.GetProperty("entry_hash").GetString(), second.GetProperty("previous_entry_hash").GetString());
        Assert.False(second.GetProperty("consent_granted").GetBoolean());
        Assert.DoesNotContain("jane@example.test", first.GetRawText(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Store_WithoutTheRequiredFields_ReturnsEveryError()
    {
        var world = await factory.SeedPrivacyWorldAsync("consent-422");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(PrivacyTestSupport.Consents, new { purpose_code = "lower case", ip_address = "nope" });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var key in new[] { "subject_type", "subject_identifier", "purpose_code", "consent_granted", "policy_version", "proof_channel", "ip_address" })
        {
            Assert.True(body.HasError(key), key);
        }
    }

    [Fact]
    public async Task Index_FiltersAndReportsTheChainStatus()
    {
        var world = await factory.SeedPrivacyWorldAsync("consent-index");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.CreateAsync(PrivacyTestSupport.Consents, PrivacyTestSupport.ConsentBody("a@example.test", "NEWSLETTER", true));
        _ = await client.CreateAsync(PrivacyTestSupport.Consents, PrivacyTestSupport.ConsentBody("b@example.test", "MARKETING", false));

        using var all = await client.GetAtAsync(PrivacyTestSupport.Consents);
        using var byIdentifier = await client.GetAtAsync($"{PrivacyTestSupport.Consents}?subject_identifier=b@example.test");
        using var byPurpose = await client.GetAtAsync($"{PrivacyTestSupport.Consents}?purpose_code=NEWSLETTER");
        using var byGranted = await client.GetAtAsync($"{PrivacyTestSupport.Consents}?consent_granted=false");
        using var byPolicy = await client.GetAtAsync($"{PrivacyTestSupport.Consents}?policy_version=v2");
        var allBody = await all.ReadJsonAsync();

        Assert.Equal(2, allBody.GetProperty("data").GetArrayLength());
        Assert.True(allBody.GetProperty("meta").GetProperty("chain").GetProperty("is_intact").GetBoolean());
        Assert.Equal(["MARKETING"], (await byIdentifier.ReadJsonAsync()).Strings("purpose_code"));
        Assert.Equal(["NEWSLETTER"], (await byPurpose.ReadJsonAsync()).Strings("purpose_code"));
        Assert.Equal(["MARKETING"], (await byGranted.ReadJsonAsync()).Strings("purpose_code"));
        Assert.Empty((await byPolicy.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    [Fact]
    public async Task Index_WithAnInvalidBooleanFilter_IsRejected()
    {
        var world = await factory.SeedPrivacyWorldAsync("consent-filter");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{PrivacyTestSupport.Consents}?consent_granted=maybe");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("consent_granted"));
    }

    [Fact]
    public async Task Ledgers_OfDifferentTenants_AreIndependent()
    {
        var world = await factory.SeedPrivacyWorldAsync("consent-tenancy");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        _ = await owner.CreateAsync(PrivacyTestSupport.Consents, PrivacyTestSupport.ConsentBody());

        var foreign = await stranger.CreateAsync(PrivacyTestSupport.Consents, PrivacyTestSupport.ConsentBody());
        using var strangerIndex = await stranger.GetAtAsync(PrivacyTestSupport.Consents);

        Assert.Equal(1, foreign.GetProperty("sequence").GetInt32());
        Assert.Equal(1, (await strangerIndex.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }
}
