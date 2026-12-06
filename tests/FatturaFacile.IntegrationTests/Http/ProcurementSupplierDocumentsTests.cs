// <copyright file="ProcurementSupplierDocumentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementInsightsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementSupplierDocumentsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Expiring_ListsTheDocumentsThatExpireWithinTheHorizonSoonestFirst()
    {
        var world = await factory.SeedProcurementWorldAsync("DcExpiring");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "A", "Alpha");
        var lapsed = await factory.AddSupplierDocumentWithIdAsync(world.Tenant, supplier, "OLD", -3);
        var soon = await factory.AddSupplierDocumentWithIdAsync(world.Tenant, supplier, "DURC", 10);
        _ = await factory.AddSupplierDocumentWithIdAsync(world.Tenant, supplier, "FAR", 200);
        _ = await factory.AddSupplierDocumentWithIdAsync(world.Tenant, supplier, "UNDATED", null);
        var foreignSupplier = await factory.AddSupplierAsync(world.Foreign, "F", "Foreign");
        _ = await factory.AddSupplierDocumentWithIdAsync(world.Foreign, foreignSupplier, "FOREIGN", 1);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var byDefault = await http.ReadDataAsync($"{SupplierDocumentsRoot}/expiring");
        var wide = await http.ReadDataAsync($"{SupplierDocumentsRoot}/expiring?days=365");

        Assert.Equal([lapsed.ToString(), soon.ToString()], byDefault.EnumerateArray().Select(d => d.GetProperty("id").GetString()));
        Assert.True(byDefault[0].GetProperty("is_expired").GetBoolean());
        Assert.False(byDefault[1].GetProperty("is_expired").GetBoolean());
        Assert.Equal(3, wide.GetArrayLength());
    }

    [Theory]
    [InlineData("days=abc")]
    [InlineData("days=-1")]
    [InlineData("days=366")]
    public async Task Expiring_AnInvalidHorizonIsRejectedWith422(string query)
    {
        var world = await factory.SeedProcurementWorldAsync("DcExpiring422");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{SupplierDocumentsRoot}/expiring?{query}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("days", await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task Destroy_RemovesTheDocumentWith204()
    {
        var world = await factory.SeedProcurementWorldAsync("DcDelete");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "A", "Alpha");
        var document = await factory.AddSupplierDocumentWithIdAsync(world.Tenant, supplier, "DURC", 10);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.DeleteAtAsync($"{SupplierDocumentsRoot}/{document}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.False(await factory.SupplierDocumentExistsAsync(document));
    }

    [Fact]
    public async Task Destroy_UnknownAndForeignDocumentsAreRejectedWith404()
    {
        var world = await factory.SeedProcurementWorldAsync("DcDelete404");
        var foreignSupplier = await factory.AddSupplierAsync(world.Foreign, "F", "Foreign");
        var foreign = await factory.AddSupplierDocumentWithIdAsync(world.Foreign, foreignSupplier, "DURC", 10);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await http.DeleteAtAsync($"{SupplierDocumentsRoot}/{Guid.NewGuid()}");
        using var other = await http.DeleteAtAsync($"{SupplierDocumentsRoot}/{foreign}");

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.True(await factory.SupplierDocumentExistsAsync(foreign));
    }

    [Fact]
    public async Task ExpireQualifications_ExpiresTheSuppliersWithALapsedMandatoryDocument()
    {
        var world = await factory.SeedProcurementWorldAsync("DcExpire");
        var lapsed = await factory.AddSupplierAsync(world.Tenant, "A", "Lapsed");
        var valid = await factory.AddSupplierAsync(world.Tenant, "B", "Valid");
        var optional = await factory.AddSupplierAsync(world.Tenant, "C", "Optional");
        var foreign = await factory.AddSupplierAsync(world.Foreign, "F", "Foreign");
        _ = await factory.AddSupplierDocumentWithIdAsync(world.Tenant, lapsed, "DURC", -5, mandatory: true);
        _ = await factory.AddSupplierDocumentWithIdAsync(world.Tenant, valid, "DURC", 30, mandatory: true);
        _ = await factory.AddSupplierDocumentWithIdAsync(world.Tenant, optional, "ISO", -5);
        _ = await factory.AddSupplierDocumentWithIdAsync(world.Foreign, foreign, "DURC", -5, mandatory: true);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync($"{QualificationsRoot}/expire", new { }, HttpStatusCode.OK);

        Assert.Equal(1, data.GetProperty("expired").GetInt32());
        Assert.Equal(SupplierQualificationStatuses.Expired, await factory.QualificationOfAsync(lapsed));
        Assert.NotEqual(SupplierQualificationStatuses.Expired, await factory.QualificationOfAsync(valid));
        Assert.NotEqual(SupplierQualificationStatuses.Expired, await factory.QualificationOfAsync(optional));
        Assert.NotEqual(SupplierQualificationStatuses.Expired, await factory.QualificationOfAsync(foreign));
    }

    [Fact]
    public async Task ExpireQualifications_WithNothingLapsedExpiresNobody()
    {
        var world = await factory.SeedProcurementWorldAsync("DcExpireNone");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.PostForDataAsync($"{QualificationsRoot}/expire", new { }, HttpStatusCode.OK);

        Assert.Equal(0, data.GetProperty("expired").GetInt32());
    }
}
