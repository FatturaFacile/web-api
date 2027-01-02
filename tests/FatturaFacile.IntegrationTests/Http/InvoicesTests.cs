// <copyright file="InvoicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoicesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InvoicesTestSupport.Root;

    [Fact]
    public async Task Create_IssuesTheInvoiceWithItsNumberTotalsAndLines()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(Root, InvoicesTestSupport.Body(contact));
        var body = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.EndsWith($"/api/v1/sales/invoices/{body.Id()}", response.Headers.Location!.AbsolutePath, StringComparison.Ordinal);
        Assert.Equal("INV-2026-0001", body.GetProperty("invoice_number").GetString());
        Assert.Equal((2026, 1), (body.GetProperty("fiscal_year").GetInt32(), body.GetProperty("sequential_number").GetInt32()));
        Assert.Equal(("standard", "posted", "unpaid", "IT", "EUR"), (body.GetProperty("invoice_type").GetString(), body.GetProperty("status").GetString(), body.GetProperty("payment_status").GetString(), body.GetProperty("jurisdiction").GetString(), body.GetProperty("currency").GetString()));
        Assert.Equal(("100.00", "0.00", "100.00", "22.00", "122.00"), (body.GetProperty("subtotal").GetString(), body.GetProperty("discount_amount").GetString(), body.GetProperty("total_net").GetString(), body.GetProperty("total_tax").GetString(), body.GetProperty("total_gross").GetString()));
        Assert.Equal(("122.00", "0.00", "1.000000"), (body.GetProperty("receivable_amount").GetString(), body.GetProperty("total_paid").GetString(), body.GetProperty("exchange_rate").GetString()));
        Assert.Equal("Acme", body.GetProperty("contact").GetProperty("name").GetString());
        Assert.NotEqual(JsonValueKind.Null, body.GetProperty("posted_at").ValueKind);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("due_date").ValueKind);
        Assert.False(body.GetProperty("is_deposit").GetBoolean());
        var line = Assert.Single(body.GetProperty("items").EnumerateArray());
        Assert.Equal(("Widget", "2.0000", "50.0000", "22.00", "100.00"), (line.GetProperty("description").GetString(), line.GetProperty("quantity").GetString(), line.GetProperty("unit_price").GetString(), line.GetProperty("tax_rate").GetString(), line.GetProperty("line_total").GetString()));
        Assert.Equal("EA", line.GetProperty("uom").GetString());
    }

    [Fact]
    public async Task Create_NumbersFromTheSeriesAndIgnoresTheNumberOfTheClient()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await client.CreateInvoiceAsync(new { contact_id = contact, invoice_type = "sdi_electronic", invoice_number = "HACKED-1", date = "2026-03-01", currency = "eur", exchange_rate = 1, jurisdiction = "CH", items = new[] { new { description = "A", quantity = 1, unit_price = 10, tax_rate = 8.1 } } });
        var second = await client.CreateInvoiceAsync(contact, date: "2026-04-01");
        var nextYear = await client.CreateInvoiceAsync(contact, date: "2027-01-02");

        Assert.Equal("INV-2026-0001", first.GetProperty("invoice_number").GetString());
        Assert.Equal(("EUR", "CH", "sdi_electronic"), (first.GetProperty("currency").GetString(), first.GetProperty("jurisdiction").GetString(), first.GetProperty("invoice_type").GetString()));
        Assert.Equal("0.81", first.GetProperty("total_tax").GetString());
        Assert.Equal("INV-2026-0002", second.GetProperty("invoice_number").GetString());
        Assert.Equal("INV-2027-0001", nextYear.GetProperty("invoice_number").GetString());
    }

    [Fact]
    public async Task Create_StoresTheOptionalFieldsAndComputesDiscountsAndSplitPayment()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var body = await client.CreateInvoiceAsync(new
        {
            contact_id = contact,
            invoice_type = "standard",
            date = "2026-03-01",
            due_date = "2026-04-01",
            currency = "CHF",
            exchange_rate = 1.5,
            jurisdiction = "CH",
            split_payment = true,
            reverse_charge = true,
            sdi_simplified = true,
            notes = "Optional",
            locale = "de-CH",
            incoterm = "DAP",
            incoterm_place = "Zurich",
            freight_amount = 10.5,
            insurance_amount = 2,
            origin_declaration_text = "Swiss origin",
            duty_exemption_eligible = true,
            items = new[]
            {
                new
                {
                    description = "Machine",
                    quantity = 3,
                    unit_price = 100,
                    tax_rate = 22,
                    discount_percentage = 10,
                    taric_code = "12345678",
                    country_of_origin = "ch",
                    origin_type = "preferential",
                    made_in_label = "Made in Switzerland",
                    competence_start_date = "2026-01-01",
                    competence_end_date = "2026-12-31",
                },
            },
        });

        Assert.Equal(("300.00", "30.00", "270.00", "59.40", "329.40"), (body.GetProperty("subtotal").GetString(), body.GetProperty("discount_amount").GetString(), body.GetProperty("total_net").GetString(), body.GetProperty("total_tax").GetString(), body.GetProperty("total_gross").GetString()));
        Assert.Equal("270.00", body.GetProperty("receivable_amount").GetString());
        Assert.Equal(("1.500000", "document", "2026-04-01"), (body.GetProperty("exchange_rate").GetString(), body.GetProperty("exchange_rate_source").GetString(), body.GetProperty("due_date").GetString()));
        Assert.Equal((true, true, "Optional", "de-CH"), (body.GetProperty("split_payment").GetBoolean(), body.GetProperty("reverse_charge").GetBoolean(), body.GetProperty("notes").GetString(), body.GetProperty("locale").GetString()));
        Assert.Equal(("DAP", "Zurich", "10.50", "2.00"), (body.GetProperty("incoterm").GetString(), body.GetProperty("incoterm_place").GetString(), body.GetProperty("freight_amount").GetString(), body.GetProperty("insurance_amount").GetString()));
        Assert.Equal(("Swiss origin", true), (body.GetProperty("origin_declaration_text").GetString(), body.GetProperty("duty_exemption_eligible").GetBoolean()));
        var line = body.GetProperty("items")[0];
        Assert.Equal(("10.00", "270.00", "12345678", "CH", "preferential"), (line.GetProperty("discount_percentage").GetString(), line.GetProperty("line_total").GetString(), line.GetProperty("taric_code").GetString(), line.GetProperty("country_of_origin").GetString(), line.GetProperty("origin_type").GetString()));
        Assert.Equal(("Made in Switzerland", "2026-01-01", "2026-12-31"), (line.GetProperty("made_in_label").GetString(), line.GetProperty("competence_start_date").GetString(), line.GetProperty("competence_end_date").GetString()));
    }

    [Fact]
    public async Task Create_AProformaStaysADraftOnItsOwnSeries()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var proforma = await client.CreateInvoiceAsync(contact, "proforma");
        var invoice = await client.CreateInvoiceAsync(contact);

        Assert.Equal("PF-2026-0001", proforma.GetProperty("invoice_number").GetString());
        Assert.Equal("draft", proforma.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, proforma.GetProperty("posted_at").ValueKind);
        Assert.Equal("INV-2026-0001", invoice.GetProperty("invoice_number").GetString());
    }

    [Fact]
    public async Task Create_ACreditNote_IsSettledAndCannotCreditMoreThanTheInvoice()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        object Credit(decimal quantity) => new
        {
            contact_id = contact,
            invoice_type = "credit_note",
            related_invoice_id = invoice.Id(),
            date = "2026-03-15",
            currency = "EUR",
            exchange_rate = 1,
            jurisdiction = "IT",
            items = new[] { new { description = "Return", quantity, unit_price = 50, tax_rate = 22 } },
        };

        var first = await client.CreateInvoiceAsync(Credit(1m));
        using var tooMuch = await client.PostAsJsonAsync(Root, Credit(2m));
        var second = await client.CreateInvoiceAsync(Credit(1m));
        using var last = await client.PostAsJsonAsync(Root, Credit(1m));

        Assert.Equal("CN-2026-0001", first.GetProperty("invoice_number").GetString());
        Assert.Equal(("posted", "paid", "61.00", "0.00", invoice.Id()), (first.GetProperty("status").GetString(), first.GetProperty("payment_status").GetString(), first.GetProperty("total_paid").GetString(), first.GetProperty("receivable_amount").GetString(), first.GetProperty("related_invoice_id").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.True((await tooMuch.ReadJsonAsync()).HasError("items"));
        Assert.Equal("CN-2026-0002", second.GetProperty("invoice_number").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, last.StatusCode);
    }

    [Fact]
    public async Task Create_WithoutAnyField_ReportsTheRequiredOnes()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(Root, new { });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var field in new[] { "contact_id", "invoice_type", "date", "currency", "jurisdiction", "items" })
        {
            Assert.True(body.HasError(field), field);
        }
    }

    [Fact]
    public async Task Create_WithWronglyTypedFields_ReportsEveryError()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(Root, new
        {
            contact_id = "x",
            invoice_type = 5,
            related_invoice_id = "x",
            date = "nope",
            due_date = "nope",
            currency = 5,
            exchange_rate = "x",
            payment_term_id = "x",
            jurisdiction = 5,
            split_payment = "x",
            reverse_charge = "x",
            notes = 5,
            items = "x",
        });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var field in new[] { "contact_id", "invoice_type", "related_invoice_id", "date", "due_date", "currency", "exchange_rate", "payment_term_id", "jurisdiction", "split_payment", "reverse_charge", "notes", "items" })
        {
            Assert.True(body.HasError(field), field);
        }
    }

    [Fact]
    public async Task Create_WithInvalidValues_ReportsEveryRuleViolation()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var unknown = Guid.CreateVersion7();

        using var response = await client.PostAsJsonAsync(Root, new
        {
            contact_id = unknown,
            invoice_type = "weird",
            related_invoice_id = unknown,
            date = "2026-03-01",
            due_date = "2026-02-01",
            currency = "EU",
            exchange_rate = 0,
            payment_term_id = unknown,
            jurisdiction = "FR",
            notes = new string('n', 2001),
            locale = "xx",
            free_trade_agreement_id = unknown,
            origin_declaration_text = new string('o', 2001),
            incoterm = "XXX",
            incoterm_place = new string('p', 101),
            freight_amount = -1,
            insurance_amount = -1,
            items = new object[]
            {
                new { product_id = unknown, quantity = 0, unit_price = -1, tax_rate = 101, discount_percentage = 101, taric_code = "123", country_of_origin = "ABC", origin_type = "x", made_in_label = new string('m', 256), competence_start_date = "2026-01-01" },
                new { description = new string('d', 1001), quantity = 1, unit_price = 1, tax_rate = 1, competence_end_date = "2026-01-01" },
                new { description = "Period", quantity = 1, unit_price = 1, tax_rate = 1, competence_start_date = "2026-02-01", competence_end_date = "2026-01-01" },
            },
        });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var field in new[]
        {
            "contact_id", "invoice_type", "related_invoice_id", "due_date", "currency", "exchange_rate", "payment_term_id", "jurisdiction", "notes", "locale",
            "free_trade_agreement_id", "origin_declaration_text", "incoterm", "incoterm_place", "freight_amount", "insurance_amount",
            "items.0.product_id", "items.0.description", "items.0.quantity", "items.0.unit_price", "items.0.tax_rate", "items.0.discount_percentage",
            "items.0.taric_code", "items.0.country_of_origin", "items.0.origin_type", "items.0.made_in_label", "items.0.competence_end_date",
            "items.1.description", "items.1.competence_start_date", "items.2.competence_end_date",
        })
        {
            Assert.True(body.HasError(field), field);
        }
    }

    [Fact]
    public async Task Create_WithAnEmptyItemList_IsRejected()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(Root, new { contact_id = contact, invoice_type = "standard", date = "2026-03-01", currency = "EUR", jurisdiction = "IT", items = Array.Empty<object>() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("items"));
    }

    [Fact]
    public async Task Index_ListsTheNewestInvoicesFirstWithContactAndLinesAndFilters()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var acme = await factory.AddContactAsync(world.Tenant, "Acme");
        var beta = await factory.AddContactAsync(world.Tenant, "Beta");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await client.CreateInvoiceAsync(acme, date: "2026-03-01");
        var second = await client.CreateInvoiceAsync(acme, date: "2026-03-05");
        _ = await client.PayOkAsync(second.Id(), 122m);
        var third = await client.CreateInvoiceAsync(new { contact_id = beta, invoice_type = "standard", date = "2026-03-10", currency = "CHF", exchange_rate = 1.05, jurisdiction = "CH", items = new[] { new { description = "Swiss", quantity = 1, unit_price = 10, tax_rate = 8.1 } } });

        using var all = await client.GetAtAsync(Root);
        using var paid = await client.GetAtAsync($"{Root}?payment_status=paid");
        using var swiss = await client.GetAtAsync($"{Root}?jurisdiction=ch");
        using var byName = await client.GetAtAsync($"{Root}?search=Beta");
        using var byNumber = await client.GetAtAsync($"{Root}?search=INV-2026-0001");
        using var nothing = await client.GetAtAsync($"{Root}?search=Nobody");
        using var paged = await client.GetAtAsync($"{Root}?per_page=1&page=2&sort_by=invoice_number&sort_dir=desc");
        using var values = await client.GetAtAsync($"{Root}?grid_values=status");
        var allBody = await all.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(3, allBody.GetProperty("meta").GetProperty("total").GetInt32());
        var rows = allBody.GetProperty("data").EnumerateArray().ToList();
        Assert.Equal([third.Id(), second.Id(), first.Id()], rows.Select(r => r.Id()));
        Assert.Equal(["Beta", "Acme", "Acme"], rows.Select(r => r.GetProperty("contact").GetProperty("name").GetString()));
        Assert.All(rows, row => Assert.Single(row.GetProperty("items").EnumerateArray()));
        Assert.Equal(second.Id(), Assert.Single((await paid.ReadJsonAsync()).GetProperty("data").EnumerateArray()).Id());
        Assert.Equal(third.Id(), Assert.Single((await swiss.ReadJsonAsync()).GetProperty("data").EnumerateArray()).Id());
        Assert.Equal(third.Id(), Assert.Single((await byName.ReadJsonAsync()).GetProperty("data").EnumerateArray()).Id());
        Assert.Equal(first.Id(), Assert.Single((await byNumber.ReadJsonAsync()).GetProperty("data").EnumerateArray()).Id());
        Assert.Empty((await nothing.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(second.Id(), Assert.Single((await paged.ReadJsonAsync()).GetProperty("data").EnumerateArray()).Id());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Show_ReturnsTheInvoiceWithItsContactAndLines()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);

        using var response = await client.GetAtAsync($"{Root}/{invoice.Id()}");
        using var unknown = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}");
        var body = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(invoice.Id(), body.Id());
        Assert.Equal("Acme", body.GetProperty("contact").GetProperty("name").GetString());
        Assert.Equal("CH", body.GetProperty("contact").GetProperty("country").GetString());
        Assert.Single(body.GetProperty("items").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesTheNotesTheLocaleAndTheDueDateOfAProforma()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var proforma = await client.CreateInvoiceAsync(contact, "proforma");
        var path = $"{Root}/{proforma.Id()}";

        using var patch = await client.PatchAsJsonAsync(path, new { notes = "New notes", locale = "fr-CH", due_date = "2026-05-01" });
        using var put = await client.PutAsJsonAsync(path, new { notes = (string?)null });
        using var cleared = await client.PatchAsJsonAsync(path, new { due_date = (string?)null });
        using var nothing = await client.PatchAsJsonAsync(path, new { });
        var patched = (await patch.ReadJsonAsync()).GetProperty("data");
        var putBody = (await put.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, patch.StatusCode);
        Assert.Equal(("New notes", "fr-CH", "2026-05-01"), (patched.GetProperty("notes").GetString(), patched.GetProperty("locale").GetString(), patched.GetProperty("due_date").GetString()));
        Assert.Equal(JsonValueKind.Null, putBody.GetProperty("notes").ValueKind);
        Assert.Equal("2026-05-01", putBody.GetProperty("due_date").GetString());
        Assert.Equal(JsonValueKind.Null, (await cleared.ReadJsonAsync()).GetProperty("data").GetProperty("due_date").ValueKind);
        Assert.Equal(HttpStatusCode.OK, nothing.StatusCode);
    }

    [Fact]
    public async Task Update_TheDueDateOfAnIssuedInvoiceIsLockedButTheNotesCanChange()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var path = $"{Root}/{invoice.Id()}";

        using var locked = await client.PatchAsJsonAsync(path, new { due_date = "2026-05-01" });
        using var notes = await client.PatchAsJsonAsync(path, new { notes = "Corrected" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        Assert.True((await locked.ReadJsonAsync()).HasError("due_date"));
        Assert.Equal(HttpStatusCode.OK, notes.StatusCode);
        Assert.Equal("Corrected", (await notes.ReadJsonAsync()).GetProperty("data").GetProperty("notes").GetString());
    }

    [Fact]
    public async Task Update_ADueDateBeforeTheDocumentDateIsRejected()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var proforma = await client.CreateInvoiceAsync(contact, "proforma");

        using var response = await client.PatchAsJsonAsync($"{Root}/{proforma.Id()}", new { due_date = "2026-02-01" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("due_date"));
    }

    [Fact]
    public async Task Update_APaidInvoiceIsForbidden()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        _ = await client.PayOkAsync(invoice.Id(), 122m);

        using var response = await client.PatchAsJsonAsync($"{Root}/{invoice.Id()}", new { notes = "Late" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Update_WithInvalidFieldsOrAnUnknownInvoice_IsRejected()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact, "proforma");
        var path = $"{Root}/{invoice.Id()}";

        using var rules = await client.PatchAsJsonAsync(path, new { notes = new string('n', 2001), locale = "xx" });
        using var nullLocale = await client.PatchAsJsonAsync(path, new { locale = (string?)null });
        using var typed = await client.PatchAsJsonAsync(path, new { notes = 5, locale = 5, due_date = "nope" });
        using var unknown = await client.PatchAsJsonAsync($"{Root}/{Guid.CreateVersion7()}", new { notes = "x" });
        var rulesBody = await rules.ReadJsonAsync();
        var typedBody = await typed.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, rules.StatusCode);
        Assert.True(rulesBody.HasError("notes"));
        Assert.True(rulesBody.HasError("locale"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullLocale.StatusCode);
        Assert.True((await nullLocale.ReadJsonAsync()).HasError("locale"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        foreach (var field in new[] { "notes", "locale", "due_date" })
        {
            Assert.True(typedBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Delete_AProformaIsRemoved()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var proforma = await client.CreateInvoiceAsync(contact, "proforma");

        using var response = await client.DeleteAtAsync($"{Root}/{proforma.Id()}");
        using var show = await client.GetAtAsync($"{Root}/{proforma.Id()}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
    }

    [Fact]
    public async Task Delete_AnIssuedInvoiceOrAnUnknownOne_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);

        using var issued = await client.DeleteAtAsync($"{Root}/{invoice.Id()}");
        using var unknown = await client.DeleteAtAsync($"{Root}/{Guid.CreateVersion7()}");
        using var show = await client.GetAtAsync($"{Root}/{invoice.Id()}");

        Assert.Equal(HttpStatusCode.Forbidden, issued.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
    }

    [Fact]
    public async Task Payments_RecordedPartiallyThenInFull_MoveThePaymentStatus()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);

        using var first = await client.PostAsJsonAsync($"{Root}/{invoice.Id()}/payments", new { amount = 50, paid_at = "2026-03-10", payment_method = "MP05", reference = "TRX-1", notes = "Deposit" });
        var partial = await client.GetInvoiceAsync(invoice.Id());
        var second = await client.PayOkAsync(invoice.Id(), 72m);
        var complete = await client.GetInvoiceAsync(invoice.Id());
        using var list = await client.GetAtAsync($"{Root}/{invoice.Id()}/payments");
        var payment = (await first.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(("50.00", "2026-03-10", "MP05", "TRX-1", "Deposit", "payment"), (payment.GetProperty("amount").GetString(), payment.GetProperty("paid_at").GetString(), payment.GetProperty("payment_method").GetString(), payment.GetProperty("reference").GetString(), payment.GetProperty("notes").GetString(), payment.GetProperty("type").GetString()));
        Assert.Equal(invoice.Id(), payment.GetProperty("invoice_id").GetString());
        Assert.Equal(("partially_paid", "50.00"), (partial.GetProperty("payment_status").GetString(), partial.GetProperty("total_paid").GetString()));
        Assert.Equal("72.00", second.GetProperty("amount").GetString());
        Assert.Equal(("paid", "122.00"), (complete.GetProperty("payment_status").GetString(), complete.GetProperty("total_paid").GetString()));
        var rows = (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(["50.00", "72.00"], rows.Select(r => r.GetProperty("amount").GetString()));
    }

    [Fact]
    public async Task Payments_CannotExceedTheOutstandingBalanceOrBeRecordedOnAProforma()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var proforma = await client.CreateInvoiceAsync(contact, "proforma");
        _ = await client.PayOkAsync(invoice.Id(), 100m);

        using var tooMuch = await client.PayAsync(invoice.Id(), 22.01m);
        using var exact = await client.PayAsync(invoice.Id(), 22m);
        using var settled = await client.PayAsync(invoice.Id(), 0.01m);
        using var onProforma = await client.PayAsync(proforma.Id(), 1m);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.True((await tooMuch.ReadJsonAsync()).HasError("amount"));
        Assert.Equal(HttpStatusCode.Created, exact.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, settled.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, onProforma.StatusCode);
        Assert.True((await onProforma.ReadJsonAsync()).HasError("invoice"));
    }

    [Fact]
    public async Task Payments_UnderSplitPayment_CloseTheInvoiceAtTheAmountWithoutVat()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(new { contact_id = contact, invoice_type = "standard", date = "2026-03-01", currency = "EUR", exchange_rate = 1, jurisdiction = "IT", split_payment = true, items = new[] { new { description = "PA", quantity = 2, unit_price = 50, tax_rate = 22 } } });

        _ = await client.PayOkAsync(invoice.Id(), 100m);
        var paid = await client.GetInvoiceAsync(invoice.Id());

        Assert.Equal("100.00", invoice.GetProperty("receivable_amount").GetString());
        Assert.Equal("paid", paid.GetProperty("payment_status").GetString());
    }

    [Fact]
    public async Task Payments_WithInvalidFieldsOrAnUnknownInvoice_AreRejected()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var path = $"{Root}/{invoice.Id()}/payments";

        using var missing = await client.PostAsJsonAsync(path, new { });
        using var rules = await client.PostAsJsonAsync(path, new { amount = 0, paid_at = "2026-03-10", payment_method = "XX", reference = new string('r', 101), notes = new string('n', 2001) });
        using var typed = await client.PostAsJsonAsync(path, new { amount = "x", paid_at = "nope", payment_method = 5, reference = 5, notes = 5 });
        using var unknownPost = await client.PayAsync(Guid.CreateVersion7().ToString(), 1m);
        using var unknownList = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}/payments");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        var missingBody = await missing.ReadJsonAsync();
        Assert.True(missingBody.HasError("amount"));
        Assert.True(missingBody.HasError("paid_at"));
        var rulesBody = await rules.ReadJsonAsync();
        foreach (var field in new[] { "amount", "payment_method", "reference", "notes" })
        {
            Assert.True(rulesBody.HasError(field), field);
        }

        var typedBody = await typed.ReadJsonAsync();
        foreach (var field in new[] { "amount", "paid_at", "payment_method", "reference", "notes" })
        {
            Assert.True(typedBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.NotFound, unknownPost.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownList.StatusCode);
    }

    [Fact]
    public async Task ConvertProforma_CreatesAnInvoiceLinkedToTheProformaOnce()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var proforma = await client.CreateInvoiceAsync(new { contact_id = contact, invoice_type = "proforma", date = "2026-03-01", currency = "CHF", exchange_rate = 1.05, jurisdiction = "CH", reverse_charge = true, notes = "Pro", items = new[] { new { description = "Service", quantity = 3, unit_price = 10, tax_rate = 8.1, discount_percentage = 10 } } });

        using var response = await client.PostAsJsonAsync($"{Root}/{proforma.Id()}/convert-proforma", new { });
        using var again = await client.PostAsJsonAsync($"{Root}/{proforma.Id()}/convert-proforma", new { });
        var invoice = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        // The invoice is dated today: it takes the first number of the current year.
        Assert.Equal(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"INV-{DateTime.UtcNow.Year}-0001"), invoice.GetProperty("invoice_number").GetString());
        Assert.Equal(("standard", "posted", proforma.Id(), "CHF", "CH", true, "Pro"), (invoice.GetProperty("invoice_type").GetString(), invoice.GetProperty("status").GetString(), invoice.GetProperty("proforma_id").GetString(), invoice.GetProperty("currency").GetString(), invoice.GetProperty("jurisdiction").GetString(), invoice.GetProperty("reverse_charge").GetBoolean(), invoice.GetProperty("notes").GetString()));
        var line = Assert.Single(invoice.GetProperty("items").EnumerateArray());
        Assert.Equal(("Service", "3.0000", "10.00", "27.00"), (line.GetProperty("description").GetString(), line.GetProperty("quantity").GetString(), line.GetProperty("discount_percentage").GetString(), line.GetProperty("line_total").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.True((await again.ReadJsonAsync()).HasError("invoice"));
    }

    [Fact]
    public async Task ConvertProforma_OfAnInvoiceOrAnUnknownDocument_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("Invoices");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);

        using var notProforma = await client.PostAsJsonAsync($"{Root}/{invoice.Id()}/convert-proforma", new { });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.CreateVersion7()}/convert-proforma", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notProforma.StatusCode);
        Assert.True((await notProforma.ReadJsonAsync()).HasError("invoice"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }
}
