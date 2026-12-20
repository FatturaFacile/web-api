// <copyright file="PagoPaDebtPositionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The debt positions of PagoPA, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PagoPaDebtPositionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Positions = PagoPaTestSupport.Root + "/debt-positions";

    /// <summary>A position starts as a draft with the number of its payment notice, its QR code and no installments.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Store_CreatesADraftWithItsNoticeNumber()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();

        var first = await client.CreatePositionAsync(config, body => body["validity_date"] = "2026-08-31");
        var second = await client.CreatePositionAsync(config);
        using var shown = await client.GetAtAsync($"{Positions}/{first.Id()}");

        Assert.Equal("000000000000141", first.GetProperty("iuv").GetString());
        Assert.Equal("301000000000000141", first.GetProperty("notice_number").GetString());
        Assert.Equal("000000000000242", second.GetProperty("iuv").GetString());
        Assert.Equal("301000000000000242", second.GetProperty("notice_number").GetString());
        Assert.Equal("ABC123", first.GetProperty("cbill_code").GetString());
        Assert.Equal("Rent", first.GetProperty("causale").GetString());
        Assert.Equal("Mario Rossi", first.GetProperty("debtor_full_name").GetString());
        Assert.Equal(PagoPaTestSupport.PersonFiscalCode, first.GetProperty("debtor_fiscal_code").GetString());
        Assert.Equal(12200, first.GetProperty("amount_cents").GetInt64());
        Assert.Equal(0, first.GetProperty("paid_amount_cents").GetInt64());
        Assert.Equal("EUR", first.GetProperty("currency").GetString());
        Assert.Equal("2026-07-31", first.GetProperty("due_date").GetString());
        Assert.Equal("2026-08-31", first.GetProperty("validity_date").GetString());
        Assert.False(first.GetProperty("is_installment_plan").GetBoolean());
        Assert.Equal(0, first.GetProperty("multi_beneficiary_splits").GetArrayLength());
        Assert.Equal("draft", first.GetProperty("gpd_sync_status").GetString());
        Assert.Equal("unpaid", first.GetProperty("payment_status").GetString());
        Assert.Equal(JsonValueKind.Null, first.GetProperty("aca_external_id").ValueKind);
        Assert.False(first.GetProperty("has_notice_pdf").GetBoolean());
        Assert.Equal("PAGOPA|002|301000000000000141|12345678901|12200", first.GetProperty("qr_payload").GetString());
        Assert.Equal(0, first.GetProperty("installments").GetArrayLength());
        Assert.NotEqual(JsonValueKind.Null, first.GetProperty("created_at").ValueKind);
        Assert.Equal(first.Id(), (await shown.HubDataAsync()).Id());
    }

    /// <summary>An installment plan gives every installment a notice number and its share of the beneficiaries.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Store_SplitsAPlanBetweenTheBeneficiaries()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaPlan");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();

        var plan = await client.CreatePositionAsync(config, body =>
        {
            body["amount_cents"] = 10000;
            body["installments"] = new object[]
            {
                new { amount_cents = 4000, due_date = "2026-07-31" },
                new { amount_cents = 6000, due_date = "2026-08-31" },
            };
            body["splits"] = new object[]
            {
                new { iban = PagoPaTestSupport.Iban, label = "Main", kind = "primary", percentage = 90 },
                new { iban = PagoPaTestSupport.OtherIban, kind = "secondary" },
            };
        });

        Assert.True(plan.GetProperty("is_installment_plan").GetBoolean());
        Assert.Equal(2, plan.GetProperty("multi_beneficiary_splits").GetArrayLength());
        var installments = plan.GetProperty("installments");
        Assert.Equal(2, installments.GetArrayLength());
        Assert.Equal(1, installments[0].GetProperty("installment_number").GetInt32());
        Assert.Equal("000000000000242", installments[0].GetProperty("iuv").GetString());
        Assert.Equal("000000000000343", installments[1].GetProperty("iuv").GetString());
        Assert.Equal("unpaid", installments[0].GetProperty("status").GetString());
        Assert.Equal("2026-08-31", installments[1].GetProperty("due_date").GetString());
        var first = installments[0].GetProperty("transfer_breakdown");
        Assert.Equal([3600L, 400L], first.EnumerateArray().Select(t => t.GetProperty("amount_cents").GetInt64()));
        Assert.Equal("Main", first[0].GetProperty("label").GetString());
        Assert.Equal([5400L, 600L], installments[1].GetProperty("transfer_breakdown").EnumerateArray().Select(t => t.GetProperty("amount_cents").GetInt64()));
        var stored = await factory.ReadInstallmentRowsAsync(Guid.Parse(plan.Id()));
        Assert.Equal([4000L, 6000L], stored.Select(i => i.AmountCents));
    }

    /// <summary>The split rules of the configuration apply when the position brings none.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Store_FallsBackToTheRulesOfTheConfiguration()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaConfigRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync(body => body["split_rules"] = new object[]
        {
            new { iban = PagoPaTestSupport.Iban, kind = "primary", percentage = 50 },
            new { iban = PagoPaTestSupport.OtherIban, kind = "tefa", amount_cents = 1000 },
            new { iban = PagoPaTestSupport.OtherIban, kind = "secondary" },
        });

        var position = await client.CreatePositionAsync(config, body =>
        {
            body["amount_cents"] = 10000;
            body["installments"] = new object[]
            {
                new { amount_cents = 5000, due_date = "2026-07-31" },
                new { amount_cents = 5000, due_date = "2026-08-31" },
            };
        });

        Assert.Equal(3, position.GetProperty("multi_beneficiary_splits").GetArrayLength());
        Assert.Equal([2500L, 500L, 2000L], position.GetProperty("installments")[0].GetProperty("transfer_breakdown").EnumerateArray().Select(t => t.GetProperty("amount_cents").GetInt64()));
    }

    /// <summary>The debtor, the amount, the due date and the reason are read from the invoice, and what was already paid is left out.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Store_ReadsTheInvoice()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaInvoice");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SRL", configure: c => c.SetFiscalIdentifiers(null, PagoPaTestSupport.PersonFiscalCode, null, null));
        var config = await client.CreateConfigAsync();
        var invoice = await client.CreateInvoiceAsync(customer);
        var number = invoice.GetProperty("invoice_number").GetString();
        var due = invoice.GetProperty("due_date").ValueKind == JsonValueKind.Null ? invoice.GetProperty("date").GetString() : invoice.GetProperty("due_date").GetString();

        using var whole = await client.PostJsonAsync(Positions, new { config_id = config, invoice_id = invoice.Id() });
        _ = await client.PayOkAsync(invoice.Id(), 22m);
        using var rest = await client.PostJsonAsync(Positions, new { config_id = config, invoice_id = invoice.Id(), causale = "Balance" });
        using var byInvoice = await client.GetAtAsync($"{Positions}/by-invoice/{invoice.Id()}");

        var wholeData = await whole.HubDataAsync(HttpStatusCode.Created);
        Assert.Equal(12200, wholeData.GetProperty("amount_cents").GetInt64());
        Assert.Equal("Customer SRL", wholeData.GetProperty("debtor_full_name").GetString());
        Assert.Equal(PagoPaTestSupport.PersonFiscalCode, wholeData.GetProperty("debtor_fiscal_code").GetString());
        Assert.Equal("Invoice " + number, wholeData.GetProperty("causale").GetString());
        Assert.Equal(number, wholeData.GetProperty("invoice_number").GetString());
        Assert.Equal(invoice.Id(), wholeData.GetProperty("invoice_id").GetString());
        Assert.Equal(customer.ToString(), wholeData.GetProperty("customer_id").GetString());
        Assert.Equal(due, wholeData.GetProperty("due_date").GetString());
        var restData = await rest.HubDataAsync(HttpStatusCode.Created);
        Assert.Equal(10000, restData.GetProperty("amount_cents").GetInt64());
        Assert.Equal("Balance", restData.GetProperty("causale").GetString());
        var listed = (await byInvoice.HubDataAsync()).EnumerateArray().ToArray();
        Assert.Equal([restData.Id(), wholeData.Id()], listed.Select(p => p.Id()));
        Assert.Equal(number, listed[0].GetProperty("invoice_number").GetString());
        Assert.NotEqual(JsonValueKind.Null, listed[0].GetProperty("qr_payload").ValueKind);
    }

    /// <summary>A request that names something that is not there, or that does not add up, is refused with the field.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Store_ValidatesTheRequest()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaStoreInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SRL");
        var config = await client.CreateConfigAsync();
        var paid = await client.CreateInvoiceAsync(customer);
        _ = await client.PayOkAsync(paid.Id(), 122m);
        var draft = await client.CreateInvoiceAsync(customer);

        using var empty = await client.PostJsonAsync(Positions, new { });
        using var typed = await client.PostJsonAsync(Positions, new { config_id = "x", amount_cents = "many", due_date = "tomorrow", installments = "none", splits = 5 });
        using var unknownConfig = await client.PostJsonAsync(Positions, new { config_id = Guid.NewGuid(), debtor_full_name = "A", amount_cents = 100, due_date = "2026-07-31" });
        using var unknownInvoice = await client.PostJsonAsync(Positions, new { config_id = config, invoice_id = Guid.NewGuid() });
        using var unknownCustomer = await client.PostJsonAsync(Positions, new { config_id = config, customer_id = Guid.NewGuid(), amount_cents = 100, due_date = "2026-07-31" });
        using var nothingLeft = await client.PostJsonAsync(Positions, new { config_id = config, invoice_id = paid.Id() });
        using var earlyValidity = await client.PostJsonAsync(Positions, new { config_id = config, invoice_id = draft.Id(), validity_date = "2001-01-01" });
        using var badPlan = await client.PostJsonAsync(Positions, new { config_id = config, debtor_full_name = "A", amount_cents = 1000, due_date = "2026-07-31", installments = new object[] { new { amount_cents = 100, due_date = "2026-07-31" }, new { amount_cents = 100, due_date = "2026-08-31" } } });
        using var badSplits = await client.PostJsonAsync(Positions, new { config_id = config, debtor_full_name = "A", amount_cents = 1000, due_date = "2026-07-31", splits = new object[] { new { iban = PagoPaTestSupport.Iban, kind = "primary", percentage = 60 } } });
        using var twoRests = await client.PostJsonAsync(Positions, new { config_id = config, debtor_full_name = "A", amount_cents = 1000, due_date = "2026-07-31", splits = new object[] { new { iban = PagoPaTestSupport.Iban, kind = "primary" }, new { iban = PagoPaTestSupport.OtherIban, kind = "tefa" } } });
        using var tooMuch = await client.PostJsonAsync(Positions, new { config_id = config, debtor_full_name = "A", amount_cents = 1000, due_date = "2026-07-31", splits = new object[] { new { iban = PagoPaTestSupport.Iban, kind = "primary", amount_cents = 2000 }, new { iban = PagoPaTestSupport.OtherIban, kind = "tefa" } } });

        var emptyBody = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("config_id") && emptyBody.HasError("debtor_full_name") && emptyBody.HasError("amount_cents"));
        Assert.True(emptyBody.HasError("due_date"));
        var typedBody = await typed.ReadJsonAsync();
        Assert.True(typedBody.HasError("config_id") && typedBody.HasError("amount_cents") && typedBody.HasError("due_date"));
        Assert.True(typedBody.HasError("installments") && typedBody.HasError("splits"));
        Assert.True((await unknownConfig.ReadJsonAsync()).HasError("config_id"));
        Assert.True((await unknownInvoice.ReadJsonAsync()).HasError("invoice_id"));
        Assert.True((await unknownCustomer.ReadJsonAsync()).HasError("customer_id"));
        Assert.True((await nothingLeft.ReadJsonAsync()).HasError("amount_cents"));
        Assert.True((await earlyValidity.ReadJsonAsync()).HasError("validity_date"));
        Assert.True((await badPlan.ReadJsonAsync()).HasError("installments"));
        Assert.True((await badSplits.ReadJsonAsync()).HasError("splits"));
        Assert.True((await twoRests.ReadJsonAsync()).HasError("splits"));
        Assert.True((await tooMuch.ReadJsonAsync()).HasError("splits"));
    }

    /// <summary>PagoPA is paid in euro, so an invoice in another currency is refused.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Store_RefusesAnInvoiceThatIsNotInEuro()
    {
        var (world, owner, customer, _, _) = await factory.SeedEbillWorldAsync("PagoPaFranc");
        using var client = owner;
        var config = await client.CreateConfigAsync();
        var invoice = await factory.AddIssuedEbillInvoiceAsync(client, customer);

        using var response = await client.PostJsonAsync(Positions, new { config_id = config, invoice_id = invoice });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("invoice_id"));
        Assert.Equal(0, await factory.CountPositionRowsAsync(world.Tenant));
    }

    /// <summary>A configuration that has run out of numbers refuses a new position.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Store_RefusesAPositionWhenTheNumbersRunOut()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaExhausted");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        await factory.SetSequenceAsync(world.Tenant, Guid.Parse(config), 9_999_999_999_999);

        using var response = await client.PostJsonAsync(Positions, new { config_id = config, debtor_full_name = "A", amount_cents = 100, due_date = "2026-07-31" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("pagopa_iuv_exhausted", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    /// <summary>The list is a page without the QR code and the installments, a position is shown with them, and another company's positions are invisible.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Positions_AreListedAndShown()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaList");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var first = await client.CreatePositionAsync(config);
        _ = await client.CreatePositionAsync(config, body => body["debtor_full_name"] = "Anna Bianchi");
        var other = await factory.SeedInvoicingWorldAsync("PagoPaListOther");
        using var outsider = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var listed = await client.GetAtAsync(Positions);
        using var filtered = await client.GetAtAsync(Positions + "?filter[debtor_full_name]=Anna");
        using var unknown = await client.GetAtAsync($"{Positions}/{Guid.NewGuid()}");
        using var foreign = await outsider.GetAtAsync($"{Positions}/{first.Id()}");
        using var foreignList = await outsider.GetAtAsync(Positions);

        var body = await listed.ReadJsonAsync();
        Assert.Equal(2, body.GetProperty("meta").GetProperty("total").GetInt32());
        var row = body.GetProperty("data")[0];
        Assert.Equal("Anna Bianchi", row.GetProperty("debtor_full_name").GetString());
        Assert.Equal(JsonValueKind.Null, row.GetProperty("qr_payload").ValueKind);
        Assert.Equal(JsonValueKind.Null, row.GetProperty("installments").ValueKind);
        Assert.Equal(HttpStatusCode.OK, filtered.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("pagopa_debt_position_not_found", (await unknown.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(0, (await foreignList.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    /// <summary>The positions of an invoice are listed, and an invoice that does not exist is not found.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task ByInvoice_IsNotFoundForAMissingInvoice()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaByInvoice");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SRL");
        var invoice = await client.CreateInvoiceAsync(customer);

        using var missing = await client.GetAtAsync($"{Positions}/by-invoice/{Guid.NewGuid()}");
        using var empty = await client.GetAtAsync($"{Positions}/by-invoice/{invoice.Id()}");

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(0, (await empty.HubDataAsync()).GetArrayLength());
    }

    /// <summary>The export is a semicolon separated file with one row per position.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Export_WritesOneRowPerPosition()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaExport");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        _ = await client.CreatePositionAsync(config, body => body["validity_date"] = "2026-08-31");
        _ = await client.CreatePositionAsync(config, body => body["debtor_full_name"] = "Anna; \"Bianchi\"");

        using var export = await client.GetAtAsync(Positions + "/export");

        var text = await export.Content.ReadAsStringAsync();
        var lines = text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(HttpStatusCode.OK, export.StatusCode);
        Assert.Equal("text/csv", export.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("pagopa-debt-positions-", export.Content.Headers.ContentDisposition?.FileName?.Trim('"') ?? export.Content.Headers.ContentDisposition?.FileNameStar, StringComparison.Ordinal);
        Assert.Equal(3, lines.Length);
        Assert.StartsWith("id;config_id;invoice_id;iuv;notice_number;", lines[0], StringComparison.Ordinal);
        Assert.Contains("301000000000000141", lines[1], StringComparison.Ordinal);
        Assert.Contains("2026-08-31", lines[1], StringComparison.Ordinal);
        Assert.Contains("\"Anna; \"\"Bianchi\"\"\"", lines[2], StringComparison.Ordinal);
    }

    /// <summary>Published positions are acknowledged by GPD, a position published once is left alone, and a plan is published with its installments.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task PublishBatch_PublishesThePositionsByIdentifier()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaPublish");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var single = await client.CreatePositionAsync(config);
        var plan = await client.CreatePositionAsync(config, body =>
        {
            body["amount_cents"] = 10000;
            body["installments"] = new object[] { new { amount_cents = 4000, due_date = "2026-07-31" }, new { amount_cents = 6000, due_date = "2026-08-31" } };
        });

        using var published = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, ids = new[] { single.Id(), plan.Id(), single.Id() } });
        var rows = await published.HubDataAsync();
        using var again = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, ids = new[] { single.Id() } });
        using var shown = await client.GetAtAsync($"{Positions}/{single.Id()}");

        Assert.Equal(["published", "published"], Statuses(rows));
        Assert.Equal([single.Id(), plan.Id()], rows.EnumerateArray().Select(r => r.Id()));
        Assert.StartsWith("SBX-", rows[0].GetProperty("aca_external_id").GetString(), StringComparison.Ordinal);
        Assert.Equal(JsonValueKind.Null, rows[0].GetProperty("app_io_message_id").ValueKind);
        Assert.Equal(2, rows[1].GetProperty("installments").GetArrayLength());
        var repeated = (await again.HubDataAsync())[0];
        Assert.Equal(rows[0].GetProperty("aca_external_id").GetString(), repeated.GetProperty("aca_external_id").GetString());
        Assert.Equal("published", (await shown.HubDataAsync()).GetProperty("gpd_sync_status").GetString());
    }

    /// <summary>The invoices named are turned into positions once, and published.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task PublishBatch_PublishesTheInvoices()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaPublishInvoices");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SRL", configure: c => c.SetFiscalIdentifiers(null, PagoPaTestSupport.PersonFiscalCode, null, null));
        var config = await client.CreateConfigAsync();
        var invoice = await client.CreateInvoiceAsync(customer);

        using var published = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, invoice_ids = new[] { invoice.Id() } });
        using var again = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, invoice_ids = new[] { invoice.Id() } });
        using var byInvoice = await client.GetAtAsync($"{Positions}/by-invoice/{invoice.Id()}");

        var row = (await published.HubDataAsync()).EnumerateArray().Single();
        Assert.Equal("published", row.GetProperty("gpd_sync_status").GetString());
        Assert.Equal(invoice.Id(), row.GetProperty("invoice_id").GetString());
        Assert.Equal(row.Id(), (await again.HubDataAsync()).EnumerateArray().Single().Id());
        Assert.Single((await byInvoice.HubDataAsync()).EnumerateArray());
        Assert.Equal(1, await factory.CountPositionRowsAsync(world.Tenant));
    }

    /// <summary>The debtors are told on the App IO when the configuration and the fiscal code allow it, once, and a refusal does not stop the publication.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task PublishBatch_TellsTheDebtorsOnTheAppIo()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaAppIo");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var plain = await client.CreatePositionAsync(config);
        var company = await client.CreatePositionAsync(config, body => body["debtor_fiscal_code"] = "12345678901");
        var unknown = await client.CreatePositionAsync(config, body => body["debtor_fiscal_code"] = "RSSMRA80A01H501X");
        var later = await client.CreatePositionAsync(config);
        var withoutIo = await client.CreateConfigAsync(body =>
        {
            body["station_id"] = "STATION02";
            _ = body.Remove("app_io_service_id");
            _ = body.Remove("app_io_api_key");
        });
        var silent = await client.CreatePositionAsync(withoutIo);

        using var first = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, ids = new[] { plain.Id(), company.Id(), unknown.Id() }, notify_app_io = true });
        using var quiet = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, ids = new[] { later.Id() } });
        using var second = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, ids = new[] { later.Id(), plain.Id() }, notify_app_io = true });
        using var unequipped = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = withoutIo, ids = new[] { silent.Id() }, notify_app_io = true });

        var rows = (await first.HubDataAsync()).EnumerateArray().ToArray();
        Assert.StartsWith("SBX-IO-", rows[0].GetProperty("app_io_message_id").GetString(), StringComparison.Ordinal);
        Assert.Equal(JsonValueKind.Null, rows[1].GetProperty("app_io_message_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, rows[2].GetProperty("app_io_message_id").ValueKind);
        Assert.Equal(["published", "published", "published"], Statuses(await first.HubDataAsync()));
        Assert.Equal(JsonValueKind.Null, (await quiet.HubDataAsync())[0].GetProperty("app_io_message_id").ValueKind);
        var notified = (await second.HubDataAsync()).EnumerateArray().ToArray();
        Assert.StartsWith("SBX-IO-", notified[0].GetProperty("app_io_message_id").GetString(), StringComparison.Ordinal);
        Assert.Equal(rows[0].GetProperty("app_io_message_id").GetString(), notified[1].GetProperty("app_io_message_id").GetString());
        Assert.Equal(JsonValueKind.Null, (await unequipped.HubDataAsync())[0].GetProperty("app_io_message_id").ValueKind);
    }

    /// <summary>A position that GPD refuses, or that cannot be sent because the services are not configured, waits to be published again.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task PublishBatch_KeepsWhatGpdDoesNotAccept()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaPending");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var http = await client.CreateConfigAsync(body =>
        {
            body["station_id"] = "STATION02";
            body["provider"] = "http";
        });
        var refused = await client.CreatePositionAsync(config, body => body["debtor_full_name"] = "Mr Reject");
        var accepted = await client.CreatePositionAsync(config);
        var unreachable = await client.CreatePositionAsync(http);

        using var mixed = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, ids = new[] { refused.Id(), accepted.Id() } });
        using var retried = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, ids = new[] { refused.Id() } });
        using var notConfigured = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = http, ids = new[] { unreachable.Id() } });

        Assert.Equal(["pending_publish", "published"], Statuses(await mixed.HubDataAsync()));
        Assert.Equal(["pending_publish"], Statuses(await retried.HubDataAsync()));
        var pending = (await notConfigured.HubDataAsync())[0];
        Assert.Equal("pending_publish", pending.GetProperty("gpd_sync_status").GetString());
        Assert.Equal(JsonValueKind.Null, pending.GetProperty("aca_external_id").ValueKind);
    }

    /// <summary>A position that was withdrawn is returned as it is.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task PublishBatch_LeavesAWithdrawnPositionAlone()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaWithdrawn");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var row = await factory.AddPositionRowAsync(world.Tenant, Guid.Parse(config), p => p.GpdSyncStatus = GpdSyncStatuses.Cancelled);

        using var response = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, ids = new[] { row }, notify_app_io = true });

        Assert.Equal(["cancelled"], Statuses(await response.HubDataAsync()));
    }

    /// <summary>The batch is refused before anything is sent when the configuration, a position or an invoice cannot be used.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task PublishBatch_ValidatesTheBatch()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaPublishInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var another = await client.CreateConfigAsync(body => body["station_id"] = "STATION02");
        var noIban = await client.CreateConfigAsync(body =>
        {
            body["station_id"] = "STATION03";
            _ = body.Remove("default_iban");
        });
        var inactive = await client.CreateConfigAsync(body =>
        {
            body["station_id"] = "STATION04";
            body["is_active"] = false;
        });
        var good = await client.CreatePositionAsync(noIban, body => body["splits"] = new object[] { new { iban = PagoPaTestSupport.Iban, kind = "primary" } });
        var bad = await client.CreatePositionAsync(noIban);
        var elsewhere = await client.CreatePositionAsync(another);

        using var empty = await client.PostJsonAsync(Positions + "/publish-batch", new { });
        using var unknownConfig = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = Guid.NewGuid(), ids = new[] { good.Id() } });
        using var inactiveConfig = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = inactive, ids = new[] { good.Id() } });
        using var unknownId = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, ids = new[] { Guid.NewGuid() } });
        using var otherConfig = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, ids = new[] { elsewhere.Id() } });
        using var unknownInvoice = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, invoice_ids = new[] { Guid.NewGuid() } });
        using var withoutIban = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = noIban, ids = new[] { good.Id(), bad.Id() } });
        using var typed = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, ids = new[] { "x" }, notify_app_io = "yes" });
        using var goodShown = await client.GetAtAsync($"{Positions}/{good.Id()}");

        var emptyBody = await empty.ReadJsonAsync();
        Assert.True(emptyBody.HasError("config_id") && emptyBody.HasError("ids") && emptyBody.HasError("invoice_ids"));
        Assert.True((await unknownConfig.ReadJsonAsync()).HasError("config_id"));
        Assert.Equal("pagopa_config_inactive", (await inactiveConfig.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.True((await unknownId.ReadJsonAsync()).HasError("ids"));
        Assert.True((await otherConfig.ReadJsonAsync()).HasError("ids"));
        Assert.True((await unknownInvoice.ReadJsonAsync()).HasError("invoice_ids"));
        Assert.Equal("pagopa_no_iban", (await withoutIban.ReadJsonAsync()).GetProperty("code").GetString());
        var typedBody = await typed.ReadJsonAsync();
        Assert.True(typedBody.HasError("ids.0") && typedBody.HasError("notify_app_io"));
        Assert.Equal("draft", (await goodShown.HubDataAsync()).GetProperty("gpd_sync_status").GetString());
    }

    /// <summary>The routes need a session and the module, the writes need write access, and another company's positions cannot be reached.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Positions_AreProtected()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaPositionsAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await owner.CreateConfigAsync();
        var position = await owner.CreatePositionAsync(config);
        var deniedEmail = await factory.AddPagoPaDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var other = await factory.SeedInvoicingWorldAsync("PagoPaPositionsOther");
        using var outsider = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var unauthenticated = await anonymous.GetAtAsync(Positions);
        using var forbidden = await denied.GetAtAsync(Positions);
        using var forbiddenExport = await denied.GetAtAsync(Positions + "/export");
        using var forbiddenByInvoice = await denied.GetAtAsync($"{Positions}/by-invoice/{Guid.NewGuid()}");
        using var forbiddenStore = await denied.PostJsonAsync(Positions, new { });
        using var readOnlyStore = await reader.PostJsonAsync(Positions, new { });
        using var readOnlyPublish = await reader.PostJsonAsync(Positions + "/publish-batch", new { });
        using var read = await reader.GetAtAsync(Positions);
        using var readExport = await reader.GetAtAsync(Positions + "/export");
        using var foreignConfig = await outsider.PostJsonAsync(Positions, new { config_id = config, debtor_full_name = "A", amount_cents = 100, due_date = "2026-07-31" });
        using var foreignPublish = await outsider.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, ids = new[] { position.Id() } });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenExport.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenByInvoice.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnlyPublish.StatusCode);
        Assert.Equal(1, (await read.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.OK, readExport.StatusCode);
        Assert.True((await foreignConfig.ReadJsonAsync()).HasError("config_id"));
        Assert.True((await foreignPublish.ReadJsonAsync()).HasError("config_id"));
    }

    private static string[] Statuses(JsonElement rows) =>
        [.. rows.EnumerateArray().Select(r => r.GetProperty("gpd_sync_status").GetString()!)];
}
