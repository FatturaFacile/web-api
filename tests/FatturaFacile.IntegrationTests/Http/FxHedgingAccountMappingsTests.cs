// <copyright file="FxHedgingAccountMappingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The ledger account mapping of the posting roles.</summary>
/// <param name="factory">The API host.</param>
public sealed class FxHedgingAccountMappingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = FxHedgingTestSupport.Root + "/account-mappings";

    [Fact]
    public async Task Roles_AreListedWithTheTemplateOfTheJurisdiction()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxMapList");
        await factory.SetTenantAsync(world.Tenant, "CH", "CHF");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var swiss = await reader.GetAtAsync(Root);
        await factory.SetTenantAsync(world.Tenant, "IT", "EUR");
        using var italian = await reader.GetAtAsync(Root);
        using var denied = await member.GetAtAsync(Root);

        var swissRows = (await swiss.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var italianRows = (await italian.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(HttpStatusCode.OK, swiss.StatusCode);
        Assert.Equal(14, swissRows.Count);
        Assert.Equal(("derivative_asset", "1180", "FXH.ACCOUNT_ROLE.derivative_asset"), (Text(swissRows[0], "role"), Text(swissRows[0], "suggested_code"), Text(swissRows[0], "label_key")));
        Assert.Contains("Wiederbeschaffungswerte", Text(swissRows[0], "statement_reference"), StringComparison.Ordinal);
        Assert.Equal(JsonValueKind.Null, swissRows[0].GetProperty("account_id").ValueKind);
        var swissReserve = swissRows.Single(r => Is(r, "role", "cash_flow_hedge_reserve"));
        Assert.Equal(JsonValueKind.Null, swissReserve.GetProperty("suggested_code").ValueKind);
        Assert.Equal("1380", Text(italianRows[0], "suggested_code"));
        Assert.Equal("2180", Text(italianRows.Single(r => Is(r, "role", "cash_flow_hedge_reserve")), "suggested_code"));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Mappings_AreSaved_Replaced_AndRefused()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxMapSave");
        var first = await factory.AddFxAccountAsync(world.Tenant, "FXA1");
        var second = await factory.AddFxAccountAsync(world.Tenant, "FXA2");
        var foreign = await factory.AddFxAccountAsync(world.Foreign, "FXA3");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var saved = await client.PutAsJsonAsync(Root, new { mappings = new[] { new { role = "derivative_asset", account_id = first }, new { role = "bank_clearing", account_id = second } } });
        using var replaced = await client.PutAsJsonAsync(Root, new { mappings = new[] { new { role = "derivative_asset", account_id = second } } });
        using var twice = await client.PutAsJsonAsync(Root, new { mappings = new[] { new { role = "derivative_gain", account_id = first }, new { role = "derivative_gain", account_id = second } } });
        using var listed = await client.GetAtAsync(Root);

        var savedRows = (await saved.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var asset = savedRows.Single(r => Is(r, "role", "derivative_asset"));
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal((first.ToString(), "FXA1", "Account FXA1"), (Text(asset, "account_id"), Text(asset, "account_code"), Text(asset, "account_name")));
        Assert.Equal(second.ToString(), Text(savedRows.Single(r => Is(r, "role", "bank_clearing")), "account_id"));
        Assert.Equal(second.ToString(), Text((await replaced.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(r => Is(r, "role", "derivative_asset")), "account_id"));
        Assert.Equal(HttpStatusCode.OK, twice.StatusCode);
        var finalRows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(second.ToString(), Text(finalRows.Single(r => Is(r, "role", "derivative_gain")), "account_id"));
        Assert.Equal(second.ToString(), Text(finalRows.Single(r => Is(r, "role", "bank_clearing")), "account_id"));

        using var unknown = await client.PutAsJsonAsync(Root, new { mappings = new[] { new { role = "derivative_loss", account_id = Guid.NewGuid() } } });
        using var otherTenant = await client.PutAsJsonAsync(Root, new { mappings = new[] { new { role = "derivative_loss", account_id = foreign } } });
        using var empty = await client.PutAsJsonAsync(Root, new { });
        using var emptyList = await client.PutAsJsonAsync(Root, new { mappings = Array.Empty<object>() });
        using var invalid = await client.PutAsJsonAsync(Root, new { mappings = new object[] { new { role = "cash", account_id = first }, new { role = "derivative_loss" } } });
        using var wrongTypes = await client.PutAsJsonAsync(Root, new { mappings = new[] { new { role = "derivative_loss", account_id = "x" } } });
        using var notArray = await client.PutAsJsonAsync(Root, new { mappings = "x" });
        using var readerWrites = await reader.PutAsJsonAsync(Root, new { mappings = new[] { new { role = "derivative_loss", account_id = first } } });

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("fx_hedging_account_not_found", (await unknown.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, otherTenant.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("mappings");
        (await emptyList.ReadJsonAsync()).AssertErrors("mappings");
        (await invalid.ReadJsonAsync()).AssertErrors("mappings.0.role", "mappings.1.account_id");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("mappings.0.account_id");
        (await notArray.ReadJsonAsync()).AssertErrors("mappings");
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;

    private static bool Is(JsonElement row, string name, string expected) => string.Equals(Text(row, name), expected, StringComparison.Ordinal);
}
