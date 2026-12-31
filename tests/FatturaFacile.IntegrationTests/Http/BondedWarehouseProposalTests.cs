// <copyright file="BondedWarehouseProposalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.BondedWarehousesTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests of the MRN lot proposals raised by accepted import declarations.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class BondedWarehouseProposalTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Proposals = Root + "/mrn-proposals";

    /// <summary>An accepted import is proposed, confirmed or rejected once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Proposals_AreConfirmedOrRejectedOnce()
    {
        var world = await factory.SeedSdiWorldAsync("BondProposal");
        var other = await factory.SeedInvoicingWorldAsync("BondProposalOther");
        var (warehouse, product) = await factory.SeedBondedMasterDataAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var authorization = (await CreatedAsync(client, $"{Root}/authorizations", AuthorizationBody(warehouse, "CH-PROP-1", "Swiss_OZL", 100_000m))).Id();
        await SubmitImportAsync(client, world.Customer);
        await SubmitImportAsync(client, world.Customer);

        var listed = await ReadDataAsync(client, $"{Proposals}?status=pending");
        Assert.Equal(2, listed.GetArrayLength());
        Assert.Equal(authorization, listed[0].GetProperty("suggested_authorization_id").GetString());
        var first = listed[0].Id();
        var second = listed[1].Id();
        var mrn = listed[0].GetProperty("mrn_number").GetString();
        Assert.Equal(1, (await ReadDataAsync(client, $"{Proposals}?mrn={mrn}")).GetArrayLength());

        var confirm = new { authorization_id = authorization, vat_rate_percent = 8.1, quantity = 5, product_id = product, country_of_origin = "it" };
        using var invalid = await client.PostJsonAsync($"{Proposals}/{first}/confirm", new { });
        using var noQuantity = await client.PostJsonAsync($"{Proposals}/{first}/confirm", new { authorization_id = authorization, vat_rate_percent = 8.1, product_id = product });
        using var noProduct = await client.PostJsonAsync($"{Proposals}/{first}/confirm", new { authorization_id = authorization, vat_rate_percent = 8.1, quantity = 5 });
        using var foreign = await otherClient.PostJsonAsync($"{Proposals}/{first}/confirm", confirm);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noQuantity.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noProduct.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);

        var lot = await CreatedAsync(client, $"{Proposals}/{first}/confirm", confirm);
        Assert.Equal(mrn, lot.GetProperty("mrn_number").GetString());
        using var again = await client.PostJsonAsync($"{Proposals}/{first}/confirm", confirm);
        using var rejected = await client.PostJsonAsync($"{Proposals}/{second}/reject", new { reason = "Free circulation" });
        using var rejectedAgain = await client.PostJsonAsync($"{Proposals}/{second}/reject", new { });
        using var missing = await client.PostJsonAsync($"{Proposals}/{Guid.NewGuid()}/reject", new { });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("rejected", (await rejected.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, rejectedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    private static async Task SubmitImportAsync(HttpClient client, Guid customer)
    {
        const string Customs = CustomsTestSupport.Root;
        using var settings = await client.PutJsonAsync(Customs + "/settings", new
        {
            channel = "passar",
            trader_identification_number = "CHE123456789",
            declarant_number = 1,
            declarant_name = "Spedizioni SA",
            declarant_street = "Via Dogana 1",
            declarant_postal_code = "6830",
            declarant_city = "Chiasso",
            declarant_country = "CH",
        });
        using var created = await client.PostJsonAsync(Customs + "/declarations", CustomsTestSupport.ImportBody(customer));
        var id = CustomsTestSupport.Id(await created.DataAsync(HttpStatusCode.Created));
        using var validated = await client.PostAtAsync($"{Customs}/declarations/{id}/validate");
        using var submitted = await client.PostAtAsync($"{Customs}/declarations/{id}/submit");
        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
    }
}
