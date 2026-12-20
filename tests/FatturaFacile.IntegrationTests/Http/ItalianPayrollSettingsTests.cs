// <copyright file="ItalianPayrollSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The causal mappings and the ledger accounts of the Italian payroll over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ItalianPayrollSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = ItalianPayrollTestSupport.Root;

    /// <summary>The mappings of a format are created, changed and kept apart by format and by company.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task CausalMappings_AreSaved_PerFormat_AndPerCompany()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPayCausal");
        var other = await factory.SeedPurchasesWorldAsync("ItPayCausalOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherOwner = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var first = await owner.PutAsJsonAsync($"{Root}/causal-mappings", new
        {
            consultant_format = "zucchetti",
            mappings = new[] { new { causal_code = "FER", external_code = "F01" }, new { causal_code = "ROL", external_code = "R01" } },
        });
        using var second = await owner.PutAsJsonAsync($"{Root}/causal-mappings", new
        {
            consultant_format = "zucchetti",
            mappings = new[] { new { causal_code = "ROL", external_code = "R02" }, new { causal_code = "MAL", external_code = "M01" } },
        });
        using var teamsystem = await owner.PutAsJsonAsync($"{Root}/causal-mappings", new
        {
            consultant_format = "teamsystem",
            mappings = new[] { new { causal_code = "FER", external_code = "T-FER" } },
        });
        using var foreign = await otherOwner.PutAsJsonAsync($"{Root}/causal-mappings", new
        {
            consultant_format = "zucchetti",
            mappings = new[] { new { causal_code = "FER", external_code = "X" } },
        });
        var firstData = (await first.ReadJsonAsync()).GetProperty("data");
        var secondData = (await second.ReadJsonAsync()).GetProperty("data");
        var teamsystemData = (await teamsystem.ReadJsonAsync()).GetProperty("data");
        var foreignData = (await foreign.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("F01", firstData.GetProperty("FER").GetString());
        Assert.Equal("R01", firstData.GetProperty("ROL").GetString());
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal("F01", secondData.GetProperty("FER").GetString());
        Assert.Equal("R02", secondData.GetProperty("ROL").GetString());
        Assert.Equal("M01", secondData.GetProperty("MAL").GetString());
        Assert.Single(teamsystemData.EnumerateObject());
        Assert.Equal("T-FER", teamsystemData.GetProperty("FER").GetString());
        Assert.Single(foreignData.EnumerateObject());
        Assert.Equal("X", foreignData.GetProperty("FER").GetString());
    }

    /// <summary>The mappings reject bad bodies and strangers.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task CausalMappings_RejectBadRequests_AndStrangers()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPayCausalErrors");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var empty = await owner.PutAsJsonAsync($"{Root}/causal-mappings", new { });
        using var none = await owner.PutAsJsonAsync($"{Root}/causal-mappings", new { consultant_format = "zucchetti", mappings = Array.Empty<object>() });
        using var typed = await owner.PutAsJsonAsync($"{Root}/causal-mappings", new { consultant_format = "zucchetti", mappings = "FER" });
        using var bad = await owner.PutAsJsonAsync($"{Root}/causal-mappings", new
        {
            consultant_format = "unknown",
            mappings = new[] { new { causal_code = "FER", external_code = "F" }, new { causal_code = "FER", external_code = new string('x', 25) }, new { causal_code = "NOPE", external_code = string.Empty } },
        });
        using var forbidden = await member.PutAsJsonAsync($"{Root}/causal-mappings", new { consultant_format = "zucchetti", mappings = new[] { new { causal_code = "FER", external_code = "F" } } });
        using var unauthorized = await anonymous.PutAsJsonAsync($"{Root}/causal-mappings", new { });
        var emptyErrors = await empty.ReadJsonAsync();
        var badErrors = await bad.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyErrors.HasError("consultant_format"));
        Assert.True(emptyErrors.HasError("mappings"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.True((await typed.ReadJsonAsync()).HasError("mappings"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        foreach (var field in new[] { "consultant_format", "mappings.1.causal_code", "mappings.1.external_code", "mappings.2.causal_code", "mappings.2.external_code" })
        {
            Assert.True(badErrors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The ledger accounts of the roles are created and changed, and an unknown account is refused.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task GlAccounts_AreSaved_AndChecked()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPayGl");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var wages = (await owner.CreateAccountAsync("6100", type: "expense")).Id();
        var payable = (await owner.CreateAccountAsync("2100", type: "liability")).Id();
        var other = (await owner.CreateAccountAsync("2200", type: "liability")).Id();

        using var first = await owner.PutAsJsonAsync($"{Root}/gl-accounts", new
        {
            accounts = new[] { new { role = "gross_wages", account_id = wages }, new { role = "net_payable", account_id = payable } },
        });
        using var second = await owner.PutAsJsonAsync($"{Root}/gl-accounts", new
        {
            accounts = new[] { new { role = "net_payable", account_id = other }, new { role = "tfr_fund", account_id = payable } },
        });
        using var unknown = await owner.PutAsJsonAsync($"{Root}/gl-accounts", new { accounts = new[] { new { role = "tfr_fund", account_id = Guid.NewGuid() } } });
        var firstData = (await first.ReadJsonAsync()).GetProperty("data");
        var secondData = (await second.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(wages, firstData.GetProperty("gross_wages").GetString());
        Assert.Equal(payable, firstData.GetProperty("net_payable").GetString());
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(wages, secondData.GetProperty("gross_wages").GetString());
        Assert.Equal(other, secondData.GetProperty("net_payable").GetString());
        Assert.Equal(payable, secondData.GetProperty("tfr_fund").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.True((await unknown.ReadJsonAsync()).HasError("accounts.0.account_id"));
    }

    /// <summary>The ledger accounts reject bad bodies and strangers.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task GlAccounts_RejectBadRequests_AndStrangers()
    {
        var world = await factory.SeedPurchasesWorldAsync("ItPayGlErrors");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var empty = await owner.PutAsJsonAsync($"{Root}/gl-accounts", new { });
        using var typed = await owner.PutAsJsonAsync($"{Root}/gl-accounts", new { accounts = new[] { new { role = "tfr_fund", account_id = "not-a-uuid" } } });
        using var bad = await owner.PutAsJsonAsync($"{Root}/gl-accounts", new
        {
            accounts = new object[] { new { role = "tfr_fund", account_id = Guid.NewGuid() }, new { role = "tfr_fund" }, new { role = "bogus", account_id = Guid.NewGuid() } },
        });
        using var forbidden = await member.PutAsJsonAsync($"{Root}/gl-accounts", new { accounts = new[] { new { role = "tfr_fund", account_id = Guid.NewGuid() } } });
        using var unauthorized = await anonymous.PutAsJsonAsync($"{Root}/gl-accounts", new { });
        var badErrors = await bad.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("accounts"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.True((await typed.ReadJsonAsync()).HasError("accounts.0.account_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        foreach (var field in new[] { "accounts.1.role", "accounts.1.account_id", "accounts.2.role" })
        {
            Assert.True(badErrors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }
}
