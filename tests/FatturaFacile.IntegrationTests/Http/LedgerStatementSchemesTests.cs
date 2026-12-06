// <copyright file="LedgerStatementSchemesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerStatementSchemesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Create_SavesTheSchemeAndItsRowsInOrder()
    {
        var world = await factory.SeedLedgerWorldAsync("SchCreate");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(StatementSchemesRoot, SchemeBody());
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");
        var rows = data.GetProperty("rows");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Scheme created", json.GetProperty("message").GetString());
        Assert.Equal(("Income", "income_statement", "Layout of the income statement", true), (data.GetProperty("name").GetString(), data.GetProperty("statement_type").GetString(), data.GetProperty("description").GetString(), data.GetProperty("is_active").GetBoolean()));
        Assert.Equal(["H", "R1", "R2", "T"], rows.EnumerateArray().Select(r => r.GetProperty("code").GetString()));
        Assert.Equal([1, -1, 1, 1], rows.EnumerateArray().Select(r => r.GetProperty("sign").GetInt32()));
        Assert.Equal(["3", "40"], rows[1].GetProperty("account_prefixes").EnumerateArray().Select(p => p.GetString()));
        Assert.Equal(0, rows[0].GetProperty("account_prefixes").GetArrayLength());
        Assert.Equal(0, rows[0].GetProperty("formula").GetArrayLength());
        var formula = rows[3].GetProperty("formula");
        Assert.Equal(("R1", 1), (formula[0].GetProperty("row").GetString(), formula[0].GetProperty("sign").GetInt32()));
        Assert.Equal("R2", formula[1].GetProperty("row").GetString());
    }

    [Fact]
    public async Task Create_AcceptsABalanceSheetWithoutADescription()
    {
        var world = await factory.SeedLedgerWorldAsync("SchBalance");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await CreateAsync(http, new { name = "Balance", statement_type = "balance_sheet", rows = new[] { new { code = "H", label = "Assets", row_type = "heading" } } });

        Assert.Equal(JsonValueKind.Null, data.GetProperty("description").ValueKind);
        Assert.Equal("balance_sheet", data.GetProperty("statement_type").GetString());
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_CreatesTheSchemeOnlyOnce()
    {
        var world = await factory.SeedLedgerWorldAsync("SchIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "sch-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(StatementSchemesRoot, SchemeBody(), key);
        using var replay = await http.PostIdempotentAsync(StatementSchemesRoot, SchemeBody(), key);
        var list = await http.ReadDataAsync(StatementSchemesRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task Create_RejectsInvalidFieldsWith422()
    {
        var world = await factory.SeedLedgerWorldAsync("SchInvalid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var row = new { code = "R1", label = "Sales", row_type = "accounts", account_prefixes = new[] { "3" } };

        using var empty = await http.PostAsJsonAsync(StatementSchemesRoot, new { });
        using var emptyRows = await http.PostAsJsonAsync(StatementSchemesRoot, new { name = "x", statement_type = "balance_sheet", rows = Array.Empty<object>() });
        using var badType = await http.PostAsJsonAsync(StatementSchemesRoot, new { name = "x", statement_type = "cash_flow", rows = new[] { row } });
        using var tooLong = await http.PostAsJsonAsync(StatementSchemesRoot, new { name = new string('n', 191), statement_type = "balance_sheet", description = new string('d', 5001), rows = new[] { row } });
        using var duplicate = await http.PostAsJsonAsync(StatementSchemesRoot, new { name = "x", statement_type = "balance_sheet", rows = new[] { row, row } });
        using var badRows = await http.PostAsJsonAsync(StatementSchemesRoot, new { name = "x", statement_type = "balance_sheet", rows = new object[] { new { code = string.Empty, label = string.Empty, row_type = "total", sign = 2 }, new { code = "A", label = "a", row_type = "accounts" }, new { code = "B", label = "b", row_type = "subtotal" } } });
        using var wrongTypes = await http.PostAsJsonAsync(StatementSchemesRoot, new { name = 5, statement_type = "balance_sheet", rows = new object[] { new { code = 1, label = "l", row_type = "accounts", sign = "x", account_prefixes = new object[] { 3 } } } });
        using var notAnArray = await http.PostAsJsonAsync(StatementSchemesRoot, new { name = "x", statement_type = "balance_sheet", rows = "nope" });

        Assert.All(new[] { empty, emptyRows, badType, tooLong, duplicate, badRows, wrongTypes, notAnArray }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["name", "rows", "statement_type"], await ErrorKeysAsync(empty));
        Assert.Equal(["rows"], await ErrorKeysAsync(emptyRows));
        Assert.Equal(["statement_type"], await ErrorKeysAsync(badType));
        Assert.Equal(["description", "name"], await ErrorKeysAsync(tooLong));
        Assert.Equal(["rows.0.code", "rows.1.code"], await ErrorKeysAsync(duplicate));
        Assert.Equal(["rows.0.code", "rows.0.label", "rows.0.row_type", "rows.0.sign", "rows.1.account_prefixes", "rows.2.formula"], await ErrorKeysAsync(badRows));
        Assert.Equal(["name", "rows.0.account_prefixes.0", "rows.0.code", "rows.0.sign"], await ErrorKeysAsync(wrongTypes));
        Assert.Equal(["rows"], await ErrorKeysAsync(notAnArray));
    }

    [Fact]
    public async Task Create_ASubtotalCanOnlyUseRowsAboveIt()
    {
        var world = await factory.SeedLedgerWorldAsync("SchOrder");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(StatementSchemesRoot, new
        {
            name = "x",
            statement_type = "income_statement",
            rows = new object[]
            {
                new { code = "T", label = "Total", row_type = "subtotal", formula = new[] { new { row = "R1" } } },
                new { code = "R1", label = "Sales", row_type = "accounts", account_prefixes = new[] { "3" } },
            },
        });
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("A subtotal can only use rows above it.", errors.GetProperty("rows.0.formula")[0].GetString());
    }

    [Fact]
    public async Task Create_AcceptsTheMaximumOf500Rows()
    {
        var world = await factory.SeedLedgerWorldAsync("SchMax");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rows = Enumerable.Range(0, 500).Select(i => new { code = string.Create(CultureInfo.InvariantCulture, $"R{i}"), label = string.Create(CultureInfo.InvariantCulture, $"Row {i}"), row_type = "heading" }).ToArray();

        using var ok = await http.PostAsJsonAsync(StatementSchemesRoot, new { name = "Big", statement_type = "balance_sheet", rows });
        using var tooMany = await http.PostAsJsonAsync(StatementSchemesRoot, new { name = "Bigger", statement_type = "balance_sheet", rows = rows.Append(new { code = "R500", label = "Row 500", row_type = "heading" }).ToArray() });

        Assert.Equal(HttpStatusCode.Created, ok.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        Assert.Equal(["rows"], await ErrorKeysAsync(tooMany));
    }

    [Fact]
    public async Task List_ReturnsTheSchemesByNameWithTheirRows()
    {
        var world = await factory.SeedLedgerWorldAsync("SchList");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await http.GetAtAsync(StatementSchemesRoot);
        _ = await CreateAsync(http, SchemeBody("Zeta"));
        _ = await CreateAsync(http, SchemeBody("Alpha", "balance_sheet"));
        using var response = await http.GetAtAsync(StatementSchemesRoot);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(0, (await empty.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["Alpha", "Zeta"], data.EnumerateArray().Select(s => s.GetProperty("name").GetString()));
        Assert.All(data.EnumerateArray(), s => Assert.Equal(4, s.GetProperty("rows").GetArrayLength()));
    }

    [Fact]
    public async Task List_DoesNotShowTheSchemesOfAnotherTenant()
    {
        var world = await factory.SeedLedgerWorldAsync("SchIsolation");
        var other = await factory.SeedLedgerWorldAsync("SchIsolationOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        _ = await CreateAsync(otherHttp, SchemeBody("Foreign"));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await CreateAsync(http, SchemeBody("Own"));

        var own = await http.ReadDataAsync(StatementSchemesRoot);

        Assert.Equal(["Own"], own.EnumerateArray().Select(s => s.GetProperty("name").GetString()));
    }

    [Fact]
    public async Task Delete_RemovesTheSchemeAndItsRows()
    {
        var world = await factory.SeedLedgerWorldAsync("SchDelete");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var doomed = await CreateAsync(http, SchemeBody("Doomed"));
        var kept = await CreateAsync(http, SchemeBody("Kept"));

        using var response = await http.DeleteAtAsync($"{StatementSchemesRoot}/{doomed.Id()}");
        using var again = await http.DeleteAtAsync($"{StatementSchemesRoot}/{doomed.Id()}");
        var left = await http.ReadDataAsync(StatementSchemesRoot);
        var json = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Scheme deleted", json.GetProperty("message").GetString());
        Assert.Equal(JsonValueKind.Null, json.GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal([kept.Id()], left.EnumerateArray().Select(s => s.GetProperty("id").GetString()!));
        Assert.Equal(4, left[0].GetProperty("rows").GetArrayLength());
    }

    [Fact]
    public async Task Delete_OfAnUnknownSchemeOrOfAnotherTenantAnswers404()
    {
        var world = await factory.SeedLedgerWorldAsync("SchDeleteForeign");
        var other = await factory.SeedLedgerWorldAsync("SchDeleteForeignOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = await CreateAsync(otherHttp, SchemeBody("Foreign"));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await http.DeleteAtAsync($"{StatementSchemesRoot}/{Guid.NewGuid()}");
        using var crossTenant = await http.DeleteAtAsync($"{StatementSchemesRoot}/{foreign.Id()}");
        var stillThere = await otherHttp.ReadDataAsync(StatementSchemesRoot);

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossTenant.StatusCode);
        Assert.Equal(1, stillThere.GetArrayLength());
    }

    [Fact]
    public async Task Anonymous_DeniedAndReadOnlyUsers_AreHandledByTheirAccess()
    {
        var world = await factory.SeedLedgerWorldAsync("SchAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var scheme = await CreateAsync(owner, SchemeBody());
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var item = $"{StatementSchemesRoot}/{scheme.Id()}";

        using var anonymousList = await anonymous.GetAtAsync(StatementSchemesRoot);
        using var anonymousCreate = await anonymous.PostAsJsonAsync(StatementSchemesRoot, SchemeBody("A"));
        using var anonymousDelete = await anonymous.DeleteAtAsync(item);
        using var deniedList = await denied.GetAtAsync(StatementSchemesRoot);
        using var deniedCreate = await denied.PostAsJsonAsync(StatementSchemesRoot, SchemeBody("D"));
        using var deniedDelete = await denied.DeleteAtAsync(item);
        using var readerList = await reader.GetAtAsync(StatementSchemesRoot);
        using var readerCreate = await reader.PostAsJsonAsync(StatementSchemesRoot, SchemeBody("R"));
        using var readerDelete = await reader.DeleteAtAsync(item);

        Assert.All(new[] { anonymousList, anonymousCreate, anonymousDelete }, r => Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode));
        Assert.All(new[] { deniedList, deniedCreate, deniedDelete, readerCreate, readerDelete }, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var create = await client.PostAsJsonAsync(StatementSchemesRoot, new { });
        using var delete = await client.DeleteAtAsync($"{StatementSchemesRoot}/{Guid.CreateVersion7()}");

        Assert.Equal(419, (int)create.StatusCode);
        Assert.Equal(419, (int)delete.StatusCode);
    }

    private static async Task<IReadOnlyList<string>> ErrorKeysAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];

    private static object SchemeBody(string name = "Income", string type = "income_statement") => new
    {
        name,
        statement_type = type,
        description = "Layout of the income statement",
        rows = new object[]
        {
            new { code = "H", label = "Revenue", row_type = "heading" },
            new { code = "R1", label = "Sales", row_type = "accounts", sign = -1, account_prefixes = new[] { "3", "40" } },
            new { code = "R2", label = "Other", row_type = "accounts", account_prefixes = new[] { "5" } },
            new { code = "T", label = "Total", row_type = "subtotal", formula = new object[] { new { row = "R1", sign = 1 }, new { row = "R2" } } },
        },
    };

    private static async Task<JsonElement> CreateAsync(HttpClient http, object body)
    {
        using var response = await http.PostAsJsonAsync(StatementSchemesRoot, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
