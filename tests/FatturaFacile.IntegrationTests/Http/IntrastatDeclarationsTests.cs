// <copyright file="IntrastatDeclarationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The INTRASTAT declarations, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class IntrastatDeclarationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Declarations = IntrastatTestSupport.Declarations;

    /// <summary>A declaration is created, shown, changed, listed and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Declaration_IsCreatedShownChangedListedAndDeleted()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatCrud");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostJsonAsync(Declarations, new
        {
            flow = "purchases",
            year = 2026,
            periodicity = "T",
            period = 2,
            reference_number = 7,
            content_code = 1,
            special_case_code = 2,
            obligated_vat_number = "12345678901",
            delegate_vat_number = "10987654321",
            includes_statistical_data = true,
            has_annual_flows_above_20_million = true,
            notes = "First declaration",
        });
        var declaration = await created.IntrastatDataAsync(HttpStatusCode.Created);
        var id = declaration.Id();

        Assert.Equal("INTRA-2", declaration.GetProperty("model").GetString());
        Assert.Equal("purchases", declaration.GetProperty("flow").GetString());
        Assert.Equal("draft", declaration.GetProperty("status").GetString());
        Assert.Equal(7, declaration.GetProperty("reference_number").GetInt32());
        Assert.Equal(1, declaration.GetProperty("content_code").GetInt32());
        Assert.Equal(2, declaration.GetProperty("special_case_code").GetInt32());
        Assert.True(declaration.GetProperty("includes_statistical_data").GetBoolean());
        Assert.True(declaration.GetProperty("has_annual_flows_above_20_million").GetBoolean());
        Assert.Equal(JsonValueKind.Null, declaration.GetProperty("generation_report").ValueKind);
        Assert.Equal(4, declaration.GetProperty("sections").GetArrayLength());
        Assert.Equal(0, declaration.GetProperty("lines").GetArrayLength());

        using var changed = await client.PutJsonAsync($"{Declarations}/{id}", new { period = 1, notes = (string?)null, includes_statistical_data = false, delegate_vat_number = (string?)null });
        using var shown = await client.GetAtAsync($"{Declarations}/{id}");
        using var listed = await client.GetAtAsync(Declarations);
        using var deleted = await client.DeleteAtAsync($"{Declarations}/{id}");
        using var gone = await client.GetAtAsync($"{Declarations}/{id}");
        using var deletedAgain = await client.DeleteAtAsync($"{Declarations}/{id}");

        var updated = await changed.IntrastatDataAsync();
        Assert.Equal(1, updated.GetProperty("period").GetInt32());
        Assert.Equal(JsonValueKind.Null, updated.GetProperty("notes").ValueKind);
        Assert.Equal(JsonValueKind.Null, updated.GetProperty("delegate_vat_number").ValueKind);
        Assert.False(updated.GetProperty("includes_statistical_data").GetBoolean());
        Assert.Equal("purchases", updated.GetProperty("flow").GetString());
        Assert.Equal("12345678901", updated.GetProperty("obligated_vat_number").GetString());
        Assert.Equal(id, (await shown.IntrastatDataAsync()).Id());
        var page = await listed.ReadJsonAsync();
        Assert.Equal(1, page.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.False(page.GetProperty("data")[0].TryGetProperty("lines", out _));
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal("intrastat_declaration_not_found", (await gone.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.True((await factory.ReadDeclarationRowsAsync(world.Tenant)).Single().IsDeleted);
    }

    /// <summary>Deleting a declaration deletes its lines.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Declaration_DeletesItsLines()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatDeleteLines");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateDeclarationAsync();
        _ = await client.CreateLineAsync(id);
        _ = await client.CreateLineAsync(id);

        using var deleted = await client.DeleteAtAsync($"{Declarations}/{id}");

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.All(await factory.ReadLineRowsAsync(Guid.Parse(id)), l => Assert.True(l.IsDeleted));
    }

    /// <summary>The reference number is the next free one, it is unique in the company, and a declaration can keep its own.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Declaration_NumbersTheDeclarationsAndRefusesATakenNumber()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatNumbers");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await factory.AddDeclarationRowAsync(world.Foreign, d => d.ReferenceNumber = 1);

        var first = await client.CreateDeclarationAsync();
        var second = await client.CreateDeclarationAsync(b => b["period"] = 4);
        using var taken = await client.PostJsonAsync(Declarations, new { flow = "sales", year = 2026, periodicity = "M", period = 5, reference_number = 1 });
        using var takenByUpdate = await client.PutJsonAsync($"{Declarations}/{second}", new { reference_number = 1 });
        using var own = await client.PutJsonAsync($"{Declarations}/{second}", new { reference_number = 2 });

        using var shownFirst = await client.GetAtAsync($"{Declarations}/{first}");
        Assert.Equal(1, (await shownFirst.IntrastatDataAsync()).GetProperty("reference_number").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.True((await taken.ReadJsonAsync()).HasError("reference_number"));
        Assert.True((await takenByUpdate.ReadJsonAsync()).HasError("reference_number"));
        Assert.Equal(2, (await own.IntrastatDataAsync()).GetProperty("reference_number").GetInt32());
    }

    /// <summary>The period has to exist in the periodicity.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Declaration_ChecksThePeriodOfThePeriodicity()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatPeriods");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var quarter = await client.PostJsonAsync(Declarations, new { flow = "sales", year = 2026, periodicity = "T", period = 5 });
        var december = await client.CreateDeclarationAsync(b => b["period"] = 12);
        using var switched = await client.PutJsonAsync($"{Declarations}/{december}", new { periodicity = "T" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, quarter.StatusCode);
        Assert.True((await quarter.ReadJsonAsync()).HasError("period"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, switched.StatusCode);
        Assert.True((await switched.ReadJsonAsync()).HasError("period"));
    }

    /// <summary>The fields of a declaration are validated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Declaration_ValidatesTheBody()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var existing = await client.CreateDeclarationAsync();

        using var empty = await client.PostJsonAsync(Declarations, new { });
        using var nulls = await client.PostJsonAsync(Declarations, new { flow = (string?)null, year = (int?)null, periodicity = (string?)null, period = (int?)null });
        using var invalid = await client.PostJsonAsync(Declarations, new
        {
            flow = "other",
            year = 2009,
            periodicity = "Q",
            period = 13,
            reference_number = 0,
            content_code = 9,
            special_case_code = 9,
            obligated_vat_number = "123",
            delegate_vat_number = "abc",
            includes_statistical_data = "maybe",
            has_annual_flows_above_20_million = "maybe",
            notes = new string('n', 2001),
        });
        using var tooBig = await client.PostJsonAsync(Declarations, new { flow = "sales", year = 2100, periodicity = "M", period = 0, reference_number = 1_000_000 });
        using var flow = await client.PutJsonAsync($"{Declarations}/{existing}", new { flow = "purchases" });
        using var nullFields = await client.PutJsonAsync($"{Declarations}/{existing}", new
        {
            year = (int?)null,
            period = (int?)null,
            content_code = (int?)null,
            includes_statistical_data = (bool?)null,
        });
        using var typed = await client.PutJsonAsync($"{Declarations}/{existing}", new { year = "next", content_code = "one", notes = 12 });
        using var unknown = await client.PutJsonAsync($"{Declarations}/{Guid.NewGuid()}", new { notes = "x" });

        var emptyBody = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("flow") && emptyBody.HasError("year") && emptyBody.HasError("periodicity") && emptyBody.HasError("period"));
        var nullBody = await nulls.ReadJsonAsync();
        Assert.True(nullBody.HasError("flow") && nullBody.HasError("year") && nullBody.HasError("periodicity") && nullBody.HasError("period"));
        var invalidBody = await invalid.ReadJsonAsync();
        foreach (var field in new[]
        {
            "flow", "year", "periodicity", "period", "reference_number", "content_code", "special_case_code", "obligated_vat_number",
            "delegate_vat_number", "includes_statistical_data", "has_annual_flows_above_20_million", "notes",
        })
        {
            Assert.True(invalidBody.HasError(field), field);
        }

        var bigBody = await tooBig.ReadJsonAsync();
        Assert.True(bigBody.HasError("year") && bigBody.HasError("period") && bigBody.HasError("reference_number"));
        Assert.True((await flow.ReadJsonAsync()).HasError("flow"));
        var nullFieldsBody = await nullFields.ReadJsonAsync();
        Assert.True(nullFieldsBody.HasError("year") && nullFieldsBody.HasError("period") && nullFieldsBody.HasError("content_code") && nullFieldsBody.HasError("includes_statistical_data"));
        var typedBody = await typed.ReadJsonAsync();
        Assert.True(typedBody.HasError("year") && typedBody.HasError("content_code") && typedBody.HasError("notes"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>The list can be narrowed by flow, year and status, and is sorted by period.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Declaration_ListsByFlowYearAndStatus()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatList");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await factory.AddDeclarationRowAsync(world.Tenant, d => (d.Flow, d.Year, d.Period, d.ReferenceNumber) = (IntrastatFlows.Sales, 2026, 1, 1));
        _ = await factory.AddDeclarationRowAsync(world.Tenant, d => (d.Flow, d.Year, d.Period, d.ReferenceNumber, d.Status) = (IntrastatFlows.Purchases, 2026, 2, 2, IntrastatDeclarationStatuses.Submitted));
        _ = await factory.AddDeclarationRowAsync(world.Tenant, d => (d.Flow, d.Year, d.Period, d.ReferenceNumber) = (IntrastatFlows.Sales, 2025, 12, 3));
        _ = await factory.AddDeclarationRowAsync(world.Foreign, d => d.ReferenceNumber = 4);

        using var all = await client.GetAtAsync(Declarations);
        using var sales = await client.GetAtAsync(Declarations + "?flow=sales");
        using var year = await client.GetAtAsync(Declarations + "?year=2025");
        using var submitted = await client.GetAtAsync(Declarations + "?status=submitted");
        using var combined = await client.GetAtAsync(Declarations + "?flow=sales&year=2026&status=draft");
        using var values = await client.GetAtAsync(Declarations + "?grid_values=status");

        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.GetProperty("reference_number").GetInt32()).ToArray();
        Assert.Equal([2, 1, 3], rows);
        Assert.Equal(2, (await sales.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(1, (await year.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(1, (await submitted.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(1, (await combined.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    /// <summary>A submitted declaration can be read but not changed or deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Declaration_IsLockedOnceSubmitted()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatLocked");
        var submitted = await factory.AddDeclarationRowAsync(world.Tenant, d => d.Status = IntrastatDeclarationStatuses.Submitted);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var shown = await client.GetAtAsync($"{Declarations}/{submitted}");
        using var changed = await client.PutJsonAsync($"{Declarations}/{submitted}", new { notes = "late" });
        using var deleted = await client.DeleteAtAsync($"{Declarations}/{submitted}");

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, changed.StatusCode);
        Assert.Equal("intrastat_declaration_locked", (await changed.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, deleted.StatusCode);
        Assert.False((await factory.ReadDeclarationRowsAsync(world.Tenant)).Single().IsDeleted);
    }

    /// <summary>A validated declaration that is changed goes back to draft.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Declaration_GoesBackToDraftWhenChanged()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatReopen");
        var validated = await factory.AddDeclarationRowAsync(world.Tenant, d => (d.Status, d.ValidatedAt) = (IntrastatDeclarationStatuses.Validated, DateTime.UtcNow));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var changed = await client.PutJsonAsync($"{Declarations}/{validated}", new { notes = "changed" });

        var data = await changed.IntrastatDataAsync();
        Assert.Equal("draft", data.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("validated_at").ValueKind);
    }

    /// <summary>The code lists are served.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Codes_ListsTheCodeLists()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatCodes");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(IntrastatTestSupport.Root + "/codes");

        var data = await response.IntrastatDataAsync();
        Assert.Equal(new[] { "sales", "purchases" }, data.GetProperty("flows").EnumerateArray().Select(v => v.GetString()).ToArray());
        Assert.Equal(new[] { "M", "T" }, data.GetProperty("periodicities").EnumerateArray().Select(v => v.GetString()).ToArray());
        Assert.Contains("submitted", data.GetProperty("statuses").EnumerateArray().Select(v => v.GetString()));
        Assert.Equal(4, data.GetProperty("sections").GetArrayLength());
        Assert.True(data.GetProperty("delivery_term_groups").TryGetProperty("DAP", out _));
        Assert.True(data.GetProperty("transport_modes").TryGetProperty("3", out _));
        Assert.True(data.GetProperty("triangular_nature_letters").TryGetProperty("A", out _));
        Assert.True(data.GetProperty("content_codes").TryGetProperty("0", out _));
    }

    /// <summary>The routes need a session and the module, writes need write access, and another company's declarations are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Declarations_AreProtected()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatAccess");
        var foreign = await factory.AddDeclarationRowAsync(world.Foreign);
        var deniedEmail = await factory.AddIntrastatDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { flow = "sales", year = 2026, periodicity = "M", period = 1 };

        using var unauthenticated = await anonymous.GetAtAsync(Declarations);
        using var forbidden = await denied.GetAtAsync(Declarations);
        using var forbiddenCodes = await denied.GetAtAsync(IntrastatTestSupport.Root + "/codes");
        using var forbiddenWrite = await denied.PostJsonAsync(Declarations, body);
        using var readOnly = await reader.PostJsonAsync(Declarations, body);
        using var readOnlyGenerate = await reader.PostJsonAsync(Declarations + "/generate", body);
        using var readOnlyDelete = await reader.DeleteAtAsync($"{Declarations}/{foreign}");
        using var read = await reader.GetAtAsync(Declarations);
        using var otherShow = await owner.GetAtAsync($"{Declarations}/{foreign}");
        using var otherUpdate = await owner.PutJsonAsync($"{Declarations}/{foreign}", new { notes = "Hijack" });
        using var otherDelete = await owner.DeleteAtAsync($"{Declarations}/{foreign}");

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenCodes.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyGenerate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyDelete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherDelete.StatusCode);
    }
}
