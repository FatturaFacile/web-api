// <copyright file="DmsApprovalTemplatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The approval templates of the document manager over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DmsApprovalTemplatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DmsTestSupport.Root + "/approval-templates";

    /// <summary>A template is created with ordered steps, listed by name and filtered to the active ones.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_CreatesTemplates_AndIndexListsThem()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsTemplatesStore");
        var memberId = await factory.TravelUserIdAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var steps = new object[]
        {
            new { name = "Manager", approver_type = "user", approver_user_id = memberId, approver_role = "ignored" },
            new { name = "Finance", approver_type = "role", approver_role = "accountant", approver_user_id = memberId },
        };

        using var created = await owner.PostAsJsonAsync(Route, new { name = "  Invoices  ", document_type = "invoice", steps });
        using var inactive = await owner.PostAsJsonAsync(Route, new { name = "Archive", is_active = false, steps = new[] { new { name = "Boss", approver_type = "role", approver_role = "admin" } } });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var all = (await (await member.GetAsync(Route)).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        var active = (await (await member.GetAsync(Route + "?active=1")).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        var asText = (await (await member.GetAsync(Route + "?active=true")).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.Created, inactive.StatusCode);
        Assert.Equal("Invoices", data.GetProperty("name").GetString());
        Assert.Equal("invoice", data.GetProperty("document_type").GetString());
        Assert.True(data.GetProperty("is_active").GetBoolean());
        var stored = data.GetProperty("steps").EnumerateArray().ToArray();
        Assert.Equal([1, 2], stored.Select(s => s.GetProperty("position").GetInt32()));
        Assert.Equal(memberId, stored[0].GetProperty("approver_user_id").GetGuid());
        Assert.Equal(JsonValueKind.Null, stored[0].GetProperty("approver_role").ValueKind);
        Assert.Equal("accountant", stored[1].GetProperty("approver_role").GetString());
        Assert.Equal(JsonValueKind.Null, stored[1].GetProperty("approver_user_id").ValueKind);
        Assert.Equal(["Archive", "Invoices"], all.Select(t => t.GetProperty("name").GetString()));
        Assert.Equal(["Invoices"], active.Select(t => t.GetProperty("name").GetString()));
        Assert.Single(asText);
        Assert.Single(all[0].GetProperty("steps").EnumerateArray());
    }

    /// <summary>Only owners and administrators write templates; every member reads them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Writes_AreRefused_ToOthers()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsTemplatesDenied");
        var template = await factory.SeedTemplateAsync(world.Tenant, "Route", true, (DmsApproverTypes.Role, null, "admin"));
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var body = new { name = "X", steps = new[] { new { name = "S", approver_type = "role", approver_role = "admin" } } };

        using var store = await member.PostAsJsonAsync(Route, body);
        using var update = await member.PutAsJsonAsync($"{Route}/{template}", new { name = "Y" });
        using var delete = await member.DeleteAsync($"{Route}/{template}");
        using var readerStore = await reader.PostAsJsonAsync(Route, body);
        using var readerList = await reader.GetAsync(Route);
        using var unauthorized = await anonymous.GetAsync(Route);

        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(1, await factory.StepCountAsync(template));
    }

    /// <summary>The fields of a template are checked, and so are the approvers of its steps.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_ChecksTheFieldsAndTheApprovers()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsTemplatesInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var elevenSteps = Enumerable.Range(0, 11).Select(i => new { name = string.Create(CultureInfo.InvariantCulture, $"S{i}"), approver_type = "role", approver_role = "admin" }).ToArray();

        using var empty = await owner.PostAsJsonAsync(Route, new { });
        using var noSteps = await owner.PostAsJsonAsync(Route, new { name = "N", steps = Array.Empty<object>() });
        using var tooMany = await owner.PostAsJsonAsync(Route, new { name = "N", steps = elevenSteps });
        using var tooLong = await owner.PostAsJsonAsync(Route, new { name = new string('n', 161), document_type = new string('t', 61), steps = new[] { new { name = "S", approver_type = "role", approver_role = "admin" } } });
        using var badSteps = await owner.PostAsJsonAsync(Route, new
        {
            name = "N",
            steps = new object[]
            {
                new { approver_type = "user" },
                new { name = new string('s', 161), approver_type = "robot" },
                new { name = "C", approver_type = "user", approver_user_id = Guid.Empty },
                new { name = "D", approver_type = "role" },
                new { name = "E", approver_type = "role", approver_role = new string('r', 61) },
                new { name = "F" },
            },
        });
        using var stranger = await owner.PostAsJsonAsync(Route, new { name = "N", steps = new[] { new { name = "S", approver_type = "user", approver_user_id = Guid.NewGuid() } } });
        using var weakRole = await owner.PostAsJsonAsync(Route, new { name = "N", steps = new[] { new { name = "S", approver_type = "role", approver_role = "accountant_readonly" } } });
        using var wrongTypes = await owner.PostAsJsonAsync(Route, new { name = 5, steps = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var emptyBody = await empty.ReadJsonAsync();
        Assert.True(emptyBody.HasError("name"));
        Assert.True(emptyBody.HasError("steps"));
        Assert.True((await noSteps.ReadJsonAsync()).HasError("steps"));
        Assert.True((await tooMany.ReadJsonAsync()).HasError("steps"));
        var longBody = await tooLong.ReadJsonAsync();
        Assert.True(longBody.HasError("name"));
        Assert.True(longBody.HasError("document_type"));
        var stepBody = await badSteps.ReadJsonAsync();
        Assert.True(stepBody.HasError("steps.0.name"));
        Assert.True(stepBody.HasError("steps.0.approver_user_id"));
        Assert.True(stepBody.HasError("steps.1.name"));
        Assert.True(stepBody.HasError("steps.1.approver_type"));
        Assert.True(stepBody.HasError("steps.2.approver_user_id"));
        Assert.True(stepBody.HasError("steps.3.approver_role"));
        Assert.True(stepBody.HasError("steps.4.approver_role"));
        Assert.True(stepBody.HasError("steps.5.approver_type"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.True((await stranger.ReadJsonAsync()).HasError("steps.0.approver_user_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, weakRole.StatusCode);
        Assert.True((await weakRole.ReadJsonAsync()).HasError("steps.0.approver_role"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.True((await wrongTypes.ReadJsonAsync()).HasError("name"));
        Assert.True((await wrongTypes.ReadJsonAsync()).HasError("steps"));
    }

    /// <summary>An update changes only the fields that were sent; steps replace the route.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Update_ChangesTheSentFields_AndReplacesTheRoute()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsTemplatesUpdate");
        var template = await factory.SeedTemplateAsync(world.Tenant, "Old", true, (DmsApproverTypes.Role, null, "admin"), (DmsApproverTypes.Role, null, "owner"));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var rename = await owner.PutAsJsonAsync($"{Route}/{template}", new { name = "  New  ", document_type = "contract" });
        using var clear = await owner.PutAsJsonAsync($"{Route}/{template}", new { document_type = (string?)null, is_active = false });
        using var replace = await owner.PutAsJsonAsync($"{Route}/{template}", new { steps = new[] { new { name = "Only", approver_type = "role", approver_role = "hr" } } });
        using var untouched = await owner.PutAsJsonAsync($"{Route}/{template}", new { });
        var renamed = (await rename.ReadJsonAsync()).GetProperty("data");
        var cleared = (await clear.ReadJsonAsync()).GetProperty("data");
        var replaced = (await replace.ReadJsonAsync()).GetProperty("data");

        Assert.Equal("New", renamed.GetProperty("name").GetString());
        Assert.Equal("contract", renamed.GetProperty("document_type").GetString());
        Assert.Equal(2, renamed.GetProperty("steps").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, cleared.GetProperty("document_type").ValueKind);
        Assert.False(cleared.GetProperty("is_active").GetBoolean());
        Assert.Equal("New", cleared.GetProperty("name").GetString());
        Assert.Equal("hr", Assert.Single(replaced.GetProperty("steps").EnumerateArray()).GetProperty("approver_role").GetString());
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        Assert.Equal(1, await factory.StepCountAsync(template));
    }

    /// <summary>An update checks its fields, and refuses an unknown template.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Update_ChecksTheFields_AndTheTemplate()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsTemplatesUpdateInvalid");
        var template = await factory.SeedTemplateAsync(world.Tenant, "Route", true, (DmsApproverTypes.Role, null, "admin"));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var blank = await owner.PutAsJsonAsync($"{Route}/{template}", new { name = "  " });
        using var noSteps = await owner.PutAsJsonAsync($"{Route}/{template}", new { steps = Array.Empty<object>() });
        using var weak = await owner.PutAsJsonAsync($"{Route}/{template}", new { steps = new[] { new { name = "S", approver_type = "role", approver_role = "accountant_readonly" } } });
        using var missing = await owner.PutAsJsonAsync($"{Route}/{Guid.NewGuid()}", new { name = "Z" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, blank.StatusCode);
        Assert.True((await blank.ReadJsonAsync()).HasError("name"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noSteps.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, weak.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(1, await factory.StepCountAsync(template));
    }

    /// <summary>A pending request freezes the route and the template, but not its name.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PendingRequests_FreezeTheRoute()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsTemplatesPending");
        var template = await factory.SeedTemplateAsync(world.Tenant, "Busy", true, (DmsApproverTypes.Role, null, "admin"));
        var document = await factory.SeedDocumentAsync(world.Tenant, "Contract");
        _ = await factory.SeedRequestAsync(world.Tenant, document, template, world.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var steps = await owner.PutAsJsonAsync($"{Route}/{template}", new { steps = new[] { new { name = "S", approver_type = "role", approver_role = "hr" } } });
        using var rename = await owner.PutAsJsonAsync($"{Route}/{template}", new { name = "Renamed" });
        using var delete = await owner.DeleteAsync($"{Route}/{template}");

        Assert.Equal(HttpStatusCode.Conflict, steps.StatusCode);
        Assert.Equal(HttpStatusCode.OK, rename.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, delete.StatusCode);
        Assert.Equal(1, await factory.StepCountAsync(template));
    }

    /// <summary>A template with no pending request is deleted with its steps; finished requests keep its name.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Destroy_DeletesTheTemplate_AndKeepsFinishedRequests()
    {
        var world = await factory.SeedPurchasesWorldAsync("DmsTemplatesDestroy");
        var template = await factory.SeedTemplateAsync(world.Tenant, "Done", true, (DmsApproverTypes.Role, null, "admin"));
        var document = await factory.SeedDocumentAsync(world.Tenant, "Contract");
        var finished = await factory.SeedRequestAsync(world.Tenant, document, template, world.Owner, status: DmsApprovalStatuses.Approved);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var delete = await owner.DeleteAsync($"{Route}/{template}");
        using var again = await owner.DeleteAsync($"{Route}/{template}");
        var show = await (await owner.GetAsync($"{DmsTestSupport.Root}/approval-requests/{finished}")).ReadJsonAsync();
        var list = (await (await owner.GetAsync(Route)).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Empty(list);
        Assert.Equal(0, await factory.StepCountAsync(template));
        Assert.Equal("Seeded route", show.GetProperty("data").GetProperty("template_name").GetString());
        Assert.Equal(JsonValueKind.Null, show.GetProperty("data").GetProperty("current_step_detail").ValueKind);
    }
}
