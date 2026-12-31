// <copyright file="RmaEnginePhotosTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.RmaEngineSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The evidence photos of the returns of the RMA engine: upload and download.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class RmaEnginePhotosTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00];

    [Fact]
    public async Task Photos_AreUploadedAndDownloadedInsideTheFolderOfTheCompany()
    {
        var world = await factory.SeedReturnsWorldAsync("EngPhotos");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsync(EngineRoot + "/photos", Upload("warehouse", ("front.png", "image/png", Png), ("back.png", "image/png", Png)));
        var photos = (await created.ReadJsonAsync()).GetProperty("data");
        var path = photos[0].GetProperty("path").GetString()!;
        using var defaultKind = await client.PostAsync(EngineRoot + "/photos", Upload(null, ("a.png", "image/png", Png)));
        using var downloaded = await client.GetAtAsync(EngineRoot + "/photos?path=" + Uri.EscapeDataString(path));

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(2, photos.GetArrayLength());
        Assert.StartsWith("rma/" + world.Tenant.ToString("D") + "/", path, StringComparison.Ordinal);
        Assert.EndsWith(".png", path, StringComparison.Ordinal);
        Assert.Equal(("front.png", "image/png", Png.Length, "warehouse"), (photos[0].GetProperty("name").GetString(), photos[0].GetProperty("mime").GetString(), photos[0].GetProperty("size").GetInt32(), photos[0].GetProperty("kind").GetString()));
        Assert.Equal("customer", (await defaultKind.ReadJsonAsync()).GetProperty("data")[0].GetProperty("kind").GetString());
        Assert.Equal((HttpStatusCode.OK, "image/png"), (downloaded.StatusCode, downloaded.Content.Headers.ContentType?.MediaType));
        Assert.Equal(Png, await downloaded.Content.ReadAsByteArrayAsync());
    }

    [Fact]
    public async Task Upload_RefusesAnythingButSmallImagesInSmallNumbers()
    {
        var world = await factory.SeedReturnsWorldAsync("EngPhotoRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var none = await client.PostAsync(EngineRoot + "/photos", Upload(null));
        using var text = await client.PostAsync(EngineRoot + "/photos", Upload(null, ("a.txt", "text/plain", [1, 2])));
        using var badKind = await client.PostAsync(EngineRoot + "/photos", Upload("alien", ("a.png", "image/png", Png)));
        using var huge = await client.PostAsync(EngineRoot + "/photos", Upload(null, ("big.png", "image/png", new byte[(8192 * 1024) + 1])));
        using var many = await client.PostAsync(EngineRoot + "/photos", Upload(null, [.. Enumerable.Range(0, 11).Select(i => (i.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".png", "image/png", Png))]));

        Assert.Equal(["photos"], await none.ErrorKeysAsync());
        Assert.Equal(["photos.0"], await text.ErrorKeysAsync());
        Assert.Equal(["kind"], await badKind.ErrorKeysAsync());
        Assert.Equal(["photos.0"], await huge.ErrorKeysAsync());
        Assert.Equal(["photos"], await many.ErrorKeysAsync());
    }

    [Fact]
    public async Task Download_RefusesPathsOfOtherCompaniesAndOfMissingFiles()
    {
        var world = await factory.SeedReturnsWorldAsync("EngPhotoScope");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var denied = await factory.AddEngineDeniedAsync(world);
        var tenant = world.Tenant.ToString("D");
        var missingName = Guid.NewGuid().ToString("D");
        var foreignTenant = world.Foreign.ToString("D");
        using var blocked = await factory.CreateBearerClientAsync(denied);

        using var foreign = await client.GetAtAsync($"{EngineRoot}/photos?path=rma/{foreignTenant}/x.png");
        using var traversal = await client.GetAtAsync($"{EngineRoot}/photos?path=rma/{tenant}/../x.png");
        using var missing = await client.GetAtAsync($"{EngineRoot}/photos?path=rma/{tenant}/{missingName}.png");
        using var noPath = await client.GetAtAsync(EngineRoot + "/photos");
        using var forbidden = await blocked.GetAtAsync($"{EngineRoot}/photos?path=rma/{tenant}/x.png");
        using var forbiddenUpload = await blocked.PostAsync(EngineRoot + "/photos", Upload(null, ("a.png", "image/png", Png)));

        Assert.All(new[] { foreign, traversal, missing, noPath }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["path"], await foreign.ErrorKeysAsync());
        Assert.Equal("rma_engine_photo_not_found", await missing.ProblemCodeAsync());
        Assert.Equal((HttpStatusCode.Forbidden, HttpStatusCode.Forbidden), (forbidden.StatusCode, forbiddenUpload.StatusCode));
    }

    private static MultipartFormDataContent Upload(string? kind, params (string Name, string Type, byte[] Content)[] files)
    {
        var form = new MultipartFormDataContent();
        foreach (var (name, type, content) in files)
        {
            var part = new ByteArrayContent(content);
            part.Headers.ContentType = new MediaTypeHeaderValue(type);
            form.Add(part, "photos", name);
        }

        if (kind is not null)
        {
            form.Add(new StringContent(kind), "kind");
        }

        return form.Readable();
    }
}
