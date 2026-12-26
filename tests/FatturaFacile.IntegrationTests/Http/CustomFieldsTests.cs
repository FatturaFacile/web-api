// <copyright file="CustomFieldsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Custom field definitions, layouts, formulas and references over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CustomFieldsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/custom-fields";

    /// <summary>A definition goes through its whole life; an archived key stays reserved.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Definitions_Lifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("CfLife");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { entity_type = "product", key = "color", label = "Color", type = "select", config = new { options = new[] { new { value = "red" } } }, default_value = "red" };

        using var created = await client.PostAsJsonAsync($"{Root}/definitions", body);
        var field = (await created.ReadJsonAsync()).GetProperty("data");
        var id = field.Id();
        using var second = await client.PostAsJsonAsync($"{Root}/definitions", new { entity_type = "product", key = "size", label = "Size", type = "number" });
        var sizeId = (await second.ReadJsonAsync()).GetProperty("data").Id();
        var updated = await DataAsync(await client.PutJsonAsync($"{Root}/definitions/{id}", new { label = "Colour", tab_key = "main", grid_span = 6, key = "ignored" }));
        var reordered = await DataAsync(await client.PostAsJsonAsync($"{Root}/definitions/reorder", new { entity_type = "product", items = new object[] { new { id = sizeId }, new { id, section_key = "general" } } }));
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/definitions/{id}"));
        using var archived = await client.DeleteAtAsync($"{Root}/definitions/{id}");
        using var archivedAgain = await client.DeleteAtAsync($"{Root}/definitions/{id}");
        using var updateArchived = await client.PutJsonAsync($"{Root}/definitions/{id}", new { label = "x" });
        using var taken = await client.PostAsJsonAsync($"{Root}/definitions", body);
        var live = await DataAsync(await client.GetAtAsync($"{Root}/definitions?entity_type=product"));
        var all = await DataAsync(await client.GetAtAsync($"{Root}/definitions?entity_type=nothing&with_archived=true"));
        var restored = await DataAsync(await client.PostAsJsonAsync($"{Root}/definitions/{id}/restore", new { }));
        using var restoreLive = await client.PostAsJsonAsync($"{Root}/definitions/{id}/restore", new { });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(1, field.GetProperty("position").GetInt32());
        Assert.Equal("Colour", updated.GetProperty("label").GetString());
        Assert.Equal("color", updated.GetProperty("key").GetString());
        Assert.Equal(6, updated.GetProperty("grid_span").GetInt32());
        Assert.Equal(JsonValueKind.Null, reordered.ValueKind);
        Assert.Equal(1, shown.GetProperty("position").GetInt32());
        Assert.Equal("general", shown.GetProperty("section_key").GetString());
        Assert.Equal(HttpStatusCode.OK, archived.StatusCode);
        Assert.Equal("custom_field_definition_not_found", await CodeAsync(archivedAgain, HttpStatusCode.NotFound));
        Assert.Equal(HttpStatusCode.NotFound, updateArchived.StatusCode);
        Assert.True((await taken.ReadJsonAsync()).HasError("key"));
        Assert.Equal(1, live.GetArrayLength());
        Assert.Equal(2, all.GetArrayLength());
        Assert.True(restored.GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound, restoreLive.StatusCode);
    }

    /// <summary>Invalid definitions and reorders answer every field error.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Definitions_Validation()
    {
        var world = await factory.SeedCatalogWorldAsync("CfInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync($"{Root}/definitions", new { });
        using var wrong = await client.PostAsJsonAsync(
            $"{Root}/definitions",
            new { entity_type = "order", key = "Bad Key", label = new string('a', 161), type = "money", config = new[] { 1 }, position = -1, grid_span = 13, is_required = "maybe" });
        using var reserved = await client.PostAsJsonAsync($"{Root}/definitions", new { entity_type = "product", key = "sku", label = "Sku", type = "text" });
        using var badConfig = await client.PostAsJsonAsync($"{Root}/definitions", new { entity_type = "product", key = "pick", label = "Pick", type = "select" });
        using var reorder = await client.PostAsJsonAsync($"{Root}/definitions/reorder", new { entity_type = "product", items = new object[] { new { position = -1 } } });

        var body = await wrong.ReadJsonAsync();
        var missing = await empty.ReadJsonAsync();
        Assert.All(new[] { "entity_type", "key", "label", "type" }, key => Assert.True(missing.HasError(key), key));
        Assert.All(new[] { "entity_type", "key", "label", "type", "config", "position", "grid_span", "is_required" }, key => Assert.True(body.HasError(key), key));
        Assert.True((await reserved.ReadJsonAsync()).HasError("key"));
        Assert.True((await badConfig.ReadJsonAsync()).HasError("config.options"));
        Assert.True((await reorder.ReadJsonAsync()).HasError("items.0.id"));
    }

    /// <summary>The layout is generated, saved and completed with the fields created later; the form serves it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Layouts_AndForms()
    {
        var world = await factory.SeedCatalogWorldAsync("CfLayout");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.PostAsJsonAsync($"{Root}/definitions", new { entity_type = "quote", key = "first", label = "First", type = "text" });
        var generated = await DataAsync(await client.GetAtAsync($"{Root}/layouts/quote"));
        var layout = new { layout = new { tabs = new[] { new { key = "one", label = "One", sections = new[] { new { key = "top", columns = 3, fields = new[] { "first" } } } } } } };

        var saved = await DataAsync(await client.PutJsonAsync($"{Root}/layouts/quote", layout));
        var again = await DataAsync(await client.PutJsonAsync($"{Root}/layouts/quote", layout));
        _ = await client.PostAsJsonAsync($"{Root}/definitions", new { entity_type = "quote", key = "later", label = "Later", type = "boolean" });
        var form = await DataAsync(await client.GetAtAsync($"{Root}/forms/quote"));
        using var unknownField = await client.PutJsonAsync($"{Root}/layouts/quote", new { layout = new { tabs = new[] { new { key = "one", label = "One", sections = new[] { new { key = "top", fields = new[] { "ghost" } } } } } } });
        using var invalid = await client.PutJsonAsync($"{Root}/layouts/quote", new { layout = new { tabs = new[] { new { key = "A", sections = Array.Empty<object>() } } } });
        using var missing = await client.PutJsonAsync($"{Root}/layouts/quote", new { });
        using var unknownEntity = await client.GetAtAsync($"{Root}/forms/order");
        using var unknownLayout = await client.GetAtAsync($"{Root}/layouts/order");

        Assert.Equal("main", generated.GetProperty("layout").GetProperty("tabs")[0].GetProperty("key").GetString());
        Assert.Equal(saved.GetProperty("layout").GetRawText(), again.GetProperty("layout").GetRawText());
        var fields = form.GetProperty("layout").GetProperty("tabs")[0].GetProperty("sections")[0].GetProperty("fields");
        Assert.Equal(["first", "later"], fields.EnumerateArray().Select(f => f.GetString()));
        Assert.Equal(2, form.GetProperty("fields").GetArrayLength());
        Assert.True((await unknownField.ReadJsonAsync()).HasError("layout.tabs"));
        var errors = await invalid.ReadJsonAsync();
        Assert.All(new[] { "layout.tabs.0.key", "layout.tabs.0.label", "layout.tabs.0.sections" }, key => Assert.True(errors.HasError(key), key));
        Assert.True((await missing.ReadJsonAsync()).HasError("layout.tabs"));
        Assert.Equal("custom_field_entity_not_found", await CodeAsync(unknownEntity, HttpStatusCode.NotFound));
        Assert.Equal(HttpStatusCode.NotFound, unknownLayout.StatusCode);
    }

    /// <summary>The dictionary, formula preview and reference search.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dictionary_Formula_References()
    {
        var world = await factory.SeedCatalogWorldAsync("CfTools");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme Custom");
        _ = await factory.AddContactAsync(world.Foreign, "Acme Foreign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var dictionary = await DataAsync(await client.GetAtAsync($"{Root}/dictionary"));
        var result = await DataAsync(await client.PostAsJsonAsync($"{Root}/formula/evaluate", new { entity_type = "product", expression = "sale_price * custom.qty", context = new { sale_price = 2.5, custom = new { qty = 4 } } }));
        using var broken = await client.PostAsJsonAsync($"{Root}/formula/evaluate", new { entity_type = "product", expression = "1 +" });
        var customers = await DataAsync(await client.GetAtAsync($"{Root}/references/customer?q=acme&limit=500"));
        var users = await DataAsync(await client.GetAtAsync($"{Root}/references/user"));
        foreach (var target in new[] { "product", "quote", "invoice", "delivery_note" })
        {
            _ = await DataAsync(await client.GetAtAsync($"{Root}/references/{target}?q=zz"));
        }

        using var unknown = await client.GetAtAsync($"{Root}/references/order");

        Assert.True(dictionary.GetProperty("texts").TryGetProperty("CUSTOM_FIELDS.UI.default_tab", out _));
        Assert.Equal(5, dictionary.GetProperty("catalogs").GetProperty("entities").GetArrayLength());
        Assert.Equal(10, result.GetProperty("result").GetInt32());
        Assert.True((await broken.ReadJsonAsync()).HasError("expression"));
        Assert.Equal(contact.ToString(), Assert.Single(customers.EnumerateArray()).Id());
        Assert.NotEqual(0, users.GetArrayLength());
        Assert.Equal("custom_field_reference_target_not_found", await CodeAsync(unknown, HttpStatusCode.NotFound));
    }

    /// <summary>Readers cannot write and fields of another company are invisible.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Access_AndIsolation()
    {
        var world = await factory.SeedCatalogWorldAsync("CfAccess");
        var other = await factory.SeedCatalogWorldAsync("CfOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var field = await DataAsync(await owner.PostAsJsonAsync($"{Root}/definitions", new { entity_type = "invoice", key = "po", label = "PO", type = "text" }));

        using var read = await reader.GetAtAsync($"{Root}/definitions");
        using var write = await reader.PostAsJsonAsync($"{Root}/definitions", new { entity_type = "invoice", key = "x", label = "X", type = "text" });
        using var foreign = await stranger.GetAtAsync($"{Root}/definitions/{field.Id()}");

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        using (response)
        {
            var body = await response.ReadJsonAsync();
            Assert.True(response.IsSuccessStatusCode, body.GetRawText());
            return body.GetProperty("data");
        }
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode status)
    {
        Assert.Equal(status, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }
}
