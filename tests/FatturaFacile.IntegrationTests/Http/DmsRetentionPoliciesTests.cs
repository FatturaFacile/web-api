// <copyright file="DmsRetentionPoliciesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The retention policies of the document manager over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsRetentionPoliciesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsTestSupport.Root + "/retention-policies";

    /// <summary>Owners create, change and delete policies; every role reads them by name; a deleted policy is taken off its documents.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Policies_AreManaged()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsRetentionCrud");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var first = await owner.PostAsJsonAsync(Route, new { name = "  Invoices ", document_type = "invoice", retention_months = 120, action = "archive" });
        using var second = await owner.PostAsJsonAsync(Route, new { name = "Drafts", retention_months = 1, action = "delete", is_active = false });
        var invoices = (await first.ReadJsonAsync()).GetProperty("data");
        var id = invoices.GetProperty("id").GetGuid();
        var document = await factory.SeedDocumentAsync(world.Tenant, "Under policy");
        await factory.SetPolicyAsync(document, id);
        using var update = await owner.PutAsJsonAsync($"{Route}/{id}", new { name = "Invoices 10y", document_type = (string?)null, retention_months = 130, action = "delete" });
        var changed = (await update.ReadJsonAsync()).GetProperty("data");
        var listed = (await (await reader.GetAtAsync(Route)).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        using var delete = await owner.DeleteAtAsync($"{Route}/{id}");
        using var again = await owner.DeleteAtAsync($"{Route}/{id}");
        var after = (await (await reader.GetAtAsync(Route)).ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(p => p.GetProperty("name").GetString());

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("Invoices", invoices.GetProperty("name").GetString());
        Assert.Equal("invoice", invoices.GetProperty("document_type").GetString());
        Assert.Equal(120, invoices.GetProperty("retention_months").GetInt32());
        Assert.Equal("archive", invoices.GetProperty("action").GetString());
        Assert.True(invoices.GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.False((await second.ReadJsonAsync()).GetProperty("data").GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        Assert.Equal("Invoices 10y", changed.GetProperty("name").GetString());
        Assert.Equal(JsonValueKind.Null, changed.GetProperty("document_type").ValueKind);
        Assert.Equal(130, changed.GetProperty("retention_months").GetInt32());
        Assert.Equal("delete", changed.GetProperty("action").GetString());
        Assert.True(changed.GetProperty("is_active").GetBoolean());
        Assert.Equal(["Drafts", "Invoices 10y"], listed.Select(p => p.GetProperty("name").GetString()));
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(["Drafts"], after);
        Assert.Null(await factory.PolicyOfAsync(document));
    }

    /// <summary>A policy needs a name, between 1 and 1200 months and a known action; only owners and administrators write.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Write_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsRetentionRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var existing = await factory.SeedPolicyAsync(world.Tenant, "Existing");
        var foreign = await factory.SeedPolicyAsync(world.Foreign, "Foreign");
        var valid = new { name = "Valid", retention_months = 12, action = "archive" };

        var bad = new object[]
        {
            new { retention_months = 12, action = "archive" },
            new { name = new string('n', 191), retention_months = 12, action = "archive" },
            new { name = "A", document_type = new string('t', 101), retention_months = 12, action = "archive" },
            new { name = "A", action = "archive" },
            new { name = "A", retention_months = 0, action = "archive" },
            new { name = "A", retention_months = 1201, action = "archive" },
            new { name = "A", retention_months = "x", action = "archive" },
            new { name = "A", retention_months = 12 },
            new { name = "A", retention_months = 12, action = "shred" },
            new { name = "A", retention_months = 12, action = "archive", is_active = "maybe" },
        };
        var statuses = new List<HttpStatusCode>();
        foreach (var body in bad)
        {
            using var response = await owner.PostAsJsonAsync(Route, body);
            statuses.Add(response.StatusCode);
        }

        using var badUpdate = await owner.PutAsJsonAsync($"{Route}/{existing}", new { name = "A", retention_months = 0, action = "archive" });
        using var missing = await owner.PutAsJsonAsync($"{Route}/{Guid.NewGuid()}", valid);
        using var foreignUpdate = await owner.PutAsJsonAsync($"{Route}/{foreign}", valid);
        using var foreignDelete = await owner.DeleteAtAsync($"{Route}/{foreign}");
        using var memberCreate = await member.PostAsJsonAsync(Route, valid);
        using var memberUpdate = await member.PutAsJsonAsync($"{Route}/{existing}", valid);
        using var memberDelete = await member.DeleteAtAsync($"{Route}/{existing}");
        using var readerCreate = await reader.PostAsJsonAsync(Route, valid);

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.UnprocessableEntity, status));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCreate.StatusCode);
    }
}
