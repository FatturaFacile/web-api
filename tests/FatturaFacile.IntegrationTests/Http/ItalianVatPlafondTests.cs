// <copyright file="ItalianVatPlafondTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ItalianVatPlafondTestSupport;
using static FatturaFacile.IntegrationTests.Support.ItalianVatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ItalianVatPlafondTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Declarations_AreCheckedMonitoredAndRevoked()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvpDecl");
        using var other = await factory.SeedItalianVatWorldAsync("IvpDeclOther");
        var contact = await factory.AddItalianContactAsync(world.Tenant);
        var declaration = (await world.Client.CreateDeclarationAsync(contact)).Id();
        var check = new { contact_id = contact, date = "2026-03-01", amount = 400 };

        var covered = await (await world.Client.PostAsJsonAsync($"{PlafondRoot}/check", check)).DataAsync();
        var foreign = await (await other.Client.PostAsJsonAsync($"{PlafondRoot}/check", check)).DataAsync();
        using var foreignRevoke = await other.Client.PostAsync(new Uri($"{PlafondRoot}/declarations/{declaration}/revoke", UriKind.Relative), content: null);
        var monitor = await world.Client.ReadDataAsync($"{PlafondRoot}/monitor?year=2026&as_of=2026-03-01");
        using var revoked = await world.Client.PostAsync(new Uri($"{PlafondRoot}/declarations/{declaration}/revoke", UriKind.Relative), content: null);
        using var again = await world.Client.PostAsJsonAsync($"{PlafondRoot}/declarations/{declaration}/revoke", new { reason = "again" });
        var after = await (await world.Client.PostAsJsonAsync($"{PlafondRoot}/check", check)).DataAsync();

        Assert.Equal(("1000.00", "400.00", "600.00", declaration), (covered.Text("residual"), covered.Text("requested"), covered.Text("residual_after"), covered.Text("declaration_id")));
        Assert.True(covered.GetProperty("covered").GetBoolean());
        Assert.Equal("plafond_no_declaration", foreign.Text("error_code"));
        Assert.Equal(HttpStatusCode.NotFound, foreignRevoke.StatusCode);
        Assert.Equal("italian_vat_declaration_not_found", (await foreignRevoke.ReadJsonAsync()).Code());
        var row = Assert.Single(monitor.GetProperty("declarations").EnumerateArray());
        Assert.Equal(("Export Srl", "active", "ok", "0.00"), (row.Text("contact_name"), row.Text("status"), row.Text("alert"), row.Text("usage_percentage")));
        Assert.Equal(305, row.GetProperty("days_to_expiry").GetInt32());
        Assert.Equal("1000.00", monitor.GetProperty("totals").Text("plafond"));
        var json = await revoked.ReadJsonAsync();
        Assert.Equal((HttpStatusCode.OK, "Declaration revoked"), (revoked.StatusCode, json.GetProperty("message").GetString()));
        Assert.Null(json.GetProperty("data").Text("revocation_reason"));
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("italian_vat_declaration_already_revoked", (await again.ReadJsonAsync()).Code());
        Assert.Equal("declaration_revoked", after.Text("error_code"));
    }

    [Fact]
    public async Task Exporter_IsAssessedAndAlertedOnce()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvpExporter");
        var sales = await world.Client.SectionIdAsync("VEN");
        var purchases = await world.Client.SectionIdAsync("ACQ");
        _ = await world.Client.CreateAsync(EntriesRoot, new { section_id = sales, entry_date = "2025-05-01", taxable_amount = 500, vat_nature = "N3.1" });
        _ = await world.Client.CreateAsync(EntriesRoot, new { section_id = purchases, entry_date = "2026-02-01", taxable_amount = 800, vat_nature = "N3.5" });

        var read = await world.Client.ReadDataAsync($"{PlafondRoot}/exporter?as_of=2026-03-31");
        var mobile = await world.Client.ReadDataAsync($"{PlafondRoot}/exporter?as_of=2026-03-31&mode=mobile_12_months");
        using var first = await world.Client.PostAsJsonAsync($"{PlafondRoot}/exporter/evaluate", new { as_of = "2026-03-31" });
        using var second = await world.Client.PostAsync(new Uri($"{PlafondRoot}/exporter/evaluate?as_of=2026-03-31", UriKind.Relative), content: null);
        var alerts = await world.Client.ReadDataAsync("/api/v1/alerts");

        Assert.Equal(("500.00", "800.00", "300.00", "exceeded", "2026-04-15"), (read.Text("plafond"), read.Text("used"), read.Text("excess"), read.Text("status"), read.Text("regularization_deadline")));
        Assert.Equal("M2026-03", mobile.Text("period_key"));
        Assert.Equal("2025-03-01", mobile.GetProperty("reference_period").Text("from"));
        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (first.StatusCode, second.StatusCode));
        Assert.Equal("Y2026", (await second.DataAsync()).Text("period_key"));
        var alert = Assert.Single(alerts.EnumerateArray());
        Assert.Equal("critical", alert.Text("severity"));
        Assert.Contains("[plafond:calendar_year:Y2026]", alert.Text("message"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task InvalidRequests_Return422()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvpInvalid");

        using var mode = await world.Client.GetAsync(new Uri($"{PlafondRoot}/exporter?mode=x", UriKind.Relative));
        using var date = await world.Client.GetAsync(new Uri($"{PlafondRoot}/exporter?as_of=31/03/2026", UriKind.Relative));
        using var evaluate = await world.Client.PostAsJsonAsync($"{PlafondRoot}/exporter/evaluate", new { mode = "x" });
        using var evaluateType = await world.Client.PostAsJsonAsync($"{PlafondRoot}/exporter/evaluate", new { as_of = "x" });
        using var year = await world.Client.GetAsync(new Uri($"{PlafondRoot}/monitor", UriKind.Relative));
        using var check = await world.Client.PostAsJsonAsync($"{PlafondRoot}/check", new { contact_id = "x", amount = 0 });
        using var reason = await world.Client.PostAsJsonAsync($"{PlafondRoot}/declarations/{Guid.CreateVersion7()}/revoke", new { reason = new string('x', 201) });

        Assert.All(new[] { mode, date, evaluate, evaluateType, year, check, reason }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        var keys = await UsTaxTestSupport.UsTaxErrorKeysAsync(check);
        Assert.Contains("contact_id", keys);
        Assert.Contains("date", keys);
        Assert.Contains("amount", keys);
    }
}
