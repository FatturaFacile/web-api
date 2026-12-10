// <copyright file="InventoryProductBarcodesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryProductBarcodesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Products = InventoryTestSupport.Root + "/products";

    [Fact]
    public async Task Barcode_DefaultsToSvgAndExposesTheEncodedValue()
    {
        var world = await factory.SeedInventoryWorldAsync("Barcodes");
        var product = await factory.AddProductAsync(world.Tenant, "BC-1");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{Products}/{product}/barcode");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("svg", response.Content.Headers.ContentType?.MediaType, StringComparison.Ordinal);
        Assert.True(response.Headers.Contains("X-Barcode-Value"));
        Assert.True(response.Headers.Contains("X-Barcode-Type"));
    }

    [Fact]
    public async Task Barcode_Png_ReturnsPngBytes()
    {
        var world = await factory.SeedInventoryWorldAsync("Barcodes");
        var product = await factory.AddProductAsync(world.Tenant, "BC-2");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{Products}/{product}/barcode?format=png&type=code128&scale=3&height=50");

        var bytes = await response.Content.ReadAsByteArrayAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0x89, bytes[0]);
        Assert.Equal((byte)'P', bytes[1]);
    }

    [Fact]
    public async Task Barcode_Ean13_UsesTheStoredBarcode()
    {
        var world = await factory.SeedInventoryWorldAsync("Barcodes");
        var product = await factory.AddProductAsync(world.Tenant, "BC-3", barcode: "4006381333931");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{Products}/{product}/barcode?type=ean13");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("4006381333931", response.Headers.GetValues("X-Barcode-Value").Single());
    }

    [Fact]
    public async Task Barcode_Qr_Renders()
    {
        var world = await factory.SeedInventoryWorldAsync("Barcodes");
        var product = await factory.AddProductAsync(world.Tenant, "BC-4");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{Products}/{product}/barcode?type=qrcode&format=png");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Barcode_UnknownOrForeignProduct_Returns404()
    {
        var world = await factory.SeedInventoryWorldAsync("Barcodes");
        var foreign = await factory.AddProductAsync(world.Foreign, "BC-F");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await client.GetAtAsync($"{Products}/{Guid.NewGuid()}/barcode");
        using var other = await client.GetAtAsync($"{Products}/{foreign}/barcode");

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
    }

    [Fact]
    public async Task Barcode_InvalidParameters_Return422()
    {
        var world = await factory.SeedInventoryWorldAsync("Barcodes");
        var product = await factory.AddProductAsync(world.Tenant, "BC-5");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var type = await client.GetAtAsync($"{Products}/{product}/barcode?type=nope");
        using var scale = await client.GetAtAsync($"{Products}/{product}/barcode?scale=abc");
        using var format = await client.GetAtAsync($"{Products}/{product}/barcode?format=gif");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, type.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, scale.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, format.StatusCode);
    }

    [Fact]
    public async Task Barcode_AnonymousIs401_DeniedModuleIs403_ReaderCanRead()
    {
        var world = await factory.SeedInventoryWorldAsync("Barcodes");
        var product = await factory.AddProductAsync(world.Tenant, "BC-6");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var noAuth = await anonymous.GetAtAsync($"{Products}/{product}/barcode");
        using var forbidden = await denied.GetAtAsync($"{Products}/{product}/barcode");
        using var ok = await reader.GetAtAsync($"{Products}/{product}/barcode");

        Assert.Equal(HttpStatusCode.Unauthorized, noAuth.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
    }
}
