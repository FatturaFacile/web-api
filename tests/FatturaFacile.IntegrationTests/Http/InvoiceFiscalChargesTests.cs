// <copyright file="InvoiceFiscalChargesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoiceFiscalChargesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("77.47", false, "77.47")]
    [InlineData("77.48", true, "79.48")]
    public async Task Create_AddsTheStampDutyAboveTheThreshold(string net, bool due, string gross)
    {
        var (world, client) = await ArrangeAsync("Bollo" + net);
        using var owner = client;

        var invoice = await owner.CreateInvoiceAsync(Body(world.Customer, decimal.Parse(net, System.Globalization.CultureInfo.InvariantCulture), 0m, vatNature: "N2.2"));

        Assert.Equal(
            (due, gross, gross),
            (invoice.GetProperty("stamp_duty_applied").GetBoolean(), invoice.GetProperty("total_gross").GetString(), invoice.GetProperty("amount_due").GetString()));
    }

    [Fact]
    public async Task Create_WritesTheStampDutyInTheInstallmentsAndTheSdiFile()
    {
        var (world, client) = await ArrangeAsync("BolloXml");
        using var owner = client;
        var invoice = await owner.CreateInvoiceAsync(Body(world.Customer, 500m, 0m, vatNature: "N2.2"));

        var installments = await owner.InstallmentsOkAsync(invoice.Id());
        var xml = await XmlAsync(owner, invoice.Id());

        Assert.Contains("\"502.00\"", installments.GetRawText(), StringComparison.Ordinal);
        Assert.Contains("<ImportoBollo>2.00</ImportoBollo>", xml, StringComparison.Ordinal);
        Assert.Contains("<ImportoTotaleDocumento>502.00</ImportoTotaleDocumento>", xml, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Create_ComputesEnasarco_AndTakesTheShareBackOnTheCreditNote()
    {
        var (world, client) = await ArrangeAsync("Enasarco");
        using var owner = client;

        var invoice = await owner.CreateInvoiceAsync(Body(world.Customer, 20_000m, 22m, agent: "single_mandate"));
        var next = await owner.CreateInvoiceAsync(Body(world.Customer, 30_000m, 22m, agent: "single_mandate"));
        var credit = await owner.CreateInvoiceAsync(Body(world.Customer, 10_000m, 22m, related: invoice.Id()));
        var xml = await XmlAsync(owner, invoice.Id());

        Assert.Equal(("20000.00", "1750.00", "22650.00"), Figures(invoice));
        Assert.Equal(("26000.00", "2275.00", "34325.00"), Figures(next));
        Assert.Equal(("10000.00", "875.00", "11325.00"), Figures(credit));
        Assert.Contains("<TipoRitenuta>RT04</TipoRitenuta>", xml, StringComparison.Ordinal);
        Assert.Contains("<CausalePagamento>Q</CausalePagamento>", xml, StringComparison.Ordinal);
        Assert.Contains("<ImportoPagamento>22650.00</ImportoPagamento>", xml, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Create_RefusesAnEnasarcoYearWithoutParameters()
    {
        var (world, client) = await ArrangeAsync("EnasarcoYear");
        using var owner = client;

        using var response = await owner.PostAsJsonAsync(InvoicesTestSupport.Root, Body(world.Customer, 100m, 22m, agent: "single_mandate", date: "2030-01-10"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("invoice"));
    }

    private static (string? Base, string? Amount, string? Due) Figures(JsonElement invoice) =>
        (invoice.GetProperty("enasarco_base").GetString(), invoice.GetProperty("enasarco_amount").GetString(), invoice.GetProperty("amount_due").GetString());

    private static object Body(
        Guid contact,
        decimal net,
        decimal rate,
        string? vatNature = null,
        string? agent = null,
        string? related = null,
        string date = "2026-03-01") => new
        {
            contact_id = contact,
            invoice_type = related is null ? "standard" : "credit_note",
            related_invoice_id = related,
            date,
            currency = "EUR",
            exchange_rate = 1m,
            jurisdiction = "IT",
            vat_nature = vatNature,
            enasarco_enabled = agent is null ? (bool?)null : true,
            enasarco_agent_type = agent,
            items = new[] { new { description = "Service", quantity = 1m, unit_price = net, tax_rate = rate } },
        };

    private static async Task<string> XmlAsync(HttpClient client, string invoiceId)
    {
        var root = $"{SdiTestSupport.SdiRoot}/invoices/{invoiceId}";
        using var generated = await client.PostAsJsonAsync(root + "/generate-xml", new { });
        Assert.Equal(HttpStatusCode.OK, generated.StatusCode);
        using var download = await client.GetAtAsync(root + "/download-xml");
        return await download.Content.ReadAsStringAsync();
    }

    private async Task<(SdiWorld World, HttpClient Client)> ArrangeAsync(string label)
    {
        var world = await factory.SeedSdiWorldAsync(label);
        return (world, await factory.CreateBearerClientAsync(world.OwnerEmail));
    }
}
