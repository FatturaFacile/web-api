// <copyright file="BondedWarehouseAutoRegisterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.BondedWarehousesTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The opt-in automatic registration keeps the proposal pending when something is left to decide.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class BondedWarehouseAutoRegisterTests(BondedAutoRegisterFactory factory) : IClassFixture<BondedAutoRegisterFactory>
{
    /// <summary>A declaration line without product or quantity is never registered automatically.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task IncompleteLines_StayPending()
    {
        var world = await factory.SeedSdiWorldAsync("BondAuto");
        var (warehouse, _) = await factory.SeedBondedMasterDataAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await CreatedAsync(client, $"{Root}/authorizations", AuthorizationBody(warehouse, "CH-AUTO-1", "Swiss_OZL", 100_000m));
        const string Customs = CustomsTestSupport.Root;
        using var created = await client.PostJsonAsync(Customs + "/declarations", CustomsTestSupport.ImportBody(world.Customer));
        var id = CustomsTestSupport.Id(await created.DataAsync(HttpStatusCode.Created));
        using var validated = await client.PostAtAsync($"{Customs}/declarations/{id}/validate");
        using var submitted = await client.PostAtAsync($"{Customs}/declarations/{id}/submit");

        var proposals = await ReadDataAsync(client, $"{Root}/mrn-proposals");

        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        Assert.Equal("pending", Assert.Single(proposals.EnumerateArray()).GetProperty("status").GetString());
    }
}
