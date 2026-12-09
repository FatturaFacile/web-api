// <copyright file="LedgerCountryReturnsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Xml.Linq;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.CountryReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerCountryReturnsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Ustva_FillsTheKennzahlenFromThePostedVatLines()
    {
        using var world = await factory.SeedVatWorldAsync("CrUstva");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m, 19m);
        _ = await factory.PostSaleAsync(world, "2026-03-20", 500m, 7m);
        _ = await factory.PostSaleAsync(world, "2026-04-02", 700m, 19m);
        _ = await factory.PostPurchaseAsync(world, "2026-03-12", 500m, 19m);

        using var response = await world.Client.GetAtAsync(UstvaRoot + March);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("DE", "ustva", "2026-03-01", "2026-03-31"), (data.GetProperty("country").GetString(), data.GetProperty("form").GetString(), data.GetProperty("from").GetString(), data.GetProperty("to").GetString()));
        Assert.Equal((1000d, 190d, 19d), (data.Box("81").GetProperty("base").GetDouble(), data.Amount("81"), data.Box("81").GetProperty("rate").GetDouble()));
        Assert.Equal((500d, 35d, 95d), (data.Box("86").GetProperty("base").GetDouble(), data.Amount("86"), data.Amount("66")));
        Assert.Equal((225d, 95d, 130d, 0d), (data.GetProperty("output_vat").GetDouble(), data.GetProperty("input_vat").GetDouble(), data.GetProperty("payable").GetDouble(), data.GetProperty("credit").GetDouble()));
        Assert.Equal(0, data.GetProperty("warnings").GetArrayLength());
    }

    [Fact]
    public async Task Ustva_SetsTheCreditAgainstThePrepayment()
    {
        using var world = await factory.SeedVatWorldAsync("CrUstvaCredit");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m, 19m);

        using var response = await world.Client.GetAtAsync(UstvaRoot + March + "&credit=30.50");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal((30.5d, 159.5d), (data.Amount("39"), data.Amount("83")));
        Assert.Equal((30.5d, 159.5d), (data.GetProperty("credit_brought_forward").GetDouble(), data.GetProperty("payable").GetDouble()));
    }

    [Fact]
    public async Task Ustva_WithoutVatSettingsOrStandardAccountsWarnsThatTheAccountsAreMissing()
    {
        using var world = await factory.SeedVatWorldAsync("CrUstvaNoSettings", configureSettings: false);
        await factory.SetTenantAsync(world.World.Tenant, "DE", null, null);
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m, 19m);

        using var response = await world.Client.GetAtAsync(UstvaRoot + March);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(0d, data.GetProperty("output_vat").GetDouble());
        Assert.Equal(1, data.GetProperty("warnings").GetArrayLength());
    }

    [Fact]
    public async Task UstvaExport_DownloadsTheReturnAsCsv()
    {
        using var world = await factory.SeedVatWorldAsync("CrUstvaCsv");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m, 19m);

        using var response = await world.Client.GetAtAsync(UstvaRoot + "/export" + March);
        var text = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("text/csv", "ustva-2026-03-01-2026-03-31.csv"), (response.Content.Headers.ContentType?.MediaType, response.Content.Headers.ContentDisposition?.FileName));
        Assert.Contains("no-store", response.Headers.CacheControl!.ToString(), StringComparison.Ordinal);
        Assert.StartsWith("code,description,rate,base,amount", text, StringComparison.Ordinal);
        Assert.Contains("\"81\",\"Taxable supplies at 19 percent: base and tax\",19.00,1000.00,190.00", text, StringComparison.Ordinal);
        Assert.Contains("payable,,,,190.00", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Modelo303_FillsTheCasillasAndExportsThem()
    {
        using var world = await factory.SeedVatWorldAsync("CrModelo303");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m, 21m);
        _ = await factory.PostSaleAsync(world, "2026-03-15", 200m, 10m);
        _ = await factory.PostPurchaseAsync(world, "2026-03-12", 500m, 21m);

        using var response = await world.Client.GetAtAsync(Modelo303Root + March + "&credit=10");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        using var export = await world.Client.GetAtAsync(Modelo303Root + "/export" + March);
        var text = await export.Content.ReadAsStringAsync();

        Assert.Equal(("ES", "modelo-303"), (data.GetProperty("country").GetString(), data.GetProperty("form").GetString()));
        Assert.Equal((1000d, 210d, 200d, 20d), (data.Amount("07"), data.Amount("09"), data.Amount("04"), data.Amount("06")));
        Assert.Equal((230d, 105d, 125d, 10d, 115d), (data.Amount("27"), data.Amount("29"), data.Amount("46"), data.Amount("67"), data.Amount("71")));
        Assert.Equal(115d, data.GetProperty("payable").GetDouble());
        Assert.Equal("modelo-303-2026-03-01-2026-03-31.csv", export.Content.Headers.ContentDisposition?.FileName);
        Assert.Contains("\"71\",", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Modelo390_SumsTheYearAndListsTheQuarters()
    {
        using var world = await factory.SeedVatWorldAsync("CrModelo390");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m, 21m);
        _ = await factory.PostSaleAsync(world, "2026-04-02", 500m, 21m);
        _ = await factory.PostPurchaseAsync(world, "2026-04-03", 200m, 21m);

        using var response = await world.Client.GetAtAsync(Modelo390Root + "?year=2026");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("modelo-390", "2026-01-01", "2026-12-31"), (data.GetProperty("form").GetString(), data.GetProperty("from").GetString(), data.GetProperty("to").GetString()));
        Assert.Equal((315d, 42d), (data.Amount("09"), data.Amount("29")));
        Assert.Equal([210d, 63d, 0d, 0d], new[] { "T1", "T2", "T3", "T4" }.Select(code => data.Amount(code)));
        Assert.Equal(273d, data.GetProperty("payable").GetDouble());
    }

    [Fact]
    public async Task Ca3_FillsTheLinesAndExportsThem()
    {
        using var world = await factory.SeedVatWorldAsync("CrCa3");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m, 20m);
        _ = await factory.PostPurchaseAsync(world, "2026-03-12", 500m, 20m);

        using var response = await world.Client.GetAtAsync(Ca3Root + March + "&credit=20");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        using var export = await world.Client.GetAtAsync(Ca3Root + "/export" + March);

        Assert.Equal(("FR", "ca3"), (data.GetProperty("country").GetString(), data.GetProperty("form").GetString()));
        Assert.Equal((1000d, 1000d, 200d), (data.Amount("01"), data.Box("08").GetProperty("base").GetDouble(), data.Amount("08")));
        Assert.Equal((200d, 100d, 20d, 120d, 80d), (data.Amount("16"), data.Amount("19"), data.Amount("22"), data.Amount("23"), data.Amount("28")));
        Assert.Equal(80d, data.GetProperty("payable").GetDouble());
        Assert.Equal(HttpStatusCode.OK, export.StatusCode);
        Assert.Equal("ca3-2026-03-01-2026-03-31.csv", export.Content.Headers.ContentDisposition?.FileName);
    }

    [Fact]
    public async Task Returns_OnlyUseTheLinesOfTheTenant()
    {
        using var world = await factory.SeedVatWorldAsync("CrIsolation");
        using var other = await factory.SeedVatWorldAsync("CrIsolationOther");
        _ = await factory.PostSaleAsync(other, "2026-03-10", 1000m, 21m);

        using var response = await world.Client.GetAtAsync(Modelo303Root + March);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal((0d, 0d), (data.GetProperty("output_vat").GetDouble(), data.GetProperty("payable").GetDouble()));
    }

    [Theory]
    [InlineData("/de/ustva", "", "from,to")]
    [InlineData("/de/ustva", "?from=2026-03-01", "to")]
    [InlineData("/de/ustva/export", "?from=2026-03-31&to=2026-03-01", "to")]
    [InlineData("/es/modelo-303", "?from=01/03/2026&to=2026-03-31", "from")]
    [InlineData("/es/modelo-303/export", "?from=2026-03-01&to=2026-03-31&credit=-5", "credit")]
    [InlineData("/es/modelo-303", "?from=2026-03-01&to=2026-03-31&credit=abc", "credit")]
    [InlineData("/es/modelo-390", "", "year")]
    [InlineData("/es/modelo-390", "?year=1999", "year")]
    [InlineData("/es/modelo-390", "?year=abc", "year")]
    [InlineData("/fr/ca3", "", "from,to")]
    [InlineData("/fr/ca3/export", "?from=2026-03-01", "to")]
    [InlineData("/de/datev/export", "", "from,to")]
    [InlineData("/de/datev/export", "?from=2026-03-01&to=2026-03-31&consultant_number=0", "consultant_number")]
    [InlineData("/de/datev/export", "?from=2026-03-01&to=2026-03-31&client_number=100000", "client_number")]
    [InlineData("/de/datev/export", "?from=2026-03-01&to=2026-03-31&account_length=3", "account_length")]
    [InlineData("/sii/issued/export", "", "from,to")]
    [InlineData("/sii/received/export", "?from=2026-03-31&to=2026-03-01", "to")]
    public async Task Requests_RejectInvalidInputWith422(string path, string query, string fields)
    {
        using var world = await factory.SeedVatWorldAsync("CrInvalid" + Math.Abs((path + query).GetHashCode(StringComparison.Ordinal)).ToString(CultureInfo.InvariantCulture));

        using var response = await world.Client.GetAtAsync(LedgerTestSupport.Root + path + query);
        var keys = (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(fields.Split(','), keys);
    }

    [Fact]
    public async Task Datev_ExportsTheJournalLinesAsABookingBatch()
    {
        using var world = await factory.SeedVatWorldAsync("CrDatev");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m);
        _ = await factory.PostSaleAsync(world, "2026-04-02", 700m);

        using var response = await world.Client.GetAtAsync(DatevRoot + March + "&consultant_number=4711&client_number=22&account_length=6");
        var bytes = await response.Content.ReadAsByteArrayAsync();
        var rows = Encoding.Latin1.GetString(bytes).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        var cells = rows.Skip(2).Select(r => r.Split(';')).ToList();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("EXTF_Buchungsstapel_20260301_20260331.csv", response.Content.Headers.ContentDisposition?.FileName);
        Assert.Contains("no-store", response.Headers.CacheControl!.ToString(), StringComparison.Ordinal);
        Assert.StartsWith("\"EXTF\";510;21;\"Buchungsstapel\";12;", rows[0], StringComparison.Ordinal);
        Assert.Contains(";4711;22;20260101;6;20260301;20260331;", rows[0], StringComparison.Ordinal);
        Assert.Equal([("1220,00", "S", "110000", "400000"), ("1000,00", "H", "400000", "110000"), ("220,00", "H", "220000", "110000")], cells.Select(c => (c[0], c[1], c[6], c[7])));
        Assert.All(cells, c => Assert.Equal("1003", c[9]));
    }

    [Fact]
    public async Task Datev_OfAnEmptyPeriodWritesOnlyTheHeader()
    {
        using var world = await factory.SeedVatWorldAsync("CrDatevEmpty");

        using var response = await world.Client.GetAtAsync(DatevRoot + March);
        var rows = (await response.Content.ReadAsStringAsync()).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, rows.Length);
        Assert.Contains(";1001;1;20260101;4;", rows[0], StringComparison.Ordinal);
    }

    [Fact]
    public async Task Sii_ExportsTheIssuedAndTheReceivedBooks()
    {
        using var world = await factory.SeedVatWorldAsync("CrSii");
        await factory.SetTenantAsync(world.World.Tenant, "ES", null, "ESB12345678");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m, 21m);
        _ = await factory.PostPurchaseAsync(world, "2026-03-12", 500m, 21m);

        using var issued = await world.Client.GetAtAsync(SiiRoot + "/issued/export" + March);
        using var received = await world.Client.GetAtAsync(SiiRoot + "/received/export" + March);
        var issuedRoot = XDocument.Parse(await issued.Content.ReadAsStringAsync()).Root!;
        var receivedRoot = XDocument.Parse(await received.Content.ReadAsStringAsync()).Root!;

        Assert.Equal(HttpStatusCode.OK, issued.StatusCode);
        Assert.Equal(("application/xml", "sii-issued-2026-03-01-2026-03-31.xml"), (issued.Content.Headers.ContentType?.MediaType, issued.Content.Headers.ContentDisposition?.FileName));
        Assert.Equal("B12345678", issuedRoot.Element("Cabecera")!.Element("Titular")!.Element("NIF")!.Value);
        Assert.Equal("210.00", issuedRoot.Element("RegistroLRFacturasEmitidas")!.Element("DesgloseIVA")!.Element("DetalleIVA")!.Element("CuotaRepercutida")!.Value);
        Assert.Equal("SuministroLRFacturasRecibidas", receivedRoot.Name.LocalName);
        Assert.Equal("105.00", receivedRoot.Element("RegistroLRFacturasRecibidas")!.Element("DesgloseIVA")!.Element("DetalleIVA")!.Element("CuotaSoportada")!.Value);
    }

    [Fact]
    public async Task Sii_AnUnknownBookIsNotFound()
    {
        using var world = await factory.SeedVatWorldAsync("CrSiiUnknown");

        using var response = await world.Client.GetAtAsync(SiiRoot + "/cash/export" + March);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Sii_DoesNotListTheLinesOfAnotherTenant()
    {
        using var world = await factory.SeedVatWorldAsync("CrSiiIsolation");
        using var other = await factory.SeedVatWorldAsync("CrSiiIsolationOther");
        _ = await factory.PostSaleAsync(other, "2026-03-10", 1000m, 21m);

        using var response = await world.Client.GetAtAsync(SiiRoot + "/issued/export" + March);
        var root = XDocument.Parse(await response.Content.ReadAsStringAsync()).Root!;

        Assert.Null(root.Element("RegistroLRFacturasEmitidas"));
    }

    [Fact]
    public async Task Reads_HonourAnIdempotencyKeyHeaderLikeAnyOtherRequest()
    {
        using var world = await factory.SeedVatWorldAsync("CrIdempotency");
        _ = await factory.PostSaleAsync(world, "2026-03-10", 1000m, 19m);
        using var first = new HttpRequestMessage(HttpMethod.Get, UstvaRoot + March);
        first.Headers.Add("Idempotency-Key", "ustva-read-1");
        using var second = new HttpRequestMessage(HttpMethod.Get, UstvaRoot + March);
        second.Headers.Add("Idempotency-Key", "ustva-read-1");

        using var one = await world.Client.SendAsync(first);
        using var two = await world.Client.SendAsync(second);

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (one.StatusCode, two.StatusCode));
        Assert.Equal(190d, (await two.ReadJsonAsync()).GetProperty("data").Amount("81"));
    }
}
