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

    /// <summary>A declaration without lines and without the obligated party is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Validate_RefusesAnIncompleteHeader()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatValidateHeader");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var empty = await client.CreateDeclarationAsync();

        using var response = await client.PostJsonAsync($"{Declarations}/{empty}/validate", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var body = await response.ReadJsonAsync();
        Assert.True(body.HasError("obligated_vat_number"));
        Assert.True(body.HasError("lines"));
    }

    /// <summary>The errors are keyed by line, and a validated declaration that no longer passes goes back to draft.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Validate_ChecksTheLinesAndReopensTheDeclaration()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatValidateSales");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.CreateDeclarationAsync(b => (b["obligated_vat_number"], b["includes_statistical_data"]) = ("12345678901", true));
        _ = await client.CreateLineAsync(id, l => (l["partner_country_code"], l["amount_eur"]) = ("US", 0));

        using var response = await client.PostJsonAsync($"{Declarations}/{id}/validate", new { });
        using var shown = await client.GetAtAsync($"{Declarations}/{id}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var body = await response.ReadJsonAsync();
        foreach (var key in new[] { "partner_country_code", "cn8_code", "transaction_nature_a", "net_mass_kg", "goods_country_code", "origin_country_code", "province_code" })
        {
            Assert.True(body.HasError("lines.0." + key), key);
        }

        Assert.Equal("draft", (await shown.IntrastatDataAsync()).GetProperty("status").GetString());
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
