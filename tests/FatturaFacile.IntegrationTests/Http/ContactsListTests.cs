// <copyright file="ContactsListTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Crm;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ContactsListTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Contacts = CrmApiExtensions.Contacts;
    private const string Clients = CrmTestSupport.Root + "/clients";
    private const string Suppliers = CrmTestSupport.Root + "/suppliers";

    [Fact]
    public async Task ClientsAndSuppliers_SelectTheirTypes()
    {
        var (client, _) = await SeedAsync();
        using var http = client;

        using var clients = await http.GetAtAsync(Clients + "?sort_by=company_name");
        using var suppliers = await http.GetAtAsync(Suppliers + "?sort_by=company_name");
        var clientBody = await clients.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, clients.StatusCode);
        Assert.Equal(["Alpha", "Beta", "Delta"], clientBody.Names());
        Assert.False(string.IsNullOrWhiteSpace(clientBody.GetProperty("message").GetString()));
        Assert.Equal(["Delta", "Gamma"], (await suppliers.ReadJsonAsync()).Names());
        Assert.Equal(3, clientBody.GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Index_FiltersByTypeCountryAndSearch()
    {
        var (client, _) = await SeedAsync();
        using var http = client;

        using var all = await http.GetAtAsync(Contacts + "?sort_by=company_name");
        using var customers = await http.GetAtAsync(Contacts + "?type=customer&sort_by=company_name");
        using var clientAlias = await http.GetAtAsync(Contacts + "?type=client&sort_by=company_name");
        using var supplier = await http.GetAtAsync(Contacts + "?type=supplier");
        using var lead = await http.GetAtAsync(Contacts + "?type=lead");
        using var country = await http.GetAtAsync(Contacts + "?country=ch&sort_by=company_name");
        using var search = await http.GetAtAsync(Contacts + "?search=GAM");
        using var searchVat = await http.GetAtAsync(Contacts + "?search=che111222");
        using var blank = await http.GetAtAsync(Contacts + "?type=%20&country=%20&search=%20&sort_by=company_name");

        Assert.Equal(["Alpha", "Beta", "Delta", "Epsilon", "Gamma"], (await all.ReadJsonAsync()).Names());
        Assert.Equal(["Alpha", "Beta", "Delta"], (await customers.ReadJsonAsync()).Names());
        Assert.Equal(["Alpha", "Beta", "Delta"], (await clientAlias.ReadJsonAsync()).Names());
        Assert.Equal(["Gamma"], (await supplier.ReadJsonAsync()).Names());
        Assert.Equal(["Epsilon"], (await lead.ReadJsonAsync()).Names());
        Assert.Equal(["Alpha", "Delta"], (await country.ReadJsonAsync()).Names());
        Assert.Equal(["Gamma"], (await search.ReadJsonAsync()).Names());
        Assert.Equal(["Alpha"], (await searchVat.ReadJsonAsync()).Names());
        Assert.Equal(5, (await blank.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Index_SupportsTheGridProtocol()
    {
        var (client, _) = await SeedAsync();
        using var http = client;

        using var descending = await http.GetAtAsync(Contacts + "?sort_by=company_name&sort_dir=desc");
        using var page = await http.GetAtAsync(Contacts + "?sort_by=company_name&per_page=2&page=2");
        using var filter = await http.GetAtAsync(Contacts + "?filter[type][]=supplier&filter[type][]=lead&sort_by=company_name");
        using var like = await http.GetAtAsync(Contacts + "?filter_like[company_name]=LPH");
        using var unknownColumn = await http.GetAtAsync(Contacts + "?filter[nope][]=x&sort_by=nope");
        using var values = await http.GetAtAsync(Contacts + "?grid_values=type");
        using var scoped = await http.GetAtAsync(Contacts + "?grid_values=type&grid_scope=filtered&filter[country][]=CH");
        using var unknownValues = await http.GetAtAsync(Contacts + "?grid_values=nope");
        var pageBody = await page.ReadJsonAsync();
        var meta = pageBody.GetProperty("meta");
        var valuesBody = await values.ReadJsonAsync();

        Assert.Equal(["Gamma", "Epsilon", "Delta", "Beta", "Alpha"], (await descending.ReadJsonAsync()).Names());
        Assert.Equal(["Delta", "Epsilon"], pageBody.Names());
        Assert.Equal(2, meta.GetProperty("current_page").GetInt32());
        Assert.Equal(2, meta.GetProperty("per_page").GetInt32());
        Assert.Equal(5, meta.GetProperty("total").GetInt32());
        Assert.Equal(3, meta.GetProperty("last_page").GetInt32());
        Assert.Equal(["Epsilon", "Gamma"], (await filter.ReadJsonAsync()).Names());
        Assert.Equal(["Alpha"], (await like.ReadJsonAsync()).Names());
        Assert.Equal(5, (await unknownColumn.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("type", valuesBody.GetProperty("meta").GetProperty("column").GetString());
        Assert.Equal(5, valuesBody.GetProperty("data").GetArrayLength());
        var scopedValues = (await scoped.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(v => v.GetProperty("value").GetString()!).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(["both", "customer"], scopedValues);
        Assert.Equal(0, (await unknownValues.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Lists_NeverShowOtherTenants()
    {
        var (client, world) = await SeedAsync();
        using var http = client;
        _ = await factory.AddContactAsync(world.Foreign, "Foreign customer");

        using var clients = await http.GetAtAsync(Clients);
        using var suppliers = await http.GetAtAsync(Suppliers);

        Assert.Equal(3, (await clients.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.DoesNotContain("Foreign customer", (await suppliers.ReadJsonAsync()).Names());
    }

    private async Task<(HttpClient Client, CatalogWorld World)> SeedAsync()
    {
        var world = await factory.SeedCrmWorldAsync("ContactsList");
        _ = await factory.AddContactAsync(world.Tenant, "Alpha", ContactTypes.Customer, "CH", c => c.SetFiscalIdentifiers("CHE-111.222.333", null, null, null));
        _ = await factory.AddContactAsync(world.Tenant, "Beta", ContactTypes.Client, "IT");
        _ = await factory.AddContactAsync(world.Tenant, "Gamma", ContactTypes.Supplier, "DE");
        _ = await factory.AddContactAsync(world.Tenant, "Delta", ContactTypes.Both, "CH");
        _ = await factory.AddContactAsync(world.Tenant, "Epsilon", ContactTypes.Lead, "FR");
        return (await factory.CreateBearerClientAsync(world.OwnerEmail), world);
    }
}
