// <copyright file="ContactInsightsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ContactInsightsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Hierarchy_ReturnsTheAncestorsRootFirstAndTheOrderedTree()
    {
        var (client, world) = await SeedAsync();
        using var http = client;
        var root = await factory.AddContactAsync(world.Tenant, "Root");
        var middle = await factory.AddContactAsync(world.Tenant, "Middle", configure: c => c.SetParent(root, "subsidiary"));
        var leafB = await factory.AddContactAsync(world.Tenant, "Leaf B", configure: c => c.SetParent(middle, "branch"));
        var leafA = await factory.AddContactAsync(world.Tenant, "Leaf A", configure: c => c.SetParent(middle, null));

        using var response = await http.GetAtAsync(Insight(middle, "hierarchy"));
        using var leaf = await http.GetAtAsync(Insight(leafA, "hierarchy"));
        var data = await response.DataAsync();
        var leafData = await leaf.DataAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var ancestors = data.GetProperty("ancestors");
        Assert.Equal(1, ancestors.GetArrayLength());
        Assert.Equal(root.ToString(), ancestors[0].Id());
        var tree = data.GetProperty("tree");
        Assert.Equal(middle.ToString(), tree.Id());
        Assert.Equal("subsidiary", tree.Text("hierarchy_type"));
        Assert.Equal(root.ToString(), tree.GetProperty("parent_id").GetString());
        var children = tree.GetProperty("children");
        Assert.Equal([leafA.ToString(), leafB.ToString()], [.. children.EnumerateArray().Select(c => c.Id())]);
        Assert.Equal("branch", children[1].Text("hierarchy_type"));
        Assert.Equal(0, children[0].GetProperty("children").GetArrayLength());
        Assert.Equal([root.ToString(), middle.ToString()], [.. leafData.GetProperty("ancestors").EnumerateArray().Select(a => a.Id())]);
    }

    [Fact]
    public async Task Overview_CountsTheRelatedRowsAndTheGroup()
    {
        var (client, world) = await SeedAsync();
        using var http = client;
        var parent = await factory.AddContactAsync(world.Tenant, "Parent");
        var child = await factory.AddContactAsync(world.Tenant, "Child", configure: c => c.SetParent(parent, "branch"));
        _ = await factory.AddContactAsync(world.Tenant, "Other child", configure: c => c.SetParent(parent, null));
        _ = await http.CreateAddressAsync(parent);
        _ = await http.CreateAddressAsync(parent, "shipping");
        _ = await http.CreatePersonAsync(parent, "Rossi");

        using var single = await http.GetAtAsync(Insight(parent, "overview"));
        using var group = await http.GetAtAsync(Insight(parent, "overview?group=1"));
        using var notGroup = await http.GetAtAsync(Insight(parent, "overview?group=0"));
        using var childOverview = await http.GetAtAsync(Insight(child, "overview"));
        var data = await single.DataAsync();
        var groupData = await group.DataAsync();

        Assert.Equal(HttpStatusCode.OK, single.StatusCode);
        Assert.Equal(parent.ToString(), data.GetProperty("contact").Id());
        Assert.False(data.GetProperty("includes_group").GetBoolean());
        Assert.Equal(2, data.GetProperty("addresses_count").GetInt32());
        Assert.Equal(1, data.GetProperty("persons_count").GetInt32());
        Assert.Equal(2, data.GetProperty("children_count").GetInt32());
        Assert.Equal(0, data.GetProperty("financials").GetProperty("invoices_count").GetInt32());
        Assert.Equal("0.00", data.GetProperty("financials").GetProperty("total_invoiced").ToString());
        Assert.True(groupData.GetProperty("includes_group").GetBoolean());
        Assert.False((await notGroup.DataAsync()).GetProperty("includes_group").GetBoolean());
        Assert.Equal(0, (await childOverview.DataAsync()).GetProperty("children_count").GetInt32());
    }

    [Fact]
    public async Task Statement_UsesTheRequestedDateOrToday()
    {
        var (client, world) = await SeedAsync();
        using var http = client;
        var contact = await factory.AddContactAsync(world.Tenant, "Statement", configure: c => c.SetChannels("billing@acme.test", null));

        using var today = await http.GetAtAsync(Insight(contact, "statement"));
        using var past = await http.GetAtAsync(Insight(contact, "statement?as_of=2025-03-31"));
        var todayData = await today.DataAsync();
        var pastData = await past.DataAsync();

        Assert.Equal(HttpStatusCode.OK, today.StatusCode);
        Assert.Equal(contact.ToString(), todayData.GetProperty("contact").Id());
        Assert.Equal("billing@acme.test", todayData.Text("email"));
        Assert.Equal(0, todayData.GetProperty("lines").GetArrayLength());
        Assert.Equal(0m, todayData.GetProperty("total_due").AsDecimal());
        Assert.StartsWith(DateTime.UtcNow.Year.ToString(System.Globalization.CultureInfo.InvariantCulture), todayData.Text("as_of"), StringComparison.Ordinal);
        Assert.StartsWith("2025-03-31", pastData.Text("as_of"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Statement_InvalidQuery_IsAValidationProblem()
    {
        var (client, world) = await SeedAsync();
        using var http = client;
        var contact = await factory.AddContactAsync(world.Tenant, "Statement");

        using var date = await http.GetAtAsync(Insight(contact, "statement?as_of=not-a-date"));
        using var to = await http.GetAtAsync(Insight(contact, "statement?to=nope"));
        using var longTo = await http.GetAtAsync(Insight(contact, "statement?to=" + new string('a', 250) + "@acme.test"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, date.StatusCode);
        Assert.True((await date.ReadJsonAsync()).HasError("as_of"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, to.StatusCode);
        Assert.True((await to.ReadJsonAsync()).HasError("to"));
        Assert.True((await longTo.ReadJsonAsync()).HasError("to"));
    }

    [Fact]
    public async Task Statistics_ReturnsEmptyTotals()
    {
        var (client, world) = await SeedAsync();
        using var http = client;
        var contact = await factory.AddContactAsync(world.Tenant, "Stats");

        using var response = await http.GetAtAsync(Insight(contact, "statistics"));
        var data = await response.DataAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(contact.ToString(), data.GetProperty("contact_id").GetString());
        Assert.Equal(JsonValueKind.Object, data.GetProperty("totals").ValueKind);
    }

    [Fact]
    public async Task StatementEmail_WithTheDefaultMailer_IsUnavailable()
    {
        var (client, world) = await SeedAsync();
        using var http = client;
        var contact = await factory.AddContactAsync(world.Tenant, "Mail", configure: c => c.SetChannels("billing@acme.test", null));

        using var response = await http.PostAsJsonAsync(Insight(contact, "statement/email"), new { as_of = "2025-01-31" });

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("statement_mail_unavailable", (await response.ReadJsonAsync()).Code());
    }

    [Fact]
    public async Task StatementEmail_InvalidPayloads_AreValidationProblems()
    {
        var (client, world) = await SeedAsync();
        using var http = client;
        var noEmail = await factory.AddContactAsync(world.Tenant, "No mail");

        using var missingRecipient = await http.PostAsJsonAsync(Insight(noEmail, "statement/email"), new { });
        using var badTo = await http.PostAsJsonAsync(Insight(noEmail, "statement/email"), new { to = "nope" });
        using var types = await http.PostAsJsonAsync(Insight(noEmail, "statement/email"), new { to = 5, as_of = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingRecipient.StatusCode);
        Assert.True((await missingRecipient.ReadJsonAsync()).HasError("to"));
        Assert.True((await badTo.ReadJsonAsync()).HasError("to"));
        var typeBody = await types.ReadJsonAsync();
        Assert.True(typeBody.HasError("to"));
        Assert.True(typeBody.HasError("as_of"));
    }

    [Fact]
    public async Task EveryInsightRoute_Returns404ForUnknownAndForeignContacts()
    {
        var (client, world) = await SeedAsync();
        using var http = client;
        var foreign = await factory.AddContactAsync(world.Foreign, "Foreign", configure: c => c.SetChannels("x@acme.test", null));

        foreach (var contact in new[] { Guid.CreateVersion7(), foreign })
        {
            foreach (var route in new[] { "hierarchy", "overview", "statement", "statistics" })
            {
                using var response = await http.GetAtAsync(Insight(contact, route));
                Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            }

            using var email = await http.PostAsJsonAsync(Insight(contact, "statement/email"), new { to = "a@b.test" });
            Assert.Equal(HttpStatusCode.NotFound, email.StatusCode);
        }
    }

    private static string Insight(Guid contact, string route) => $"{CrmApiExtensions.Contacts}/{contact}/{route}";

    private async Task<(HttpClient Client, CatalogWorld World)> SeedAsync()
    {
        var world = await factory.SeedCrmWorldAsync("Insights");
        return (await factory.CreateBearerClientAsync(world.OwnerEmail), world);
    }
}
