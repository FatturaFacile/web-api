// <copyright file="PagoPaReceiptsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The telematic receipts (RT) of PagoPA, over HTTP: how a payment is applied, and what is refused.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PagoPaReceiptsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Receipts = PagoPaSettlementTestSupport.Receipts;
    private const string Positions = PagoPaTestSupport.Root + "/debt-positions";

    /// <summary>A receipt is applied to the debt position that carries its identifier, once, however many times it is sent.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Ingest_AppliesThePaymentOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaReceipt");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var position = await client.CreatePositionAsync(config);
        var body = PagoPaSettlementTestSupport.ReceiptBody(config, position.GetProperty("iuv").GetString()!, 12200);

        using var first = await client.PostJsonAsync(Receipts, body);
        using var second = await client.PostJsonAsync(Receipts, body);
        using var shown = await client.GetAtAsync($"{Positions}/{position.Id()}");
        using var listed = await client.GetAtAsync(Receipts);

        var receipt = await first.HubDataAsync(HttpStatusCode.Created);
        Assert.Equal(position.Id(), receipt.GetProperty("debt_position_id").GetString());
        Assert.Equal(position.GetProperty("iuv").GetString(), receipt.GetProperty("iuv").GetString());
        Assert.Equal("CCP-1", receipt.GetProperty("ccp").GetString());
        Assert.Equal(position.GetProperty("notice_number").GetString(), receipt.GetProperty("notice_number").GetString());
        Assert.Equal("PSP1", receipt.GetProperty("psp_id").GetString());
        Assert.Equal("Bank", receipt.GetProperty("psp_name").GetString());
        Assert.Equal(12200, receipt.GetProperty("paid_amount_cents").GetInt64());
        Assert.Equal(25, receipt.GetProperty("fee_cents").GetInt64());
        Assert.StartsWith("2026-05-04T10:00:00", receipt.GetProperty("payment_timestamp").GetString(), StringComparison.Ordinal);
        Assert.Equal(JsonValueKind.Null, receipt.GetProperty("ledger_entry_id").ValueKind);
        Assert.Equal("matched", receipt.GetProperty("reconciliation_status").GetString());
        Assert.Equal(receipt.Id(), (await second.HubDataAsync(HttpStatusCode.Created)).Id());
        var paid = await shown.HubDataAsync();
        Assert.Equal(12200, paid.GetProperty("paid_amount_cents").GetInt64());
        Assert.Equal("paid_rt", paid.GetProperty("payment_status").GetString());
        Assert.Single((await listed.HubDataAsync()).EnumerateArray());
    }

    /// <summary>A payment of part of the amount leaves the position partly paid, and the receipts of the installments close the plan one by one.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Ingest_FollowsPartialPaymentsAndInstallments()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaReceiptPlan");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var partly = await client.CreatePositionAsync(config);
        var plan = await client.CreatePositionAsync(config, body =>
        {
            body["amount_cents"] = 10000;
            body["installments"] = new object[]
            {
                new { amount_cents = 4000, due_date = "2026-07-31" },
                new { amount_cents = 6000, due_date = "2026-08-31" },
            };
        });
        var installments = plan.GetProperty("installments");

        using var half = await client.PostJsonAsync(Receipts, PagoPaSettlementTestSupport.ReceiptBody(config, partly.GetProperty("iuv").GetString()!, 5000));
        using var firstInstallment = await client.PostJsonAsync(Receipts, PagoPaSettlementTestSupport.ReceiptBody(config, installments[0].GetProperty("iuv").GetString()!, 4000));
        using var afterFirst = await client.GetAtAsync($"{Positions}/{plan.Id()}");
        using var secondInstallment = await client.PostJsonAsync(Receipts, PagoPaSettlementTestSupport.ReceiptBody(config, installments[1].GetProperty("iuv").GetString()!, 6000));
        using var afterSecond = await client.GetAtAsync($"{Positions}/{plan.Id()}");
        using var halfShown = await client.GetAtAsync($"{Positions}/{partly.Id()}");

        Assert.Equal("discrepancy", (await half.HubDataAsync(HttpStatusCode.Created)).GetProperty("reconciliation_status").GetString());
        var receipt = await firstInstallment.HubDataAsync(HttpStatusCode.Created);
        Assert.Equal(plan.Id(), receipt.GetProperty("debt_position_id").GetString());
        _ = await secondInstallment.HubDataAsync(HttpStatusCode.Created);
        Assert.Equal("partially_paid", (await halfShown.HubDataAsync()).GetProperty("payment_status").GetString());
        var first = await afterFirst.HubDataAsync();
        Assert.Equal("partially_paid", first.GetProperty("payment_status").GetString());
        Assert.Equal(["paid", "unpaid"], first.GetProperty("installments").EnumerateArray().Select(i => i.GetProperty("status").GetString()));
        var second = await afterSecond.HubDataAsync();
        Assert.Equal("paid_rt", second.GetProperty("payment_status").GetString());
        Assert.Equal(10000, second.GetProperty("paid_amount_cents").GetInt64());
        Assert.Equal(["paid", "paid"], second.GetProperty("installments").EnumerateArray().Select(i => i.GetProperty("status").GetString()));
    }

    /// <summary>A collection of a position of an invoice is booked on the invoice, and a second payment of a settled position is kept for review.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Ingest_BooksTheCollectionOnTheInvoice()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaReceiptBooked");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SRL");
        var config = await client.CreateConfigAsync();
        var invoice = await client.CreateInvoiceAsync(customer);
        using var created = await client.PostJsonAsync(Positions, new { config_id = config, invoice_id = invoice.Id() });
        var position = await created.HubDataAsync(HttpStatusCode.Created);
        var iuv = position.GetProperty("iuv").GetString()!;

        using var first = await client.PostJsonAsync(Receipts, PagoPaSettlementTestSupport.ReceiptBody(config, iuv, 12200));
        using var second = await client.PostJsonAsync(Receipts, PagoPaSettlementTestSupport.ReceiptBody(config, iuv, 12200, "CCP-2"));
        using var shown = await client.GetAtAsync($"{Positions}/{position.Id()}");

        Assert.Equal("matched", (await first.HubDataAsync(HttpStatusCode.Created)).GetProperty("reconciliation_status").GetString());
        Assert.Equal("discrepancy", (await second.HubDataAsync(HttpStatusCode.Created)).GetProperty("reconciliation_status").GetString());
        Assert.Equal(12200, (await shown.HubDataAsync()).GetProperty("paid_amount_cents").GetInt64());
        var booked = Assert.Single(await factory.InGlobalScopeAsync(ctx => ctx.Set<InvoicePayment>().IgnoreQueryFilters().AsNoTracking().Where(p => p.InvoiceId == Guid.Parse(invoice.Id())).ToListAsync()));
        Assert.Equal(122m, booked.Amount);
        Assert.Equal("pagopa", booked.PaymentMethod);
    }

    /// <summary>A receipt nobody owns is kept as unmatched, and a position of another configuration is not touched by it.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Ingest_KeepsAReceiptNobodyOwns()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaReceiptUnmatched");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var other = await client.CreateConfigAsync(body => body["station_id"] = "STATION02");
        var position = await client.CreatePositionAsync(other);

        using var unknown = await client.PostJsonAsync(Receipts, PagoPaSettlementTestSupport.ReceiptBody(config, "UNKNOWNIUV1", 100));
        using var foreign = await client.PostJsonAsync(Receipts, PagoPaSettlementTestSupport.ReceiptBody(config, position.GetProperty("iuv").GetString()!, 12200));
        using var shown = await client.GetAtAsync($"{Positions}/{position.Id()}");

        var receipt = await unknown.HubDataAsync(HttpStatusCode.Created);
        Assert.Equal("unmatched", receipt.GetProperty("reconciliation_status").GetString());
        Assert.Equal(JsonValueKind.Null, receipt.GetProperty("debt_position_id").ValueKind);
        Assert.Equal("unmatched", (await foreign.HubDataAsync(HttpStatusCode.Created)).GetProperty("reconciliation_status").GetString());
        var untouched = await shown.HubDataAsync();
        Assert.Equal(0, untouched.GetProperty("paid_amount_cents").GetInt64());
        Assert.Equal("unpaid", untouched.GetProperty("payment_status").GetString());
    }

    /// <summary>A receipt in XML is read, and so is one sent as the file of a multipart form.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Ingest_ReadsXmlAndFiles()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaReceiptFile");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var typed = await client.CreatePositionAsync(config);
        var uploaded = await client.CreatePositionAsync(config);
        var xml = Xml(typed.GetProperty("iuv").GetString()!, typed.GetProperty("notice_number").GetString()!, "122,00");

        using var asXml = await client.PostJsonAsync(Receipts, new { config_id = config, payload = xml });
        using var form = new MultipartFormDataContent
        {
            { new StringContent(config), "config_id" },
            { new StringContent(Xml(uploaded.GetProperty("iuv").GetString()!, uploaded.GetProperty("notice_number").GetString()!, "122.00"), Encoding.UTF8, "application/xml"), "file", "rt.xml" },
        };
        using var asFile = await client.PostAsync(new Uri(Receipts, UriKind.Relative), form);

        var typedReceipt = await asXml.HubDataAsync(HttpStatusCode.Created);
        Assert.Equal(typed.Id(), typedReceipt.GetProperty("debt_position_id").GetString());
        Assert.Equal(12200, typedReceipt.GetProperty("paid_amount_cents").GetInt64());
        Assert.Equal(150, typedReceipt.GetProperty("fee_cents").GetInt64());
        Assert.Equal("APP", typedReceipt.GetProperty("payment_channel").GetString());
        Assert.Equal(uploaded.Id(), (await asFile.HubDataAsync(HttpStatusCode.Created)).GetProperty("debt_position_id").GetString());
    }

    /// <summary>What is not a receipt, a file that is too large or of another type, and a configuration of another company are refused with the field to blame.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Ingest_ValidatesTheRequest()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaReceiptInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        using var wrongType = new MultipartFormDataContent
        {
            { new StringContent(config), "config_id" },
            { new StringContent("{}"), "file", "rt.pdf" },
        };
        using var tooLarge = new MultipartFormDataContent
        {
            { new StringContent(config), "config_id" },
            { new ByteArrayContent(new byte[(5120 * 1024) + 1]), "file", "rt.xml" },
        };

        using var empty = await client.PostJsonAsync(Receipts, new { });
        using var badFormat = await client.PostJsonAsync(Receipts, new { config_id = config, format = "csv", payload = "{}" });
        using var typed = await client.PostJsonAsync(Receipts, new { config_id = 5, payload = 7 });
        using var unknownConfig = await client.PostJsonAsync(Receipts, new { config_id = Guid.NewGuid(), payload = "{}" });
        using var notAReceipt = await client.PostJsonAsync(Receipts, new { config_id = config, payload = /*lang=json,strict*/ """{"iuv":"I1"}""" });
        using var broken = await client.PostJsonAsync(Receipts, new { config_id = config, format = "json", payload = "{broken" });
        using var big = await client.PostJsonAsync(Receipts, new { config_id = config, payload = new string('x', 2_000_001) });
        using var typeResponse = await client.PostAsync(new Uri(Receipts, UriKind.Relative), wrongType);
        using var sizeResponse = await client.PostAsync(new Uri(Receipts, UriKind.Relative), tooLarge);

        Assert.Equal(["config_id", "payload"], await Fields(empty));
        Assert.Equal(["format"], await Fields(badFormat));
        Assert.Equal(["config_id", "payload"], await Fields(typed));
        Assert.Equal(["config_id"], await Fields(unknownConfig));
        Assert.Equal(["payload"], await Fields(notAReceipt));
        Assert.Equal(["payload"], await Fields(broken));
        Assert.Equal(["payload"], await Fields(big));
        Assert.Equal(["file"], await Fields(typeResponse));
        Assert.Equal(["file"], await Fields(sizeResponse));
    }

    /// <summary>The routes need the PagoPA module and a signed in user, and the receipts of another company are not seen.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Receipts_NeedTheModuleAndStayInTheCompany()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaReceiptAccess");
        var stranger = await factory.SeedInvoicingWorldAsync("PagoPaReceiptStranger");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var other = await factory.CreateBearerClientAsync(stranger.OwnerEmail);
        var config = await owner.CreateConfigAsync();
        var position = await owner.CreatePositionAsync(config);
        using var ingested = await owner.PostJsonAsync(Receipts, PagoPaSettlementTestSupport.ReceiptBody(config, position.GetProperty("iuv").GetString()!, 100));
        _ = await ingested.HubDataAsync(HttpStatusCode.Created);
        using var denied = await factory.CreateBearerClientAsync(await factory.AddPagoPaDeniedMemberAsync(world.Tenant));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var deniedList = await denied.GetAtAsync(Receipts);
        using var deniedIngest = await denied.PostJsonAsync(Receipts, PagoPaSettlementTestSupport.ReceiptBody(config, "I1", 100));
        using var anonymousList = await anonymous.GetAtAsync(Receipts);
        using var strangerList = await other.GetAtAsync(Receipts);
        using var strangerIngest = await other.PostJsonAsync(Receipts, PagoPaSettlementTestSupport.ReceiptBody(config, position.GetProperty("iuv").GetString()!, 100));

        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedIngest.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Empty((await strangerList.HubDataAsync()).EnumerateArray());
        Assert.Equal(["config_id"], await Fields(strangerIngest));
    }

    private static async Task<string[]> Fields(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var body = await response.ReadJsonAsync();
        return [.. body.GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];
    }

    private static string Xml(string iuv, string notice, string amount) =>
        "<paaSILInviaRT><identificativoUnivocoVersamento>" + iuv + "</identificativoUnivocoVersamento><codiceContestoPagamento>CCP-X</codiceContestoPagamento>"
        + "<numeroAvviso>" + notice + "</numeroAvviso><identificativoPSP>PSP1</identificativoPSP><canalePagamento>APP</canalePagamento>"
        + "<importoTotalePagato>" + amount + "</importoTotalePagato><commissioniApplicatePSP>1,50</commissioniApplicatePSP>"
        + "<dataOraMessaggioRicevuta>2026-05-04T10:00:00Z</dataOraMessaggioRicevuta></paaSILInviaRT>";
}
