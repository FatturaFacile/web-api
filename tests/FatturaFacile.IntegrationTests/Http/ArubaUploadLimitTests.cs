// <copyright file="ArubaUploadLimitTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The size limit of the files sent to Aruba, over HTTP, with a host that has a small limit.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ArubaUploadLimitTests(ArubaFactory factory) : IClassFixture<ArubaFactory>
{
    /// <summary>A file larger than the limit is refused by the upload and by the preflight.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Upload_RefusesAFileLargerThanTheLimit()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaUploadLimit");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var content = new string('x', ArubaFactory.MaxFileBytes + 1);

        using var upload = await PostAsync(client, ArubaTestSupport.Root + "/uploads/unsigned", content);
        using var preflight = await PostAsync(client, ArubaTestSupport.Root + "/uploads/unsigned/preflight", content);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, upload.StatusCode);
        Assert.Contains("1 kilobytes", (await upload.ReadJsonAsync()).GetProperty("errors").GetProperty("file")[0].GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, preflight.StatusCode);
    }

    private static Task<HttpResponseMessage> PostAsync(HttpClient client, string path, string content)
    {
        var form = new MultipartFormDataContent { { new ByteArrayContent(Encoding.UTF8.GetBytes(content)), "file", "IT01_00001.xml" } };
        return client.PostAsync(new Uri(path, UriKind.Relative), form);
    }
}
