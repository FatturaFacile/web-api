// <copyright file="TaxEndpointsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ItalianTaxTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP tests of the /api/v1/tax endpoints.
/// </summary>
/// <param name="factory">The factory.</param>
public sealed class TaxEndpointsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly object[] Items = [new { quantity = 2, unit_price = 500, tax_rate = 22 }];

    [Fact]
    public async Task EnasarcoStatus_SumsTheInvoicesOfTheTenant()
    {
        using var world = await factory.SeedItalianTaxWorldAsync("TaxEnasarco");
        using var other = await factory.SeedItalianTaxWorldAsync("TaxEnasarcoOther");

        var status = await world.Client.ReadDataAsync($"{TaxRoot}/enasarco/status?contact_id={world.Contact}&year=2025");
        using var foreign = await other.Client.GetAsync($"{TaxRoot}/enasarco/status?contact_id={world.Contact}&year=2025");
        using var missing = await world.Client.GetAsync($"{TaxRoot}/enasarco/status?contact_id={world.Contact}&year=2020");
        using var invalid = await world.Client.GetAsync($"{TaxRoot}/enasarco/status?contact_id=x");

        Assert.Equal(("8.75", "1000.00", "27000.00", "87.50", "351.50"), (status.Text("rate"), status.Text("ytd_commissions"), status.Text("remaining_cap"), status.Text("ytd_contributions"), status.Text("shortfall")));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, HttpStatusCode.UnprocessableEntity, HttpStatusCode.UnprocessableEntity), (foreign.StatusCode, missing.StatusCode, invalid.StatusCode));
        Assert.Equal("enasarco_rate_not_configured", (await missing.ReadJsonAsync()).Code());
    }

    [Fact]
    public async Task Preview_ComputesTheFigures()
    {
        using var world = await factory.SeedItalianTaxWorldAsync("TaxPreview");

        using var response = await world.Client.PostAsJsonAsync($"{TaxRoot}/preview", new
        {
            contact_id = world.Contact,
            date = "2025-06-01",
            items = Items,
            fund = new { type = "TC22", percent = 4 },
            withholding = new { type = "RT01", reason = "A", rate = 20 },
            enasarco = new { enabled = true },
        });
        using var empty = await world.Client.PostAsJsonAsync($"{TaxRoot}/preview", new { });
        using var contact = await world.Client.PostAsJsonAsync($"{TaxRoot}/preview", new { items = Items, enasarco = new { enabled = true } });
        using var rule = await world.Client.PostAsJsonAsync($"{TaxRoot}/preview", new { items = Items, split_payment = true, reverse_charge = true });
        using var types = await world.Client.PostAsJsonAsync($"{TaxRoot}/preview", new { items = new[] { new { quantity = "x", unit_price = 1, tax_rate = 1 } } });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = await response.DataAsync();
        var totals = data.GetProperty("totals");
        Assert.Equal(("1000.00", "40.00", "228.80", "200.00", "351.50"), (totals.Text("net"), totals.Text("fund"), totals.Text("vat"), totals.Text("withholding"), totals.Text("enasarco")));
        Assert.Equal("717.30", totals.Text("due"));
        Assert.Equal("1000.00", data.GetProperty("enasarco").Text("ytd_commissions"));
        Assert.Contains("items", await UsTaxTestSupport.UsTaxErrorKeysAsync(empty));
        Assert.Contains("contact_id", await UsTaxTestSupport.UsTaxErrorKeysAsync(contact));
        Assert.Contains("items.0.quantity", await UsTaxTestSupport.UsTaxErrorKeysAsync(types));
        Assert.Equal("split_payment_incompatible", (await rule.ReadJsonAsync()).Code());
    }

    [Fact]
    public async Task Reports_AreReturnedAsJsonAndCsv()
    {
        using var world = await factory.SeedItalianTaxWorldAsync("TaxReports");

        var stamp = await world.Client.ReadDataAsync($"{TaxRoot}/stamp-duty/quarterly?year=2025&quarter=1");
        using var stampCsv = await world.Client.GetAsync($"{TaxRoot}/stamp-duty/quarterly?year=2025&quarter=1&format=csv");
        using var badQuarter = await world.Client.GetAsync($"{TaxRoot}/stamp-duty/quarterly?year=2025&quarter=5");
        var withholding = await world.Client.ReadDataAsync($"{TaxRoot}/withholdings/report?year=2025");
        using var withholdingCsv = await world.Client.GetAsync($"{TaxRoot}/withholdings/report?year=2025&format=csv");
        using var noYear = await world.Client.GetAsync($"{TaxRoot}/withholdings/report");

        Assert.Equal((1, "2.00", "2521"), (stamp.GetProperty("count").GetInt32(), stamp.Text("total_amount"), stamp.GetProperty("f24").Text("tributo")));
        Assert.Equal(("text/csv", "stamp-duty-2025-Q1.csv"), (stampCsv.Content.Headers.ContentType!.MediaType, stampCsv.Content.Headers.ContentDisposition!.FileName));
        Assert.Equal("200.00", withholding.GetProperty("totals").Text("withheld"));
        Assert.Equal("withholdings-2025.csv", withholdingCsv.Content.Headers.ContentDisposition!.FileName);
        Assert.Equal((HttpStatusCode.UnprocessableEntity, HttpStatusCode.UnprocessableEntity), (badQuarter.StatusCode, noYear.StatusCode));
    }
}
