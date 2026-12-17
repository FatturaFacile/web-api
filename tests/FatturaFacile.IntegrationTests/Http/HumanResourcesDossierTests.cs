// <copyright file="HumanResourcesDossierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Employee dossiers, amendments, permit profiles, remote work and alerts over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesDossierTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Dossiers = "/api/v1/hcm/employees";
    private const string Ahv = "756.9217.0769.85";
    private const string TaxCode = "RSSMRA85T10A562S";
    private const string Iban = "CH93 0076 2011 6238 5295 7";

    /// <summary>A dossier is created, changed, listed, historicized, masked and archived.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dossiers_AreManaged_AndMasked()
    {
        var world = await factory.SeedPurchasesWorldAsync("HcmDossier");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        await SeedMunicipalityAsync("013075", "Como");

        var created = await client.CreateAsync(Dossiers, new
        {
            first_name = "Ada",
            last_name = "Rossi",
            work_email = "ada@example.test",
            swiss_ahv_number = Ahv,
            italian_codice_fiscale = TaxCode,
            iban = Iban,
            domicile_municipality_code = "013075",
            tax_residency_country = "it",
            disciplinary_notes = "note",
            dependent_children_count = 2,
        });
        var item = $"{Dossiers}/{created.Id()}";
        using var invalid = await client.PostAsJsonAsync(Dossiers, new
        {
            first_name = "x",
            work_email = "nope",
            swiss_ahv_number = "756.0000.0000.00",
            italian_codice_fiscale = "AAA",
            iban = "CH00",
            tax_residency_country = "ITA",
            dependent_children_count = 99,
            department_id = Guid.NewGuid(),
            legal_entity_id = Guid.NewGuid(),
        });
        using var denied = await reader.PostAsJsonAsync(Dossiers, new { first_name = "x" });
        using var duplicate = await client.PostAsJsonAsync(Dossiers, new { first_name = "b", last_name = "c", work_email = "b@example.test", employee_number = created.GetProperty("employee_code").GetString() });
        using var changed = await client.PutAsJsonAsync(item, new { domicile_city = "Como", iban = (string?)null, reason = "moved" });
        using var listed = await client.GetAtAsync($"{Dossiers}?search=ross&status=onboarding");
        using var masked = await reader.GetAtAsync(item);
        using var history = await client.GetAtAsync($"{item}/history");
        using var maskedHistory = await reader.GetAtAsync($"{item}/history");
        using var documents = await client.GetAtAsync($"{item}/documents");
        using var deleted = await client.DeleteAtAsync(item);
        using var gone = await client.GetAtAsync(item);

        Assert.Equal("hr_sensitive", created.GetProperty("access_level").GetString());
        Assert.True(created.GetProperty("is_within_20km_border_zone").GetBoolean());
        Assert.Equal(Ahv, created.GetProperty("swiss_ahv_number").GetString());
        Assert.Equal("CH9300762011623852957", created.GetProperty("iban").GetString());
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "last_name", "work_email", "swiss_ahv_number", "italian_codice_fiscale", "iban", "tax_residency_country", "dependent_children_count", "department_id", "legal_entity_id" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var view = (await masked.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("none", view.GetProperty("access_level").GetString());
        Assert.NotEqual(Ahv, view.GetProperty("swiss_ahv_number").GetString());
        Assert.Equal(JsonValueKind.Null, view.GetProperty("disciplinary_notes").ValueKind);
        Assert.Equal(2, (await history.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var hidden = (await maskedHistory.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(JsonValueKind.Null, hidden.GetProperty("new_snapshot").ValueKind);
        Assert.Equal(0, (await documents.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>An amendment replaces the contract; permits and remote work feed the summary and the alerts.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Amendments_Permits_RemoteWork_AndAlerts_Work()
    {
        var world = await factory.SeedPurchasesWorldAsync("HcmPermits");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await SeedMunicipalityAsync("012133", "Varese");
        var created = await client.CreateAsync(Dossiers, new { first_name = "Leo", last_name = "Bianchi", work_email = "leo@example.test", domicile_municipality_code = "012133" });
        var item = $"{Dossiers}/{created.Id()}";
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        using var first = await client.PostAsJsonAsync($"{item}/amendments", new { effective_date = "2026-01-01", base_annual_salary = 62400, contract_type = "fixed_term", weekly_hours = 42 });
        using var second = await client.PostAsJsonAsync($"{item}/amendments", new { effective_date = "2026-06-01", base_annual_salary = 72800, it_ccnl_level = "B2" });
        using var early = await client.PostAsJsonAsync($"{item}/amendments", new { effective_date = "2026-03-01" });
        using var badAmendment = await client.PostAsJsonAsync($"{item}/amendments", new { weekly_hours = 90, currency = "eu", instalments_count = 2 });
        using var empty = await client.GetAtAsync($"{item}/permit-profile");
        using var untyped = await client.PutAsJsonAsync($"{item}/permit-profile", new { issuing_canton = "TI" });
        using var saved = await client.PutAsJsonAsync($"{item}/permit-profile", new
        {
            permit_type = WorkPermitTypes.CrossBorder,
            permit_number = "G-1",
            first_cross_border_employment_date = "2024-01-01",
            permit_expiry_date = today.AddDays(30).ToString("O"),
            annual_working_days_baseline = 4,
        });
        using var resaved = await client.PutAsJsonAsync($"{item}/permit-profile", new { weekly_return_confirmed = true });
        using var logged = await client.PostAsJsonAsync($"{item}/remote-work-logs", new { day_fraction = 1.0 });
        using var overfull = await client.PostAsJsonAsync($"{item}/remote-work-logs", new { day_fraction = 0.5 });
        using var badLog = await client.PostAsJsonAsync($"{item}/remote-work-logs", new { day_fraction = 2 });
        using var summary = await client.GetAtAsync($"{item}/remote-work-summary");
        using var alerts = await client.GetAtAsync("/api/v1/hcm/dashboard/compliance-alerts");
        using var municipalities = await client.GetAtAsync("/api/v1/hcm/reference/border-municipalities?search=vares");
        using var show = await client.GetAtAsync(item);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var contract = (await second.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("fixed_term", contract.GetProperty("contract_type").GetString());
        Assert.Equal(42m, contract.GetProperty("weekly_hours").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badAmendment.StatusCode);
        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, untyped.StatusCode);
        var profile = (await saved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("NewFrontaliere_Post17July2023", profile.GetProperty("cross_border_regime").GetString());
        Assert.Equal("G-1", profile.GetProperty("permit_number").GetString());
        Assert.Equal(HttpStatusCode.OK, resaved.StatusCode);
        Assert.Equal(HttpStatusCode.Created, logged.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overfull.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLog.StatusCode);
        var totals = (await summary.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("critical", totals.GetProperty("alert_level").GetString());
        Assert.Equal(1, totals.GetProperty("logs").GetArrayLength());
        var dashboard = (await alerts.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, dashboard.GetProperty("expiring_permits").GetArrayLength());
        Assert.Equal(1, dashboard.GetProperty("telework_alerts").GetArrayLength());
        Assert.Equal(1, (await municipalities.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var dossier = (await show.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(72800m, dossier.GetProperty("active_contract").GetProperty("base_annual_salary").GetDecimal());
        Assert.Equal("critical", dossier.GetProperty("permit_profile").GetProperty("telework_alert_level").GetString());
    }

    private Task<bool> SeedMunicipalityAsync(string code, string name) => factory.InGlobalScopeAsync(async db =>
    {
        _ = db.Set<BorderMunicipality>().Add(new BorderMunicipality { IstatCode = code, MunicipalityName = name, ProvinceCode = "CO", CantonCode = "TI" });
        _ = await db.SaveChangesAsync();
        return true;
    });
}
