// <copyright file="DownPaymentChainsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The down payments: chains with their installment plans, the advance invoices and deposits they issue, the credit notes on an advance and
/// the final settlement invoice.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class DownPaymentChainsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/down-payment-chains";

    [Fact]
    public async Task Lookups_AndPlanPreview_DescribeTheWizard_AndRefuseAnInvalidPlan()
    {
        var world = await factory.SeedInvoicingWorldAsync("DpPreview");
        var customer = await factory.AddContactAsync(world.Tenant, "Preview SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var lookups = await client.GetAtAsync($"{Root}/lookups");
        using var preview = await client.PostAsJsonAsync($"{Root}/preview-plan", ContractPlan(customer, "50_50"));
        using var tooMuch = await client.PostAsJsonAsync($"{Root}/preview-plan", ContractPlan(customer, installments: [Percent("on_order_confirmation", 70m), Percent("on_material_delivery", 70m)]));
        using var unknownTemplate = await client.PostAsJsonAsync($"{Root}/preview-plan", ContractPlan(customer, "nope"));
        using var empty = await client.PostAsJsonAsync($"{Root}/preview-plan", new { });
        using var typed = await client.PostAsJsonAsync($"{Root}/preview-plan", new { source_type = 5, source_id = "x", installments = "y", contract = 3 });

        Assert.Equal(HttpStatusCode.OK, lookups.StatusCode);
        Assert.Equal(JsonValueKind.Object, (await lookups.ReportDataAsync()).ValueKind);
        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        var rows = (await preview.ReportDataAsync()).GetProperty("installments");
        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownTemplate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
    }

    [Fact]
    public async Task Chain_IsCreated_Listed_Shown_AndRefusesADuplicateSource()
    {
        var world = await factory.SeedInvoicingWorldAsync("DpChain");
        var customer = await factory.AddContactAsync(world.Tenant, "Chain SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = Guid.NewGuid();

        using var created = await client.PostAsJsonAsync($"{Root}/from-source", ContractPlan(customer, "30_40_30", source));
        using var duplicate = await client.PostAsJsonAsync($"{Root}/from-source", ContractPlan(customer, "30_40_30", source));
        using var list = await client.GetAtAsync(Root);
        using var search = await client.GetAtAsync($"{Root}?search=CHAIN&status=draft&source_type=contract");
        var chain = await created.ReportDataAsync();
        using var shown = await client.GetAtAsync($"{Root}/{chain.GetProperty("id").GetGuid()}");
        using var unknown = await client.GetAtAsync($"{Root}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(3, chain.GetProperty("installments").GetArrayLength());
        Assert.Equal("contract", chain.GetProperty("source_type").GetString());
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Single((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, search.StatusCode);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(chain.GetProperty("id").GetGuid(), (await shown.ReportDataAsync()).GetProperty("id").GetGuid());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Chain_RefusesInvalidInput_AndAnUnknownCustomer()
    {
        var world = await factory.SeedInvoicingWorldAsync("DpInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await client.PostAsJsonAsync($"{Root}/from-source", new { });
        using var noCustomer = await client.PostAsJsonAsync($"{Root}/from-source", ContractPlan(Guid.NewGuid(), "50_50"));
        using var noLines = await client.PostAsJsonAsync($"{Root}/from-source", new { source_type = "contract", source_id = Guid.NewGuid(), template = "50_50", contract = new { customer_id = Guid.NewGuid(), number = "C-1", currency = "EUR", lines = Array.Empty<object>() } });
        using var badList = await client.GetAtAsync($"{Root}?per_page=0");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noCustomer.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noLines.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badList.StatusCode);
    }

    [Fact]
    public async Task Cancel_ClosesAChainWithNothingIssued_AndRefusesToEmitOnIt()
    {
        var world = await factory.SeedInvoicingWorldAsync("DpCancel");
        var customer = await factory.AddContactAsync(world.Tenant, "Cancel SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var chain = await CreateChainAsync(client, customer, "50_50");

        using var cancelled = await client.PostAsJsonAsync($"{Root}/{chain.Id}/cancel", new { });
        using var again = await client.PostAsJsonAsync($"{Root}/{chain.Id}/cancel", new { });
        using var emit = await client.PostAsJsonAsync($"{Root}/{chain.Id}/installments/{chain.Installments[0]}/emit", new { });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/cancel", new { });

        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal("cancelled", (await cancelled.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emit.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Advances_AreEmitted_CreditedAndSettledByTheFinalInvoice()
    {
        var world = await factory.SeedInvoicingWorldAsync("DpSettle");
        var customer = await factory.AddContactAsync(world.Tenant, "Settle SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var chain = await CreateChainAsync(client, customer, "50_50");

        using var first = await client.PostAsJsonAsync($"{Root}/{chain.Id}/installments/{chain.Installments[0]}/emit", new { });
        using var replay = await client.PostAsJsonAsync($"{Root}/{chain.Id}/installments/{chain.Installments[0]}/emit", new { });
        using var unknownInstallment = await client.PostAsJsonAsync($"{Root}/{chain.Id}/installments/{Guid.NewGuid()}/emit", new { });
        using var badDate = await client.PostAsJsonAsync($"{Root}/{chain.Id}/installments/{chain.Installments[1]}/emit", new { date = "soon", payment_account = "vault" });
        var emitted = await first.ReportDataAsync();
        var link = emitted.GetProperty("link_id").GetGuid();
        using var cancel = await client.PostAsJsonAsync($"{Root}/{chain.Id}/cancel", new { });

        using var creditPreview = await client.PostAsJsonAsync($"{Root}/{chain.Id}/links/{link}/credit-note/preview", new { mode = "amount", amount = 10m });
        using var creditTooBig = await client.PostAsJsonAsync($"{Root}/{chain.Id}/links/{link}/credit-note/preview", new { mode = "amount", amount = 100_000m });
        using var creditInvalid = await client.PostAsJsonAsync($"{Root}/{chain.Id}/links/{link}/credit-note", new { mode = "sideways" });
        using var credit = await client.PostAsJsonAsync($"{Root}/{chain.Id}/links/{link}/credit-note", new { mode = "amount", amount = 10m, reason = "Customer discount" });
        using var unknownLink = await client.PostAsJsonAsync($"{Root}/{chain.Id}/links/{Guid.NewGuid()}/credit-note", new { mode = "total" });

        using var second = await client.PostAsJsonAsync($"{Root}/{chain.Id}/installments/{chain.Installments[1]}/emit", new { });
        using var settlementPreview = await client.PostAsJsonAsync($"{Root}/{chain.Id}/preview-final-settlement", new { });
        using var settled = await client.PostAsJsonAsync($"{Root}/{chain.Id}/generate-final-settlement", new { document_type = "invoice" });
        using var settledAgain = await client.PostAsJsonAsync($"{Root}/{chain.Id}/generate-final-settlement", new { });
        using var invalidSettlement = await client.PostAsJsonAsync($"{Root}/{chain.Id}/generate-final-settlement", new { document_type = "x", impute_deposit_ids = new[] { "not-a-uuid" } });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("advance_invoice_immediate", emitted.GetProperty("instrument").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, replay.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownInstallment.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancel.StatusCode);
        Assert.Equal(HttpStatusCode.OK, creditPreview.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, creditTooBig.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, creditInvalid.StatusCode);
        Assert.Equal(HttpStatusCode.Created, credit.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownLink.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(HttpStatusCode.OK, settlementPreview.StatusCode);
        Assert.Equal(HttpStatusCode.Created, settled.StatusCode);
        Assert.False(string.IsNullOrEmpty((await settled.ReportDataAsync()).GetProperty("invoice_number").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, settledAgain.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidSettlement.StatusCode);
    }

    [Fact]
    public async Task ProformaRequest_IsEmitted_AndConfirmedByItsPayment()
    {
        var world = await factory.SeedInvoicingWorldAsync("DpProforma");
        var customer = await factory.AddContactAsync(world.Tenant, "Proforma SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var chain = await CreateChainAsync(client, customer, installments: [Percent("on_order_confirmation", 40m, "advance_proforma_request"), Percent("on_material_delivery", 60m)]);

        using var emit = await client.PostAsJsonAsync($"{Root}/{chain.Id}/installments/{chain.Installments[0]}/emit", new { });
        var link = (await emit.ReportDataAsync()).GetProperty("link_id").GetGuid();
        using var blocked = await client.PostAsJsonAsync($"{Root}/{chain.Id}/preview-final-settlement", new { });
        using var invalid = await client.PostAsJsonAsync($"{Root}/{chain.Id}/proforma/{link}/confirm-payment", new { paid_at = "yesterday" });
        using var confirmed = await client.PostAsJsonAsync($"{Root}/{chain.Id}/proforma/{link}/confirm-payment", new { paid_at = Today(), reference = "WIRE-1", payment_account = "bank" });
        using var again = await client.PostAsJsonAsync($"{Root}/{chain.Id}/proforma/{link}/confirm-payment", new { });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{chain.Id}/proforma/{Guid.NewGuid()}/confirm-payment", new { paid_at = Today() });

        Assert.Equal(HttpStatusCode.OK, emit.StatusCode);
        Assert.Equal("advance_proforma_request", (await emit.ReportDataAsync()).GetProperty("instrument").GetString());
        Assert.Equal("open_proforma", await BlockerAsync(blocked));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, confirmed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task EarnestMoney_IsReceived_Collected_AndImputedToThePrice()
    {
        var world = await factory.SeedInvoicingWorldAsync("DpImpute");
        var customer = await factory.AddContactAsync(world.Tenant, "Impute SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var chain = await CreateChainAsync(client, customer, "caparra_balance");

        using var emit = await client.PostAsJsonAsync($"{Root}/{chain.Id}/installments/{chain.Installments[0]}/emit", new { });
        var emitted = await emit.ReportDataAsync();
        var deposit = emitted.GetProperty("deposit_id").GetGuid();
        using var resolveEarly = await client.PostAsJsonAsync($"{Root}/{chain.Id}/deposits/{deposit}/resolve", new { resolution = "impute_to_price" });
        using var invalidConfirm = await client.PostAsJsonAsync($"{Root}/{chain.Id}/deposits/{deposit}/confirm-payment", new { paid_at = "never", payment_account = "vault" });
        using var confirm = await client.PostAsJsonAsync($"{Root}/{chain.Id}/deposits/{deposit}/confirm-payment", new { paid_at = Today(), reference = "WIRE-9", payment_method = "SEPA", payment_account = "bank" });
        using var confirmAgain = await client.PostAsJsonAsync($"{Root}/{chain.Id}/deposits/{deposit}/confirm-payment", new { });
        using var blocked = await client.PostAsJsonAsync($"{Root}/{chain.Id}/preview-final-settlement", new { });
        using var preview = await client.PostAsJsonAsync($"{Root}/{chain.Id}/deposits/{deposit}/preview-resolution", new { resolution = "impute_to_price" });
        using var invalidResolution = await client.PostAsJsonAsync($"{Root}/{chain.Id}/deposits/{deposit}/resolve", new { resolution = "keep" });
        using var resolve = await client.PostAsJsonAsync($"{Root}/{chain.Id}/deposits/{deposit}/resolve", new { resolution = "impute_to_price" });
        using var resolveAgain = await client.PostAsJsonAsync($"{Root}/{chain.Id}/deposits/{deposit}/resolve", new { resolution = "impute_to_price" });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{chain.Id}/deposits/{Guid.NewGuid()}/confirm-payment", new { paid_at = Today() });

        Assert.Equal(HttpStatusCode.OK, emit.StatusCode);
        Assert.Equal("earnest_money_deposit", emitted.GetProperty("instrument").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, resolveEarly.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidConfirm.StatusCode);
        Assert.Equal(HttpStatusCode.OK, confirm.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, confirmAgain.StatusCode);
        Assert.Equal("held_earnest_money", await BlockerAsync(blocked));
        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidResolution.StatusCode);
        Assert.Equal(HttpStatusCode.OK, resolve.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, resolveAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task EarnestMoney_CanBeRefundedInDouble_OrForfeited()
    {
        var world = await factory.SeedInvoicingWorldAsync("DpRefund");
        var customer = await factory.AddContactAsync(world.Tenant, "Refund SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (refundedChain, refundedDeposit) = await CreateHeldDepositAsync(client, customer);
        var (forfeitedChain, forfeitedDeposit) = await CreateHeldDepositAsync(client, customer);

        using var doubled = await client.PostAsJsonAsync($"{Root}/{refundedChain}/deposits/{refundedDeposit}/resolve", new { resolution = "refund", refund_mode = "double", payment_account = "bank", notes = "Seller withdrew" });
        using var forfeit = await client.PostAsJsonAsync($"{Root}/{forfeitedChain}/deposits/{forfeitedDeposit}/resolve", new { resolution = "forfeit_breach", notes = "Buyer withdrew" });

        Assert.Equal(HttpStatusCode.OK, doubled.StatusCode);
        Assert.Equal(HttpStatusCode.OK, forfeit.StatusCode);
    }

    private static object Percent(string trigger, decimal percentage, string instrument = "advance_invoice_immediate") => new
    {
        trigger_type = trigger,
        calculation_mode = "percentage",
        percentage,
        instrument_type = instrument,
    };

    private static object ContractPlan(Guid customer, string? template = null, Guid? source = null, object[]? installments = null) => new
    {
        source_type = "contract",
        source_id = source ?? Guid.NewGuid(),
        template,
        installments,
        contract = new
        {
            customer_id = customer,
            number = "CT-001",
            currency = "EUR",
            lines = new[]
            {
                new { description = "Design", vat_rate = 22m, net = 1000m },
                new { description = "Hardware", vat_rate = 10m, net = 500m },
            },
        },
    };

    private static async Task<string?> BlockerAsync(HttpResponseMessage preview)
    {
        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        return Assert.Single((await preview.ReportDataAsync()).GetProperty("blockers").EnumerateArray()).GetProperty("code").GetString();
    }

    private static string Today() => DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static async Task<ChainRef> CreateChainAsync(HttpClient client, Guid customer, string? template = null, object[]? installments = null)
    {
        using var response = await client.PostAsJsonAsync($"{Root}/from-source", ContractPlan(customer, template, installments: installments));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = await response.ReportDataAsync();
        return new ChainRef(data.GetProperty("id").GetGuid(), [.. data.GetProperty("installments").EnumerateArray().Select(i => i.GetProperty("id").GetGuid())]);
    }

    private static async Task<(Guid Chain, Guid Deposit)> CreateHeldDepositAsync(HttpClient client, Guid customer)
    {
        var chain = await CreateChainAsync(client, customer, "caparra_balance");
        using var emit = await client.PostAsJsonAsync($"{Root}/{chain.Id}/installments/{chain.Installments[0]}/emit", new { });
        var deposit = (await emit.ReportDataAsync()).GetProperty("deposit_id").GetGuid();
        using var confirm = await client.PostAsJsonAsync($"{Root}/{chain.Id}/deposits/{deposit}/confirm-payment", new { paid_at = Today(), payment_account = "bank" });
        Assert.Equal(HttpStatusCode.OK, confirm.StatusCode);
        return (chain.Id, deposit);
    }

    private sealed record ChainRef(Guid Id, Guid[] Installments);
}
