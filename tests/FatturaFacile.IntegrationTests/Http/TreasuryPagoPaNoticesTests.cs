// <copyright file="TreasuryPagoPaNoticesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;
using System.Numerics;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The pagoPA notices: the issue with the IUV and the notice code built from the progressive number of the tenant, the QR payload, the
/// cancellation and the payment, the list by status, and the refusals.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class TreasuryPagoPaNoticesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Notices = "/api/v1/treasury/pagopa-notices";
    private const string Creditor = "01234567890";

    [Fact]
    public async Task Notices_AreIssuedWithProgressiveCodes_AndTheQrPayloadIsBuiltFromThem()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrPagoPaIssue");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = Guid.NewGuid();

        using var first = await client.PostAsJsonAsync(Notices, Notice(invoice: invoice, amount: 122.5m));
        using var second = await client.PostAsJsonAsync(Notices, Notice(debtorFiscalCode: "RSSMRA80A01H501U", amount: 10m, currency: "EUR", referenceType: "order", referenceId: Guid.NewGuid()));
        var one = (await first.ReadJsonAsync()).GetProperty("data");
        var two = (await second.ReadJsonAsync()).GetProperty("data");
        using var shown = await client.GetAtAsync($"{Notices}/{one.Id()}");
        using var qr = await client.GetAtAsync($"{Notices}/{one.Id()}/qr-payload");
        var iuv = one.GetProperty("iuv").GetString()!;

        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.Created), (first.StatusCode, second.StatusCode));
        Assert.Equal("0000000000101", iuv);
        Assert.Equal("0000000000202", two.GetProperty("iuv").GetString());
        Assert.Equal(NoticeCode(iuv), one.GetProperty("notice_code").GetString());
        Assert.Equal(("pending", "EUR", 122.5m, invoice.ToString()), (one.GetProperty("status").GetString(), one.GetProperty("currency").GetString(), one.GetProperty("amount").AsDecimal(), one.GetProperty("invoice_id").GetString()));
        Assert.Equal(JsonValueKind.Null, one.GetProperty("paid_at").ValueKind);
        Assert.Equal(("order", "RSSMRA80A01H501U"), (two.GetProperty("reference_type").GetString(), two.GetProperty("debtor_fiscal_code").GetString()));
        Assert.Equal(one.Id(), (await shown.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal($"PAGOPA|002|{NoticeCode(iuv)}|{Creditor}|12250", (await qr.ReadJsonAsync()).GetProperty("data").GetProperty("payload").GetString());
    }

    [Fact]
    public async Task Notices_AreCancelledOrPaidOnlyWhilePending()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrPagoPaState");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var toCancel = await IssueAsync(client);
        var toPay = await IssueAsync(client);

        using var cancelled = await client.PostAsJsonAsync($"{Notices}/{toCancel}/cancel", new { });
        using var cancelAgain = await client.PostAsJsonAsync($"{Notices}/{toCancel}/cancel", new { });
        using var payCancelled = await client.PostAsJsonAsync($"{Notices}/{toCancel}/mark-paid", new { });
        using var paid = await client.PostAsJsonAsync($"{Notices}/{toPay}/mark-paid", new { });
        using var payAgain = await client.PostAsJsonAsync($"{Notices}/{toPay}/mark-paid", new { });
        using var cancelPaid = await client.PostAsJsonAsync($"{Notices}/{toPay}/cancel", new { });

        Assert.Equal("cancelled", (await cancelled.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelAgain.StatusCode);
        Assert.Equal("treasury_pagopa_notice_not_cancellable", (await cancelAgain.ReadJsonAsync()).RuleCode());
        Assert.Equal("treasury_pagopa_notice_not_payable", (await payCancelled.ReadJsonAsync()).RuleCode());
        var data = (await paid.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("paid", data.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("paid_at").ValueKind);
        Assert.Equal("treasury_pagopa_notice_not_payable", (await payAgain.ReadJsonAsync()).RuleCode());
        Assert.Equal("treasury_pagopa_notice_not_cancellable", (await cancelPaid.ReadJsonAsync()).RuleCode());
    }

    [Fact]
    public async Task Notices_AreListedNewestFirst_AndFilteredByStatus()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrPagoPaList");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var older = await IssueAsync(client);
        var newer = await IssueAsync(client);
        using var cancelled = await client.PostAsJsonAsync($"{Notices}/{older}/cancel", new { });

        using var all = await client.GetAtAsync(Notices);
        using var pending = await client.GetAtAsync(Notices + "?status=pending");
        using var values = await client.GetAtAsync(Notices + "?grid_values=status");
        using var invalid = await client.GetAtAsync(Notices + "?status=lost");

        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal([newer, older], [.. (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(n => n.Id())]);
        Assert.Equal([newer], [.. (await pending.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(n => n.Id())]);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("status");
    }

    [Fact]
    public async Task Notices_RefuseInvalidForms()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrPagoPaBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Notices, new { });
        using var invalid = await client.PostAsJsonAsync(Notices, Notice(debtorFiscalCode: "ab", amount: 0m, currency: "CHF", creditor: "123"));
        using var tooLong = await client.PostAsJsonAsync(Notices, Notice(debtorName: new string('n', 151), debtorFiscalCode: new string('A', 17), causale: new string('c', 141), referenceType: new string('t', 101), referenceId: Guid.NewGuid()));
        using var symbols = await client.PostAsJsonAsync(Notices, Notice(debtorFiscalCode: "RSSMRA80A01H50-U"));
        using var typeOnly = await client.PostAsJsonAsync(Notices, Notice(referenceType: "order"));
        using var idOnly = await client.PostAsJsonAsync(Notices, Notice(referenceId: Guid.NewGuid()));
        using var cents = await client.PostAsJsonAsync(Notices, Notice(amount: 1.234m));
        using var letters = await client.PostAsJsonAsync(Notices, Notice(creditor: "ABCDEFGHIJK"));
        using var wrongType = await client.PostAsJsonAsync(Notices, new { debtor_name = 5, amount = "ten", due_date = "soon", causale = true, creditor_fiscal_code = 1, invoice_id = "x", reference_id = "y" });

        (await empty.ReadJsonAsync()).AssertErrors("debtor_name", "amount", "due_date", "causale", "creditor_fiscal_code");
        (await invalid.ReadJsonAsync()).AssertErrors("amount", "currency", "debtor_fiscal_code", "creditor_fiscal_code");
        (await tooLong.ReadJsonAsync()).AssertErrors("debtor_name", "causale", "debtor_fiscal_code", "reference_type");
        (await symbols.ReadJsonAsync()).AssertErrors("debtor_fiscal_code");
        (await typeOnly.ReadJsonAsync()).AssertErrors("reference_id");
        (await idOnly.ReadJsonAsync()).AssertErrors("reference_type");
        (await cents.ReadJsonAsync()).AssertErrors("amount");
        (await letters.ReadJsonAsync()).AssertErrors("creditor_fiscal_code");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
    }

    [Fact]
    public async Task Notices_AreTenantScoped_NotFoundWhenUnknown_AndGuardedByTheModule()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrPagoPaScope");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var mine = await IssueAsync(client);
        var unknown = Guid.NewGuid();

        using var show = await client.GetAtAsync($"{Notices}/{unknown}");
        using var qr = await client.GetAtAsync($"{Notices}/{unknown}/qr-payload");
        using var cancel = await client.PostAsJsonAsync($"{Notices}/{unknown}/cancel", new { });
        using var pay = await client.PostAsJsonAsync($"{Notices}/{unknown}/mark-paid", new { });
        using var deniedList = await denied.GetAtAsync(Notices);
        using var deniedStore = await denied.PostAsJsonAsync(Notices, Notice());
        using var readerStore = await reader.PostAsJsonAsync(Notices, Notice());
        using var readerShow = await reader.GetAtAsync($"{Notices}/{mine}");

        Assert.Equal([HttpStatusCode.NotFound, HttpStatusCode.NotFound, HttpStatusCode.NotFound, HttpStatusCode.NotFound], [show.StatusCode, qr.StatusCode, cancel.StatusCode, pay.StatusCode]);
        Assert.Equal("treasury_pagopa_notice_not_found", (await show.ReadJsonAsync()).RuleCode());
        Assert.Equal([HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden], [deniedList.StatusCode, deniedStore.StatusCode, readerStore.StatusCode]);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
    }

    [Fact]
    public async Task Notices_OfAnotherTenantAreInvisible_AndEachTenantCountsFromOne()
    {
        var first = await factory.SeedPurchasesWorldAsync("TrPagoPaTenantA");
        var second = await factory.SeedPurchasesWorldAsync("TrPagoPaTenantB");
        using var clientA = await factory.CreateBearerClientAsync(first.OwnerEmail);
        using var clientB = await factory.CreateBearerClientAsync(second.OwnerEmail);

        var a = await IssueAsync(clientA);
        using var noticeB = await clientB.PostAsJsonAsync(Notices, Notice());
        using var crossShow = await clientB.GetAtAsync($"{Notices}/{a}");
        using var listB = await clientB.GetAtAsync(Notices);

        Assert.Equal("0000000000101", (await noticeB.ReadJsonAsync()).GetProperty("data").GetProperty("iuv").GetString());
        Assert.Equal(HttpStatusCode.NotFound, crossShow.StatusCode);
        Assert.Single((await listB.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }

    private static string NoticeCode(string iuv)
    {
        var body = "302" + iuv;
        var check = (BigInteger.Parse(body, CultureInfo.InvariantCulture) % 93).ToString(CultureInfo.InvariantCulture).PadLeft(2, '0');
        return body + check;
    }

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The fields of the notice form.")]
    private static object Notice(
        Guid? invoice = null,
        string debtorName = "Mario Rossi",
        string? debtorFiscalCode = null,
        decimal amount = 50m,
        string? currency = null,
        string causale = "Invoice 12",
        string creditor = Creditor,
        string? referenceType = null,
        Guid? referenceId = null) =>
        new
        {
            invoice_id = invoice,
            reference_type = referenceType,
            reference_id = referenceId,
            debtor_name = debtorName,
            debtor_fiscal_code = debtorFiscalCode,
            amount,
            currency,
            due_date = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(30).Day(),
            causale,
            creditor_fiscal_code = creditor,
        };

    private static async Task<string> IssueAsync(HttpClient client)
    {
        using var response = await client.PostAsJsonAsync(Notices, Notice());
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }
}
