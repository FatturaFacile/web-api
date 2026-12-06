// <copyright file="PassiveInvoiceQrBillTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PassiveInvoiceQrBillTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = PurchasesTestSupport.PassiveInvoicesRoot + "/scan-qr-bill";

    [Fact]
    public async Task Scan_RecordsAQrReferenceBillAndReportsADuplicateOnTheSecondScan()
    {
        var world = await factory.SeedPurchasesWorldAsync("QrScan");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var payload = QrBillTestPayload.Build();

        using var first = await client.PostAsJsonAsync(Path, new { qr_payload = payload, total_tax = 100m, exchange_rate = 1.05m });
        using var second = await client.PostAsJsonAsync(Path, new { qr_payload = payload, total_tax = 100m, exchange_rate = 1.05m });
        var data = (await first.ReadJsonAsync()).GetProperty("data");
        var replay = (await second.ReadJsonAsync()).GetProperty("data");
        var invoice = await client.GetDataAsync($"{PurchasesTestSupport.SupplierInvoicesRoot}/{data.Id()}");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.False(data.GetProperty("duplicate").GetBoolean());
        Assert.Equal("Robert Schneider AG", data.GetProperty("creditor").GetString());
        Assert.Equal(QrBillTestPayload.QrIban, data.GetProperty("qr_iban").GetString());
        Assert.True(data.GetProperty("is_qr_iban").GetBoolean());
        Assert.Equal("QRR", data.GetProperty("reference_type").GetString());
        Assert.Equal(QrBillTestPayload.QrReference, data.GetProperty("reference").GetString());
        Assert.Equal(1949.75m, data.GetProperty("amount").AsDecimal());
        Assert.Equal("CHF", data.GetProperty("currency").GetString());
        Assert.Equal("QR-" + QrBillTestPayload.QrReference, invoice.GetProperty("invoice_number").GetString());
        Assert.Equal(1849.75m, invoice.GetProperty("total_net").AsDecimal());
        Assert.Equal(100m, invoice.GetProperty("total_tax").AsDecimal());
        Assert.Equal(1.05m, invoice.GetProperty("exchange_rate").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.True(replay.GetProperty("duplicate").GetBoolean());
        Assert.Equal(data.Id(), replay.Id());
    }

    [Fact]
    public async Task Scan_RecordsCreditorReferenceAndReferencelessBills_ReusingTheCreditorAsSupplier()
    {
        var world = await factory.SeedPurchasesWorldAsync("QrKinds");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var scor = QrBillTestPayload.Build(new QrBillSpec { Iban = QrBillTestPayload.ClassicIban, ReferenceType = "SCOR", Reference = QrBillTestPayload.CreditorReference });
        var none = QrBillTestPayload.Build(new QrBillSpec { Iban = QrBillTestPayload.ClassicIban, ReferenceType = "NON", Reference = string.Empty, Amount = string.Empty, Country = "Switzerland" });

        using var scorResponse = await client.PostAsJsonAsync(Path, new { qr_payload = scor });
        using var noneResponse = await client.PostAsJsonAsync(Path, new { qr_payload = none });
        var scorData = (await scorResponse.ReadJsonAsync()).GetProperty("data");
        var noneData = (await noneResponse.ReadJsonAsync()).GetProperty("data");
        var invoices = await client.GetDataAsync(PurchasesTestSupport.PassiveInvoicesRoot);

        Assert.Equal(HttpStatusCode.Created, scorResponse.StatusCode);
        Assert.Equal("SCOR", scorData.GetProperty("reference_type").GetString());
        Assert.False(scorData.GetProperty("is_qr_iban").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, noneResponse.StatusCode);
        Assert.Equal("NON", noneData.GetProperty("reference_type").GetString());
        Assert.Equal(0m, noneData.GetProperty("amount").AsDecimal());
        Assert.Equal(2, invoices.GetArrayLength());
        var suppliers = invoices.EnumerateArray().Select(row => row.GetProperty("supplier_id").GetString()).Distinct(StringComparer.Ordinal).ToList();
        Assert.Single(suppliers);
    }

    [Theory]
    [InlineData("not a swiss qr bill")]
    [InlineData("version")]
    [InlineData("mismatch-classic-with-qrr")]
    [InlineData("mismatch-qr-iban-with-scor")]
    [InlineData("bad-qr-reference")]
    [InlineData("bad-creditor-reference")]
    [InlineData("amount")]
    [InlineData("currency")]
    [InlineData("trailer")]
    [InlineData("creditor")]
    [InlineData("reference-type")]
    public async Task Scan_RefusesPayloadsThatBreakTheStandard(string kind)
    {
        var world = await factory.SeedPurchasesWorldAsync("QrInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var payload = kind switch
        {
            "version" => QrBillTestPayload.Build(new QrBillSpec { Version = "0100" }),
            "mismatch-classic-with-qrr" => QrBillTestPayload.Build(new QrBillSpec { Iban = QrBillTestPayload.ClassicIban }),
            "mismatch-qr-iban-with-scor" => QrBillTestPayload.Build(new QrBillSpec { ReferenceType = "SCOR", Reference = QrBillTestPayload.CreditorReference }),
            "bad-qr-reference" => QrBillTestPayload.Build(new QrBillSpec { Reference = "210000000003139471430009018" }),
            "bad-creditor-reference" => QrBillTestPayload.Build(new QrBillSpec { Iban = QrBillTestPayload.ClassicIban, ReferenceType = "SCOR", Reference = "RF00INVALID" }),
            "amount" => QrBillTestPayload.Build(new QrBillSpec { Amount = "12,5" }),
            "currency" => QrBillTestPayload.Build(new QrBillSpec { Currency = "USD" }),
            "trailer" => QrBillTestPayload.Build(new QrBillSpec { Trailer = "XXX" }),
            "creditor" => QrBillTestPayload.Build(new QrBillSpec { Creditor = string.Empty }),
            "reference-type" => QrBillTestPayload.Build(new QrBillSpec { ReferenceType = "ZZZ" }),
            _ => kind,
        };

        using var response = await client.PostAsJsonAsync(Path, new { qr_payload = payload });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("invalid_qr_bill", body.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Scan_ValidatesTheRequestFields()
    {
        var world = await factory.SeedPurchasesWorldAsync("QrFields");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Path, new { });
        using var negative = await client.PostAsJsonAsync(Path, new { qr_payload = QrBillTestPayload.Build(), total_tax = -1m, exchange_rate = 0m });
        using var typed = await client.PostAsJsonAsync(Path, new { qr_payload = 5, total_tax = "x", exchange_rate = "y" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("qr_payload"));
        var negativeBody = await negative.ReadJsonAsync();
        Assert.True(negativeBody.HasError("total_tax"));
        Assert.True(negativeBody.HasError("exchange_rate"));
        var typedBody = await typed.ReadJsonAsync();
        Assert.True(typedBody.HasError("qr_payload"));
        Assert.True(typedBody.HasError("total_tax"));
        Assert.True(typedBody.HasError("exchange_rate"));
    }
}
