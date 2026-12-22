// <copyright file="IntrastatValidateSubmitTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The validation and the submission of the INTRASTAT declarations, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class IntrastatValidateSubmitTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Declarations = IntrastatTestSupport.Declarations;

    /// <summary>A complete declaration becomes validated; changing it sends it back to draft.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Validate_MarksACompleteDeclarationAsValidated()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatValidate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateReadyDeclarationAsync();

        using var validated = await client.PostJsonAsync($"{Declarations}/{id}/validate", new { });
        using var again = await client.PostJsonAsync($"{Declarations}/{id}/validate", new { });
        using var changed = await client.PutJsonAsync($"{Declarations}/{id}", new { notes = "changed" });

        var data = await validated.IntrastatDataAsync();
        Assert.Equal("validated", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("validated_at").ValueKind);
        Assert.Equal(1, data.GetProperty("lines").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal("draft", (await changed.IntrastatDataAsync()).GetProperty("status").GetString());
    }

    /// <summary>A declaration without lines, without the obligated party, or with a delegate who is not named is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Validate_RefusesAnIncompleteHeader()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatValidateHeader");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var empty = await client.CreateDeclarationAsync();
        var delegated = await client.CreateReadyDeclarationAsync(b => b["special_case_code"] = 2);
        var withoutTransactions = await client.CreateDeclarationAsync(b => (b["special_case_code"], b["obligated_vat_number"]) = (1, "12345678901"));
        var withoutTransactionsButLines = await client.CreateReadyDeclarationAsync(b => b["special_case_code"] = 1);

        using var emptyResponse = await client.PostJsonAsync($"{Declarations}/{empty}/validate", new { });
        using var delegatedResponse = await client.PostJsonAsync($"{Declarations}/{delegated}/validate", new { });
        using var withoutTransactionsResponse = await client.PostJsonAsync($"{Declarations}/{withoutTransactions}/validate", new { });
        using var linesResponse = await client.PostJsonAsync($"{Declarations}/{withoutTransactionsButLines}/validate", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyResponse.StatusCode);
        var emptyBody = await emptyResponse.ReadJsonAsync();
        Assert.True(emptyBody.HasError("obligated_vat_number"));
        Assert.True(emptyBody.HasError("lines"));
        Assert.True((await delegatedResponse.ReadJsonAsync()).HasError("delegate_vat_number"));
        Assert.Equal("validated", (await withoutTransactionsResponse.IntrastatDataAsync()).GetProperty("status").GetString());
        Assert.True((await linesResponse.ReadJsonAsync()).HasError("lines"));
    }

    /// <summary>The lines of a sales declaration with statistical data must have every field the customs agency requires.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Validate_ChecksTheLinesOfASalesDeclaration()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatValidateSales");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateDeclarationAsync(b => (b["obligated_vat_number"], b["includes_statistical_data"]) = ("12345678901", true));
        _ = await client.CreateLineAsync(id, l => (l["partner_country_code"], l["amount_eur"]) = ("US", 0));
        _ = await client.CreateLineAsync(id, l => (l["section"], l["amount_eur"]) = (3, 500));
        _ = await client.CreateLineAsync(id, l => (l["section"], l["partner_vat_number"]) = (2, "123"));

        using var response = await client.PostJsonAsync($"{Declarations}/{id}/validate", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var body = await response.ReadJsonAsync();
        foreach (var key in new[]
        {
            "lines.0.partner_country_code",
            "lines.0.partner_vat_number",
            "lines.0.amount_eur",
            "lines.0.cn8_code",
            "lines.0.transaction_nature_a",
            "lines.0.transaction_nature_b",
            "lines.0.net_mass_kg",
            "lines.0.delivery_terms",
            "lines.0.transport_mode",
            "lines.0.province_code",
            "lines.1.sign",
            "lines.1.corrected_year",
            "lines.1.corrected_month",
            "lines.1.cn8_code",
            "lines.2.service_code",
            "lines.2.supply_mode",
            "lines.2.payment_country_code",
            "lines.2.invoice_number",
            "lines.2.invoice_date",
            "lines.2.partner_vat_number",
        })
        {
            Assert.True(body.HasError(key), key);
        }

        Assert.False(body.HasError("lines.0.origin_country_code"));
        Assert.False(body.HasError("lines.1.partner_vat_number"));
        Assert.False(body.HasError("lines.1.corrected_quarter"));
    }

    /// <summary>The lines of a quarterly purchases declaration need the origin of the goods and the corrected quarter, but not the VAT number of the partner.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Validate_ChecksTheLinesOfAQuarterlyPurchasesDeclaration()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatValidatePurchases");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateDeclarationAsync(b => (b["flow"], b["periodicity"], b["period"], b["obligated_vat_number"], b["includes_statistical_data"]) = ("purchases", "T", 1, "12345678901", true));
        _ = await client.CreateLineAsync(id, l => l["transaction_nature_a"] = "1");
        _ = await client.CreateLineAsync(id, l => (l["section"], l["sign"], l["corrected_year"], l["corrected_month"]) = (2, "+", 2025, 3));
        _ = await client.CreateLineAsync(id, l => (l["section"], l["sign"], l["corrected_year"], l["corrected_quarter"], l["is_cancellation"], l["amount_eur"]) = (4, "-", 2025, 2, true, 0));

        using var response = await client.PostJsonAsync($"{Declarations}/{id}/validate", new { });

        var body = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True(body.HasError("lines.0.origin_country_code"));
        Assert.True(body.HasError("lines.0.transaction_nature_b"));
        Assert.True(body.HasError("lines.1.corrected_quarter"));
        Assert.False(body.HasError("lines.0.partner_vat_number"));
        Assert.False(body.HasError("lines.1.corrected_month"));
        Assert.False(body.HasError("lines.2.amount_eur"));
        Assert.False(body.HasError("lines.2.corrected_quarter"));
        Assert.True(body.HasError("lines.2.service_code"));
    }

    /// <summary>A submitted declaration cannot be validated, and the routes are protected.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Validate_IsProtected()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatValidateAccess");
        var submitted = await factory.AddDeclarationRowAsync(world.Tenant, d => d.Status = IntrastatDeclarationStatuses.Submitted);
        var foreign = await factory.AddDeclarationRowAsync(world.Foreign);
        var deniedEmail = await factory.AddIntrastatDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unauthenticated = await anonymous.PostJsonAsync($"{Declarations}/{foreign}/validate", new { });
        using var forbidden = await denied.PostJsonAsync($"{Declarations}/{foreign}/validate", new { });
        using var readOnly = await reader.PostJsonAsync($"{Declarations}/{foreign}/validate", new { });
        using var other = await owner.PostJsonAsync($"{Declarations}/{foreign}/validate", new { });
        using var locked = await owner.PostJsonAsync($"{Declarations}/{submitted}/validate", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal("intrastat_declaration_locked", (await locked.ReadJsonAsync()).GetProperty("code").GetString());
    }

    /// <summary>A validated declaration is submitted with the protocol number and locked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Submit_LocksAValidatedDeclaration()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatSubmit");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var dated = await client.CreateReadyDeclarationAsync();
        var undated = await client.CreateReadyDeclarationAsync(b => b["period"] = 4);
        _ = await client.PostJsonAsync($"{Declarations}/{dated}/validate", new { });
        _ = await client.PostJsonAsync($"{Declarations}/{undated}/validate", new { });

        using var withDate = await client.PostJsonAsync($"{Declarations}/{dated}/submit", new { protocol_number = "PROT-2026-1", submitted_at = "2026-04-02" });
        using var withoutDate = await client.PostJsonAsync($"{Declarations}/{undated}/submit", new { protocol_number = "PROT-2026-2" });
        using var changed = await client.PutJsonAsync($"{Declarations}/{dated}", new { notes = "late" });
        using var submittedAgain = await client.PostJsonAsync($"{Declarations}/{dated}/submit", new { protocol_number = "PROT-X" });

        var first = await withDate.IntrastatDataAsync();
        Assert.Equal("submitted", first.GetProperty("status").GetString());
        Assert.Equal("PROT-2026-1", first.GetProperty("protocol_number").GetString());
        Assert.StartsWith("2026-04-02", first.GetProperty("submitted_at").GetString(), StringComparison.Ordinal);
        Assert.Equal(1, first.GetProperty("lines").GetArrayLength());
        var second = await withoutDate.IntrastatDataAsync();
        Assert.NotEqual(JsonValueKind.Null, second.GetProperty("submitted_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, changed.StatusCode);
        Assert.Equal("intrastat_declaration_locked", (await submittedAgain.ReadJsonAsync()).GetProperty("code").GetString());
        var rows = await factory.ReadDeclarationRowsAsync(world.Tenant);
        Assert.All(rows, r => Assert.NotNull(r.SubmittedBy));
    }

    /// <summary>A draft declaration cannot be submitted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Submit_RefusesADraft()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatSubmitDraft");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateReadyDeclarationAsync();

        using var response = await client.PostJsonAsync($"{Declarations}/{id}/submit", new { protocol_number = "PROT-1" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("intrastat_declaration_not_validated", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    /// <summary>The protocol number is required and short, the date cannot be in the future.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Submit_ValidatesTheBody()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatSubmitBody");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateReadyDeclarationAsync();
        _ = await client.PostJsonAsync($"{Declarations}/{id}/validate", new { });
        var future = DateTime.UtcNow.AddDays(5).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

        using var missing = await client.PostJsonAsync($"{Declarations}/{id}/submit", new { });
        using var empty = await client.PostJsonAsync($"{Declarations}/{id}/submit", new { protocol_number = (string?)null });
        using var tooLong = await client.PostJsonAsync($"{Declarations}/{id}/submit", new { protocol_number = new string('P', 31) });
        using var badDate = await client.PostJsonAsync($"{Declarations}/{id}/submit", new { protocol_number = "P1", submitted_at = "not a date" });
        using var inTheFuture = await client.PostJsonAsync($"{Declarations}/{id}/submit", new { protocol_number = "P1", submitted_at = future });
        using var wrongType = await client.PostJsonAsync($"{Declarations}/{id}/submit", new { protocol_number = new[] { "x" } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("protocol_number"));
        Assert.True((await empty.ReadJsonAsync()).HasError("protocol_number"));
        Assert.True((await tooLong.ReadJsonAsync()).HasError("protocol_number"));
        Assert.True((await badDate.ReadJsonAsync()).HasError("submitted_at"));
        Assert.True((await inTheFuture.ReadJsonAsync()).HasError("submitted_at"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal("validated", (await factory.ReadDeclarationRowsAsync(world.Tenant)).Single().Status);
    }

    /// <summary>The submission needs a session and write access, and another company's declarations are not found.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Submit_IsProtected()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatSubmitAccess");
        var foreign = await factory.AddDeclarationRowAsync(world.Foreign, d => d.Status = IntrastatDeclarationStatuses.Validated);
        var deniedEmail = await factory.AddIntrastatDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { protocol_number = "PROT-1" };

        using var unauthenticated = await anonymous.PostJsonAsync($"{Declarations}/{foreign}/submit", body);
        using var forbidden = await denied.PostJsonAsync($"{Declarations}/{foreign}/submit", body);
        using var readOnly = await reader.PostJsonAsync($"{Declarations}/{foreign}/submit", body);
        using var other = await owner.PostJsonAsync($"{Declarations}/{foreign}/submit", body);

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
    }
}
