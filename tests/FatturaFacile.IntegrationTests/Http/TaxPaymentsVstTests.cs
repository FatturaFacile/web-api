// <copyright file="TaxPaymentsVstTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The Verrechnungssteuer declarations, refund claims and deadlines, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class TaxPaymentsVstTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/tax-payments/swiss/verrechnungssteuer";

    /// <summary>The preview computes the tax and deadlines and checks its fields.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Preview_ComputesTaxAndDeadlines()
    {
        using var client = await ClientAsync("VstPreview");

        var preview = await DataAsync(await client.PostJsonAsync($"{Root}/preview", new { gross_amount = 10000, due_date = "2026-03-05" }));
        using var invalid = await client.PostJsonAsync($"{Root}/preview", new { gross_amount = "abc" });

        Assert.Equal(3500m, preview.GetProperty("tax").GetDecimal());
        Assert.Equal(6500m, preview.GetProperty("net").GetDecimal());
        Assert.Equal("2026-04-04", preview.GetProperty("payment_deadline").GetString());
        Assert.Equal("2029-12-31", preview.GetProperty("claim_deadline").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    /// <summary>A declaration is created, filed and paid, in that order only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Declaration_IsFiledThenPaid()
    {
        using var client = await ClientAsync("VstDeclaration");

        var created = await DataAsync(
            await client.PostJsonAsync($"{Root}/declarations", new { form_code = "103", due_date = "2026-03-05", gross_amount = 20000, beneficiary_country = "ch", form_data = new { shares = 10 } }),
            HttpStatusCode.Created);
        var id = created.GetProperty("id").GetString();
        using var early = await client.PostJsonAsync($"{Root}/declarations/{id}/payment", new { paid_on = "2026-03-20", amount = 7000 });
        var declared = await DataAsync(await client.PostJsonAsync($"{Root}/declarations/{id}/declare", new { }));
        using var again = await client.PostJsonAsync($"{Root}/declarations/{id}/declare", new { });
        using var low = await client.PostJsonAsync($"{Root}/declarations/{id}/payment", new { paid_on = "2026-03-20", amount = 6999.99 });
        var paid = await DataAsync(await client.PostJsonAsync($"{Root}/declarations/{id}/payment", new { paid_on = "2026-05-01", amount = 7000, payment_reference = "ESTV-1" }));
        using var twice = await client.PostJsonAsync($"{Root}/declarations/{id}/payment", new { paid_on = "2026-05-02", amount = 7000 });
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/declarations/{id}"));
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/declarations?status=paid&tax_year=2026"));
        using var badFilter = await client.GetAtAsync($"{Root}/declarations?status=open");

        Assert.Equal("CH", created.GetProperty("beneficiary_country").GetString());
        Assert.Equal(10, created.GetProperty("form_data").GetProperty("shares").GetInt32());
        Assert.Equal("tax_payments_vst_not_declared", await CodeAsync(early, HttpStatusCode.Conflict));
        Assert.Equal("declared", declared.GetProperty("status").GetString());
        Assert.Equal("tax_payments_vst_already_declared", await CodeAsync(again, HttpStatusCode.Conflict));
        Assert.Equal("tax_payments_vst_payment_insufficient", await CodeAsync(low, HttpStatusCode.UnprocessableEntity));
        Assert.True(paid.GetProperty("paid_late").GetBoolean());
        Assert.Equal("tax_payments_vst_already_paid", await CodeAsync(twice, HttpStatusCode.Conflict));
        Assert.Equal("paid", shown.GetProperty("status").GetString());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
    }

    /// <summary>A claim from a declaration is filed and refunded; an expired one is refused; deadlines list the open ones.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task RefundClaim_IsFiledRefundedAndTracked()
    {
        using var client = await ClientAsync("VstClaim");

        var declaration = await DataAsync(
            await client.PostJsonAsync($"{Root}/declarations", new { form_code = "102", due_date = "2090-03-05", gross_amount = 10000, beneficiary_name = "Acme" }),
            HttpStatusCode.Created);
        var claim = await DataAsync(
            await client.PostJsonAsync($"{Root}/refund-claims", new { declaration_id = declaration.GetProperty("id").GetString() }),
            HttpStatusCode.Created);
        var id = claim.GetProperty("id").GetString();
        var expired = await DataAsync(await client.PostJsonAsync($"{Root}/refund-claims", new { due_date = "2019-03-05", gross_income = 1000 }), HttpStatusCode.Created);
        var deadlines = await DataAsync(await client.GetAtAsync($"{Root}/deadlines"));
        using var tooLate = await client.PostJsonAsync($"{Root}/refund-claims/{expired.GetProperty("id").GetString()}/file", new { });
        using var notFiled = await client.PostJsonAsync($"{Root}/refund-claims/{id}/refund", new { paid_on = "2026-06-01", amount = 3500 });
        var filed = await DataAsync(await client.PostJsonAsync($"{Root}/refund-claims/{id}/file", new { }));
        using var again = await client.PostJsonAsync($"{Root}/refund-claims/{id}/file", new { });
        var refunded = await DataAsync(await client.PostJsonAsync($"{Root}/refund-claims/{id}/refund", new { paid_on = "2026-06-01", amount = 3500 }));
        using var twice = await client.PostJsonAsync($"{Root}/refund-claims/{id}/refund", new { paid_on = "2026-06-01", amount = 3500 });
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/refund-claims/{id}"));
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/refund-claims?status=refunded"));
        using var unknownDeclaration = await client.PostJsonAsync($"{Root}/refund-claims", new { declaration_id = Guid.NewGuid() });

        Assert.Equal("Acme", claim.GetProperty("claimant_name").GetString());
        Assert.Equal(3500m, claim.GetProperty("refund_amount").GetDecimal());
        Assert.True(expired.GetProperty("expired").GetBoolean());
        Assert.Equal(3, deadlines.GetArrayLength());
        Assert.True(deadlines[0].GetProperty("overdue").GetBoolean());
        Assert.Equal("tax_payments_vst_claim_expired", await CodeAsync(tooLate, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("tax_payments_vst_claim_not_filed", await CodeAsync(notFiled, HttpStatusCode.Conflict));
        Assert.Equal("filed", filed.GetProperty("status").GetString());
        Assert.Equal("tax_payments_vst_claim_already_filed", await CodeAsync(again, HttpStatusCode.Conflict));
        Assert.Equal(3500m, refunded.GetProperty("refunded_amount").GetDecimal());
        Assert.Equal("tax_payments_vst_claim_already_refunded", await CodeAsync(twice, HttpStatusCode.Conflict));
        Assert.Equal("refunded", shown.GetProperty("status").GetString());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal("tax_payments_vst_unknown_declaration", await CodeAsync(unknownDeclaration, HttpStatusCode.UnprocessableEntity));
    }

    /// <summary>Unknown records answer 404 and an anonymous caller 401.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task UnknownRecordsAndAnonymousCallers_AreRefused()
    {
        using var client = await ClientAsync("VstUnknown");
        using var anonymous = factory.CreateClient();

        using var declaration = await client.GetAtAsync($"{Root}/declarations/{Guid.NewGuid()}");
        using var claim = await client.PostJsonAsync($"{Root}/refund-claims/{Guid.NewGuid()}/file", new { });
        using var denied = await anonymous.GetAtAsync($"{Root}/deadlines");

        Assert.Equal("tax_payments_vst_declaration_not_found", await CodeAsync(declaration, HttpStatusCode.NotFound));
        Assert.Equal("tax_payments_vst_claim_not_found", await CodeAsync(claim, HttpStatusCode.NotFound));
        Assert.Equal(HttpStatusCode.Unauthorized, denied.StatusCode);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        using (response)
        {
            var body = await response.ReadJsonAsync();
            Assert.True(response.StatusCode == expected, body.ToString());
            return body.GetProperty("data");
        }
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        var body = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, body.ToString());
        return body.GetProperty("code").GetString();
    }

    private async Task<HttpClient> ClientAsync(string name)
    {
        var world = await factory.SeedInvoicingWorldAsync(name);
        return await factory.CreateBearerClientAsync(world.OwnerEmail);
    }
}
