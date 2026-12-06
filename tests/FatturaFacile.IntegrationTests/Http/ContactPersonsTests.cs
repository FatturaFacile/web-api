// <copyright file="ContactPersonsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ContactPersonsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Crud_FollowsTheContract()
    {
        var (client, contact, _) = await SeedAsync();
        using var http = client;
        var path = Path(contact);

        using var created = await http.PostAsJsonAsync(path, new
        {
            first_name = " Mario ",
            last_name = " Rossi ",
            job_title = "CFO",
            role = "accounting",
            email = "mario@acme.test",
            phone = "+41 91 1",
            mobile = "+41 79 1",
            language = "it",
            is_primary = true,
            notes = " VIP ",
        });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var id = data.Id();
        using var updated = await http.PutAsJsonAsync($"{path}/{id}", new
        {
            last_name = "Bianchi",
            first_name = (string?)null,
            role = "legal",
            email = (string?)null,
            notes = (string?)null,
            job_title = (string?)null,
            phone = "1",
            mobile = "2",
            language = "de",
            is_primary = false,
        });
        var updatedData = (await updated.ReadJsonAsync()).GetProperty("data");
        using var untouched = await http.PutAsJsonAsync($"{path}/{id}", new { });
        using var list = await http.GetAtAsync(path);
        using var deleted = await http.DeleteAtAsync($"{path}/{id}");
        var deletedBody = await deleted.ReadJsonAsync();
        using var after = await http.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(contact.ToString(), data.GetProperty("contact_id").GetString());
        Assert.Equal("Mario", data.GetProperty("first_name").GetString());
        Assert.Equal("Rossi", data.GetProperty("last_name").GetString());
        Assert.Equal("accounting", data.GetProperty("role").GetString());
        Assert.True(data.GetProperty("is_primary").GetBoolean());
        Assert.Equal("VIP", data.GetProperty("notes").GetString());
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("Bianchi", updatedData.GetProperty("last_name").GetString());
        Assert.Equal("legal", updatedData.GetProperty("role").GetString());
        Assert.Equal(JsonValueKind.Null, updatedData.GetProperty("first_name").ValueKind);
        Assert.Equal(JsonValueKind.Null, updatedData.GetProperty("email").ValueKind);
        Assert.False(updatedData.GetProperty("is_primary").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(JsonValueKind.Null, deletedBody.GetProperty("data").ValueKind);
        Assert.Equal(0, (await after.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Create_WithOnlyTheLastName_UsesTheDefaults()
    {
        var (client, contact, _) = await SeedAsync();
        using var http = client;

        var person = await http.CreateAsync(Path(contact), new { last_name = "Verdi" });

        Assert.Equal("other", person.GetProperty("role").GetString());
        Assert.False(person.GetProperty("is_primary").GetBoolean());
    }

    [Fact]
    public async Task PrimarySemantics_KeepAtMostOnePrimaryPerContact()
    {
        var (client, contact, _) = await SeedAsync();
        using var http = client;
        var path = Path(contact);

        var first = await http.CreatePersonAsync(contact, "Aaa", isPrimary: true);
        var second = await http.CreatePersonAsync(contact, "Bbb", isPrimary: true);
        using var afterSecond = await http.GetAtAsync(path);
        using var promote = await http.PutAsJsonAsync($"{path}/{first}", new { is_primary = true });
        using var afterPromote = await http.GetAtAsync(path);
        using var deletePrimary = await http.DeleteAtAsync($"{path}/{first}");
        using var afterDelete = await http.GetAtAsync(path);
        using var role = await http.GetAtAsync(path + "?role=other");
        using var noRole = await http.GetAtAsync(path + "?role=sales");

        Assert.Equal([second], PrimariesOf(await afterSecond.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.OK, promote.StatusCode);
        Assert.Equal([first], PrimariesOf(await afterPromote.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.OK, deletePrimary.StatusCode);
        Assert.Equal([second], PrimariesOf(await afterDelete.ReadJsonAsync()));
        Assert.Equal(1, (await role.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await noRole.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task InvalidPayloads_AreValidationProblems()
    {
        var (client, contact, _) = await SeedAsync();
        using var http = client;
        var path = Path(contact);
        var id = await http.CreatePersonAsync(contact, "Rossi");

        using var missing = await http.PostAsJsonAsync(path, new { });
        using var rules = await http.PostAsJsonAsync(path, new
        {
            first_name = new string('f', 101),
            last_name = new string('l', 101),
            job_title = new string('j', 101),
            role = "king",
            email = "nope",
            phone = new string('1', 51),
            mobile = new string('2', 51),
            language = "toolong",
        });
        using var types = await http.PostAsJsonAsync(path, new { last_name = 5, is_primary = "maybe", email = 1 });
        using var update = await http.PutAsJsonAsync($"{path}/{id}", new { last_name = (string?)null });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("last_name"));
        var ruleBody = await rules.ReadJsonAsync();
        foreach (var field in new[] { "first_name", "last_name", "job_title", "role", "email", "phone", "mobile", "language" })
        {
            Assert.True(ruleBody.HasError(field), field);
        }

        var typeBody = await types.ReadJsonAsync();
        foreach (var field in new[] { "last_name", "is_primary", "email" })
        {
            Assert.True(typeBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, update.StatusCode);
        Assert.True((await update.ReadJsonAsync()).HasError("last_name"));
    }

    [Fact]
    public async Task UnknownForeignAndMisplacedIds_AreNotFound()
    {
        var (client, contact, world) = await SeedAsync();
        using var http = client;
        var other = await factory.AddContactAsync(world.Tenant, "Other contact");
        var foreign = await factory.AddContactAsync(world.Foreign, "Foreign contact");
        var otherPerson = await http.CreatePersonAsync(other, "Other");
        var foreignPerson = await factory.InGlobalScopeAsync(async ctx =>
        {
            var person = new ContactPerson(foreign, "Foreign");
            person.AssignTenant(world.Foreign);
            ctx.ContactPersons.Add(person);
            await ctx.SaveChangesAsync();
            return person.Id.ToString();
        });

        foreach (var contactId in new[] { Guid.CreateVersion7(), foreign })
        {
            var path = Path(contactId);
            using var list = await http.GetAtAsync(path);
            using var store = await http.PostAsJsonAsync(path, new { last_name = "X" });
            using var update = await http.PutAsJsonAsync($"{path}/{Guid.CreateVersion7()}", new { });
            using var delete = await http.DeleteAtAsync($"{path}/{Guid.CreateVersion7()}");

            foreach (var response in new[] { list, store, update, delete })
            {
                Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            }
        }

        foreach (var personId in new[] { Guid.CreateVersion7().ToString(), otherPerson, foreignPerson })
        {
            using var update = await http.PutAsJsonAsync($"{Path(contact)}/{personId}", new { last_name = "X" });
            using var delete = await http.DeleteAtAsync($"{Path(contact)}/{personId}");

            Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        }
    }

    private static string Path(Guid contact) => $"{CrmApiExtensions.Contacts}/{contact}/persons";

    private static string[] PrimariesOf(JsonElement body) =>
        [.. body.GetProperty("data").EnumerateArray().Where(p => p.GetProperty("is_primary").GetBoolean()).Select(p => p.Id())];

    private async Task<(HttpClient Client, Guid Contact, CatalogWorld World)> SeedAsync()
    {
        var world = await factory.SeedCrmWorldAsync("Persons");
        var contact = await factory.AddContactAsync(world.Tenant, "Person owner");
        return (await factory.CreateBearerClientAsync(world.OwnerEmail), contact, world);
    }
}
