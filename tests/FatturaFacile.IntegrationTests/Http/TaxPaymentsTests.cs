// <copyright file="TaxPaymentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The tax credits, reference data, fiscal profile and F24 delegations, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class TaxPaymentsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/tax-payments";

    /// <summary>The seeded codes and rates are listed and filtered.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ReferenceData_IsListedAndFiltered()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxReference");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var codes = await DataAsync(await client.GetAtAsync($"{Root}/tax-codes?section=erario&group=ires&search=20"));
        var rates = await DataAsync(await client.GetAtAsync($"{Root}/legal-interest-rates"));
        using var invalid = await client.GetAtAsync($"{Root}/tax-codes?section={new string('a', 21)}");

        Assert.Equal(["2001", "2002", "2003"], codes.EnumerateArray().Select(c => c.GetProperty("code").GetString()));
        Assert.True(codes[0].GetProperty("requires_anno").GetBoolean());
        Assert.Equal(12, rates.GetArrayLength());
        Assert.Equal("2026-01-01", rates[0].GetProperty("valid_from").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    /// <summary>The profile has defaults, is saved partially and validated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Profile_IsDefaultedSavedAndValidated()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxProfile");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var initial = await DataAsync(await client.GetAtAsync($"{Root}/profile"));
        _ = await DataAsync(await client.PutJsonAsync($"{Root}/profile", new { fiscal_code = "12345678901", inps_matricola = "A1" }));
        var changed = await DataAsync(await client.PutJsonAsync($"{Root}/profile", new { inps_matricola = (string?)null, overdue_tax_rolls_amount = 10 }));
        using var invalid = await client.PutJsonAsync($"{Root}/profile", new { country = "DE", canton_code = "ZHH", swiss_vat_method = (string?)null });

        Assert.Equal("IT", initial.GetProperty("country").GetString());
        Assert.Equal("12345678901", changed.GetProperty("fiscal_code").GetString());
        Assert.Equal(JsonValueKind.Null, changed.GetProperty("inps_matricola").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    /// <summary>A delegation reserves a credit, is validated, changed and deleted, releasing the credit.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Delegation_ReservesAndReleasesItsCredit()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxF24");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await DataAsync(await client.PutJsonAsync($"{Root}/profile", new { fiscal_code = "abcdef12g34h567i" }));
        var credit = await DataAsync(
            await client.PostJsonAsync($"{Root}/credits", new { tax_code = "6099", credit_type = "vat_annual", credit_year = 2025, original_amount = 100 }),
            HttpStatusCode.Created);
        var creditId = credit.GetProperty("id").GetString();

        var created = await DataAsync(await client.PostJsonAsync($"{Root}/f24", Delegation(creditId, 40)), HttpStatusCode.Created);
        var id = created.GetProperty("id").GetString();
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/f24/{id}"));
        var validated = await DataAsync(await client.PostJsonAsync($"{Root}/f24/{id}/validate", new { }));
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/f24?status=validated&from=2026-01-01&to=2026-12-31&transmission_channel=ade_f24_entratel"));
        var drawer = await DataAsync(await client.GetAtAsync($"{Root}/credits/drawer?on=2026-06-01"));
        using var inUse = await client.DeleteAtAsync($"{Root}/credits/{creditId}");
        using var below = await client.PutJsonAsync($"{Root}/credits/{creditId}", new { original_amount = 10 });
        using var tooMuch = await client.PutJsonAsync($"{Root}/f24/{id}", Delegation(creditId, 101));
        var changed = await DataAsync(await client.PutJsonAsync($"{Root}/f24/{id}", new { payment_due_date = "2026-07-16" }));
        using var deleted = await client.DeleteAtAsync($"{Root}/f24/{id}");
        using var gone = await client.GetAtAsync($"{Root}/f24/{id}");
        var released = await DataAsync(await client.GetAtAsync($"{Root}/credits"));
        using var creditDeleted = await client.DeleteAtAsync($"{Root}/credits/{creditId}");

        Assert.Equal("F24-2026-0001", created.GetProperty("reference").GetString());
        Assert.Equal("ABCDEF12G34H567I", created.GetProperty("taxpayer_fiscal_code").GetString());
        Assert.Equal("ade_f24_entratel", created.GetProperty("transmission_channel").GetString());
        Assert.Equal(60m, created.GetProperty("final_net_balance").GetDecimal());
        Assert.Equal(2, shown.GetProperty("f24").GetProperty("lines").GetArrayLength());
        Assert.Equal(0, shown.GetProperty("issues").GetArrayLength());
        Assert.True(validated.GetProperty("valid").GetBoolean());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(60m, drawer.GetProperty("totals").GetProperty("residual").GetDecimal());
        Assert.Equal("tax_payments_credit_in_use", await CodeAsync(inUse, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("tax_payments_credit_insufficient", await CodeAsync(below, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("tax_payments_credit_insufficient", await CodeAsync(tooMuch, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("draft", changed.GetProperty("status").GetString());
        Assert.Equal(2, changed.GetProperty("lines").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("tax_payments_f24_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
        Assert.Equal(0m, released[0].GetProperty("used_amount").GetDecimal());
        Assert.Equal(HttpStatusCode.OK, creditDeleted.StatusCode);
    }

    /// <summary>Invalid requests, a missing profile and unknown records are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task InvalidRequests_AreRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var noProfile = await client.PostJsonAsync($"{Root}/f24", Delegation(creditId: null, 0));
        using var badF24 = await client.PostJsonAsync($"{Root}/f24", new { lines = new[] { new { section = "x" } } });
        using var badCredit = await client.PostJsonAsync($"{Root}/credits", new { credit_year = 1999 });
        using var badDay = await client.GetAtAsync($"{Root}/credits/drawer?on=today");
        using var badRange = await client.GetAtAsync($"{Root}/f24?from=2026-02-01&to=2026-01-01");
        using var unknownCredit = await client.DeleteAtAsync($"{Root}/credits/{Guid.NewGuid()}");

        Assert.Equal("tax_payments_profile_missing", await CodeAsync(noProfile, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badF24.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCredit.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDay.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRange.StatusCode);
        Assert.Equal("tax_payments_credit_not_found", await CodeAsync(unknownCredit, HttpStatusCode.NotFound));
    }

    /// <summary>A credit is updated partially and a model without offsets reports its issues.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CreditUpdateAndSimplifiedModel_AreHandled()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxSimplified");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var credit = await DataAsync(
            await client.PostJsonAsync($"{Root}/credits", new { tax_code = "6099", credit_type = "vat_annual", credit_year = 2025, original_amount = 100 }),
            HttpStatusCode.Created);
        var creditId = credit.GetProperty("id").GetString();

        var updated = await DataAsync(await client.PutJsonAsync($"{Root}/credits/{creditId}", new { description = "Annual VAT", original_amount = 80 }));
        var created = await DataAsync(
            await client.PostJsonAsync($"{Root}/f24", new
            {
                payment_due_date = "2026-06-16",
                model_type = "semplificato",
                taxpayer_fiscal_code = "12345678901",
                lines = new object[] { new { section = "erario", tax_code = "6099", reference_year = "2025", credit_amount = 10, tax_credit_id = creditId } },
            }),
            HttpStatusCode.Created);
        var result = await DataAsync(await client.PostJsonAsync($"{Root}/f24/{created.GetProperty("id").GetString()}/validate", new { }));

        Assert.Equal("Annual VAT", updated.GetProperty("description").GetString());
        Assert.Equal(80m, updated.GetProperty("residual_amount").GetDecimal());
        Assert.False(result.GetProperty("valid").GetBoolean());
        Assert.Equal(
            ["F24_MODEL_NO_OFFSETS", "F24_NEGATIVE_BALANCE"],
            result.GetProperty("issues").EnumerateArray().Select(i => i.GetProperty("code").GetString()));
    }

    /// <summary>Anonymous callers are refused and another company does not see the records.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Records_AreProtected()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxOwner");
        var other = await factory.SeedInvoicingWorldAsync("TaxOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var anonymous = factory.CreateClient();
        var credit = await DataAsync(
            await client.PostJsonAsync($"{Root}/credits", new { tax_code = "6099", credit_type = "vat_annual", credit_year = 2025, original_amount = 100 }),
            HttpStatusCode.Created);

        using var unauthorized = await anonymous.GetAtAsync($"{Root}/credits");
        using var foreign = await otherClient.PutJsonAsync($"{Root}/credits/{credit.GetProperty("id").GetString()}", new { original_amount = 1 });
        var foreignList = await DataAsync(await otherClient.GetAtAsync($"{Root}/credits"));

        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(0, foreignList.GetArrayLength());
    }

    private static object Delegation(string? creditId, decimal offset) => new
    {
        payment_due_date = "2026-06-16",
        lines = new object[]
        {
            new { section = "erario", tax_code = "1001", installment = "05", reference_year = "2026", debit_amount = 100 },
            new { section = "erario", tax_code = "6099", reference_year = "2025", credit_amount = offset, tax_credit_id = creditId },
        },
    };

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        using (response)
        {
            Assert.Equal(expected, response.StatusCode);
            return (await response.ReadJsonAsync()).GetProperty("data");
        }
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }
}
