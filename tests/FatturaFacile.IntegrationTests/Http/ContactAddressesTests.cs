// <copyright file="ContactAddressesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ContactAddressesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Crud_FollowsTheContract()
    {
        var (client, contact, _) = await SeedAsync();
        using var http = client;
        var path = Path(contact);

        using var created = await http.PostAsJsonAsync(path, new
        {
            type = "shipping",
            label = " Warehouse ",
            recipient_name = "Acme logistics",
            street = " Via Roma ",
            house_number = "1a",
            postal_code = "6900",
            city = "Lugano",
            state_canton = "TI",
            country = "ch",
            notes = " Ring twice ",
        });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var id = data.Id();
        using var updated = await http.PutAsJsonAsync($"{path}/{id}", new { city = "Bern", label = (string?)null, notes = (string?)null, country = "de", house_number = (string?)null, state_canton = (string?)null, recipient_name = (string?)null, type = "other" });
        using var untouched = await http.PutAsJsonAsync($"{path}/{id}", new { });
        var updatedData = (await updated.ReadJsonAsync()).GetProperty("data");
        using var list = await http.GetAtAsync(path);
        using var deleted = await http.DeleteAtAsync($"{path}/{id}");
        var deletedBody = await deleted.ReadJsonAsync();
        using var after = await http.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(contact.ToString(), data.GetProperty("contact_id").GetString());
        Assert.Equal("shipping", data.GetProperty("type").GetString());
        Assert.Equal("Warehouse", data.GetProperty("label").GetString());
        Assert.Equal("Via Roma", data.GetProperty("street").GetString());
        Assert.Equal("1a", data.GetProperty("house_number").GetString());
        Assert.Equal("CH", data.GetProperty("country").GetString());
        Assert.Equal("Ring twice", data.GetProperty("notes").GetString());
        Assert.True(data.GetProperty("is_default").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("Bern", updatedData.GetProperty("city").GetString());
        Assert.Equal("DE", updatedData.GetProperty("country").GetString());
        Assert.Equal("other", updatedData.GetProperty("type").GetString());
        Assert.Equal(JsonValueKind.Null, updatedData.GetProperty("label").ValueKind);
        Assert.Equal(JsonValueKind.Null, updatedData.GetProperty("house_number").ValueKind);
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(JsonValueKind.Null, deletedBody.GetProperty("data").ValueKind);
        Assert.Equal(0, (await after.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task DefaultSemantics_FollowTheTypeOfTheAddress()
    {
        var (client, contact, _) = await SeedAsync();
        using var http = client;
        var path = Path(contact);

        var first = await http.CreateAddressAsync(contact, "billing");
        var second = await http.CreateAddressAsync(contact, "billing");
        var shipping = await http.CreateAddressAsync(contact, "shipping");
        var explicitFalse = await http.CreateAddressAsync(contact, "registered", isDefault: false);
        using var afterCreate = await http.GetAtAsync(path);
        var third = await http.CreateAddressAsync(contact, "billing", isDefault: true);
        using var afterThird = await http.GetAtAsync(path);
        using var setDefault = await http.PostAsJsonAsync($"{path}/{second}/default", new { });
        var setDefaultData = (await setDefault.ReadJsonAsync()).GetProperty("data");
        using var afterSet = await http.GetAtAsync(path);
        using var deleted = await http.DeleteAtAsync($"{path}/{second}");
        using var afterDelete = await http.GetAtAsync(path);
        using var deleteNonDefault = await http.DeleteAtAsync($"{path}/{shipping}");
        using var filtered = await http.GetAtAsync(path + "?type=billing");

        Assert.Equal([first], DefaultsOf(await afterCreate.ReadJsonAsync(), "billing"));
        Assert.Equal([shipping], DefaultsOf(await afterCreate.ReadJsonAsync(), "shipping"));
        Assert.Empty(DefaultsOf(await afterCreate.ReadJsonAsync(), "registered"));
        Assert.NotEqual(first, second);
        Assert.NotEqual(explicitFalse, shipping);
        Assert.Equal([third], DefaultsOf(await afterThird.ReadJsonAsync(), "billing"));
        Assert.Equal(HttpStatusCode.OK, setDefault.StatusCode);
        Assert.True(setDefaultData.GetProperty("is_default").GetBoolean());
        Assert.Equal([second], DefaultsOf(await afterSet.ReadJsonAsync(), "billing"));
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        var promoted = DefaultsOf(await afterDelete.ReadJsonAsync(), "billing");
        Assert.Single(promoted);
        Assert.NotEqual(second, promoted[0]);
        Assert.Equal(HttpStatusCode.OK, deleteNonDefault.StatusCode);
        var filteredRows = (await filtered.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, filteredRows.GetArrayLength());
        Assert.True(filteredRows[0].GetProperty("is_default").GetBoolean());
    }

    [Fact]
    public async Task InvalidPayloads_AreValidationProblems()
    {
        var (client, contact, _) = await SeedAsync();
        using var http = client;
        var path = Path(contact);
        var id = await http.CreateAddressAsync(contact);

        using var missing = await http.PostAsJsonAsync(path, new { });
        using var rules = await http.PostAsJsonAsync(path, new
        {
            type = "castle",
            label = new string('l', 101),
            recipient_name = new string('r', 256),
            street = new string('s', 256),
            house_number = new string('1', 21),
            postal_code = new string('9', 21),
            city = new string('c', 256),
            state_canton = new string('x', 51),
            country = "CHE",
        });
        using var types = await http.PostAsJsonAsync(path, new { type = 1, street = 2, is_default = "maybe", country = "C" });
        using var update = await http.PutAsJsonAsync($"{path}/{id}", new { type = (string?)null, street = (string?)null, postal_code = (string?)null, city = (string?)null, country = (string?)null });

        var missingBody = await missing.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        foreach (var field in new[] { "type", "street", "postal_code", "city", "country" })
        {
            Assert.True(missingBody.HasError(field), field);
        }

        var ruleBody = await rules.ReadJsonAsync();
        foreach (var field in new[] { "type", "label", "recipient_name", "street", "house_number", "postal_code", "city", "state_canton", "country" })
        {
            Assert.True(ruleBody.HasError(field), field);
        }

        var typeBody = await types.ReadJsonAsync();
        foreach (var field in new[] { "type", "street", "is_default", "country" })
        {
            Assert.True(typeBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, update.StatusCode);
        var updateBody = await update.ReadJsonAsync();
        foreach (var field in new[] { "type", "street", "postal_code", "city", "country" })
        {
            Assert.True(updateBody.HasError(field), field);
        }
    }

    [Fact]
    public async Task UnknownForeignAndMisplacedIds_AreNotFound()
    {
        var (client, contact, world) = await SeedAsync();
        using var http = client;
        var other = await factory.AddContactAsync(world.Tenant, "Other contact");
        var foreign = await factory.AddContactAsync(world.Foreign, "Foreign contact");
        var foreignAddress = await ForeignAddressAsync(foreign, world.Foreign);
        var otherAddress = await http.CreateAddressAsync(other);
        var valid = new { type = "billing", street = "S", postal_code = "1", city = "C", country = "CH" };

        foreach (var contactId in new[] { Guid.CreateVersion7(), foreign })
        {
            var path = Path(contactId);
            using var list = await http.GetAtAsync(path);
            using var store = await http.PostAsJsonAsync(path, valid);
            using var update = await http.PutAsJsonAsync($"{path}/{Guid.CreateVersion7()}", new { });
            using var delete = await http.DeleteAtAsync($"{path}/{Guid.CreateVersion7()}");
            using var setDefault = await http.PostAsJsonAsync($"{path}/{Guid.CreateVersion7()}/default", new { });

            foreach (var response in new[] { list, store, update, delete, setDefault })
            {
                Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            }
        }

        foreach (var addressId in new[] { Guid.CreateVersion7().ToString(), otherAddress, foreignAddress })
        {
            var path = Path(contact);
            using var update = await http.PutAsJsonAsync($"{path}/{addressId}", new { city = "X" });
            using var delete = await http.DeleteAtAsync($"{path}/{addressId}");
            using var setDefault = await http.PostAsJsonAsync($"{path}/{addressId}/default", new { });

            Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, setDefault.StatusCode);
        }
    }

    private static string Path(Guid contact) => $"{CrmApiExtensions.Contacts}/{contact}/addresses";

    private static string[] DefaultsOf(JsonElement body, string type)
    {
        var rows = body.GetProperty("data").EnumerateArray()
            .Where(a => string.Equals(a.GetProperty("type").GetString(), type, StringComparison.Ordinal) && a.GetProperty("is_default").GetBoolean())
            .Select(a => a.Id());
        return [.. rows];
    }

    private async Task<string> ForeignAddressAsync(Guid contact, Guid tenant)
    {
        return await factory.InGlobalScopeAsync(async ctx =>
        {
            var address = new ContactAddress(contact, "Via", "1", "City", "CH");
            address.AssignTenant(tenant);
            ctx.ContactAddresses.Add(address);
            await ctx.SaveChangesAsync();
            return address.Id.ToString();
        });
    }

    private async Task<(HttpClient Client, Guid Contact, CatalogWorld World)> SeedAsync()
    {
        var world = await factory.SeedCrmWorldAsync("Addresses");
        var contact = await factory.AddContactAsync(world.Tenant, "Address owner");
        return (await factory.CreateBearerClientAsync(world.OwnerEmail), contact, world);
    }
}
