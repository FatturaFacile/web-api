// <copyright file="DebtCollectionOfficesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The Swiss debt enforcement offices.</summary>
/// <param name="factory">The API host.</param>
public sealed class DebtCollectionOfficesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/debt-collection/enforcement-offices";

    [Fact]
    public async Task Office_IsAddedListedChangedAndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcOffices");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var empty = await reader.GetAtAsync(Root);
        using var zurich = await client.PostAsJsonAsync(Root, new { name = "Betreibungsamt Zürich 1", postal_code_from = "8001", postal_code_to = "8008", address = "Bahnhofstrasse 1", postal_code = "8001", city = "Zürich", canton = "ZH", email = "info@zh.example.ch" });
        using var bern = await client.PostAsJsonAsync(Root, new { name = "Betreibungsamt Bern" });
        var office = (await zurich.ReadJsonAsync()).GetProperty("data");
        var path = $"{Root}/{office.Id()}";
        using var changed = await client.PutAsJsonAsync(path, new { name = "Betreibungsamt Zürich 2", canton = "ZH", city = "Zürich" });
        using var listed = await reader.GetAtAsync(Root);
        using var deleted = await client.DeleteAtAsync(path);
        using var afterDelete = await reader.GetAtAsync(Root);
        using var deletedAgain = await client.DeleteAtAsync(path);
        using var changeMissing = await client.PutAsJsonAsync(path, new { name = "Gone" });

        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
        Assert.Empty((await empty.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Created, zurich.StatusCode);
        Assert.Equal(("Betreibungsamt Zürich 1", "8001", "8008", "ZH", "info@zh.example.ch"), (Text(office, "name"), Text(office, "postal_code_from"), Text(office, "postal_code_to"), Text(office, "canton"), Text(office, "email")));
        Assert.Equal(HttpStatusCode.Created, bern.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(["Betreibungsamt Bern", "Betreibungsamt Zürich 2"], rows.Select(r => Text(r, "name")));
        Assert.Equal(JsonValueKind.Null, rows[0].GetProperty("canton").ValueKind);
        Assert.Equal(JsonValueKind.Null, rows[1].GetProperty("email").ValueKind);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Single((await afterDelete.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, changeMissing.StatusCode);
    }

    [Fact]
    public async Task Office_IsRefused_WhenTheFormIsWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcOfficeRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var invalid = await client.PostAsJsonAsync(Root, new
        {
            name = new string('n', 201),
            postal_code_from = new string('1', 11),
            postal_code_to = new string('1', 11),
            address = new string('a', 256),
            postal_code = new string('1', 11),
            city = new string('c', 121),
            canton = "ZUR",
            email = "not-an-email",
        });
        using var wrongTypes = await client.PostAsJsonAsync(Root, new { name = 5, canton = true });
        using var readerWrites = await reader.PostAsJsonAsync(Root, new { name = "Office" });
        using var memberReads = await member.GetAtAsync(Root);

        (await empty.ReadJsonAsync()).AssertErrors("name");
        (await invalid.ReadJsonAsync()).AssertErrors("name", "postal_code_from", "postal_code_to", "address", "postal_code", "city", "canton", "email");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("name", "canton");
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberReads.StatusCode);
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;
}
