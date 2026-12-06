// <copyright file="InvoiceInstallmentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoiceInstallmentsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task PaymentTermWithSeveralInstallments_SplitsTheAmountDueAndTheDueDateBecomesTheLastOne()
    {
        var world = await factory.SeedInvoicingWorldAsync("Installments");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var term = await client.CreatePaymentTermAsync(30, endOfMonth: false, (40m, 30), (60m, 60));

        var invoice = await client.CreateInvoiceAsync(InvoiceBody(contact, term));
        var schedule = await client.InstallmentsOkAsync(invoice.Id());

        Assert.Equal(("2026-04-30", term), (invoice.GetProperty("due_date").GetString(), invoice.GetProperty("payment_term_id").GetString()));
        Assert.Equal((invoice.Id(), "EUR"), (schedule.GetProperty("invoice_id").GetString(), schedule.GetProperty("currency").GetString()));
        var rows = Rows(schedule);
        Assert.Equal([1, 2], rows.Select(r => r.GetProperty("sequence").GetInt32()));
        Assert.Equal(["2026-03-31", "2026-04-30"], rows.Select(r => r.GetProperty("due_date").GetString()));
        Assert.Equal(["48.80", "73.20"], rows.Select(r => r.GetProperty("amount").GetString()));
        Assert.Equal(["0.00", "0.00"], rows.Select(r => r.GetProperty("paid").GetString()));
        Assert.Equal(["48.80", "73.20"], rows.Select(r => r.GetProperty("open").GetString()));
    }

    [Fact]
    public async Task PaidAmounts_AreAppliedToTheEarliestInstallmentsFirst()
    {
        var world = await factory.SeedInvoicingWorldAsync("Installments");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var term = await client.CreatePaymentTermAsync(30, endOfMonth: false, (40m, 30), (60m, 60));
        var invoice = await client.CreateInvoiceAsync(InvoiceBody(contact, term));

        _ = await client.PayOkAsync(invoice.Id(), 30m);
        var partial = Rows(await client.InstallmentsOkAsync(invoice.Id()));
        _ = await client.PayOkAsync(invoice.Id(), 30m);
        var spilled = Rows(await client.InstallmentsOkAsync(invoice.Id()));
        _ = await client.PayOkAsync(invoice.Id(), 62m);
        var settled = Rows(await client.InstallmentsOkAsync(invoice.Id()));

        Assert.Equal(["30.00", "0.00"], partial.Select(r => r.GetProperty("paid").GetString()));
        Assert.Equal(["18.80", "73.20"], partial.Select(r => r.GetProperty("open").GetString()));
        Assert.Equal(["48.80", "11.20"], spilled.Select(r => r.GetProperty("paid").GetString()));
        Assert.Equal(["0.00", "62.00"], spilled.Select(r => r.GetProperty("open").GetString()));
        Assert.Equal(["48.80", "73.20"], settled.Select(r => r.GetProperty("paid").GetString()));
        Assert.Equal(["0.00", "0.00"], settled.Select(r => r.GetProperty("open").GetString()));
    }

    [Fact]
    public async Task Installments_TheLastOneTakesTheRoundingRemainder()
    {
        var world = await factory.SeedInvoicingWorldAsync("Installments");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var term = await client.CreatePaymentTermAsync(30, endOfMonth: false, (33.33m, 30), (33.33m, 60), (33.34m, 90));

        var invoice = await client.CreateInvoiceAsync(InvoiceBody(contact, term));
        var rows = Rows(await client.InstallmentsOkAsync(invoice.Id()));

        Assert.Equal(["40.66", "40.66", "40.68"], rows.Select(r => r.GetProperty("amount").GetString()));
        Assert.Equal(122m, rows.Sum(r => r.GetProperty("amount").AsDecimal()));
    }

    [Fact]
    public async Task PaymentTermOfTheEndOfTheMonth_MovesTheDueDatesToTheLastDayOfTheMonth()
    {
        var world = await factory.SeedInvoicingWorldAsync("Installments");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var term = await client.CreatePaymentTermAsync(45, endOfMonth: true);

        var invoice = await client.CreateInvoiceAsync(InvoiceBody(contact, term));
        var rows = Rows(await client.InstallmentsOkAsync(invoice.Id()));

        var row = Assert.Single(rows);
        Assert.Equal(("2026-04-30", "122.00"), (row.GetProperty("due_date").GetString(), row.GetProperty("amount").GetString()));
        Assert.Equal("2026-04-30", invoice.GetProperty("due_date").GetString());
    }

    [Fact]
    public async Task PaymentTermWithoutInstallments_DueAfterTheDaysOfTheTerm()
    {
        var world = await factory.SeedInvoicingWorldAsync("Installments");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var term = await client.CreatePaymentTermAsync(30, endOfMonth: false);

        var invoice = await client.CreateInvoiceAsync(InvoiceBody(contact, term));
        var rows = Rows(await client.InstallmentsOkAsync(invoice.Id()));

        var row = Assert.Single(rows);
        Assert.Equal((1, "2026-03-31", "122.00"), (row.GetProperty("sequence").GetInt32(), row.GetProperty("due_date").GetString(), row.GetProperty("amount").GetString()));
    }

    [Fact]
    public async Task PaymentTermUnderSplitPayment_SplitsTheAmountWithoutVat()
    {
        var world = await factory.SeedInvoicingWorldAsync("Installments");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var term = await client.CreatePaymentTermAsync(30, endOfMonth: false, (50m, 30), (50m, 60));

        var invoice = await client.CreateInvoiceAsync(InvoiceBody(contact, term, splitPayment: true));
        var rows = Rows(await client.InstallmentsOkAsync(invoice.Id()));

        Assert.Equal(["50.00", "50.00"], rows.Select(r => r.GetProperty("amount").GetString()));
    }

    [Fact]
    public async Task InvoiceWithoutAPaymentTerm_HasASingleInstallmentOnItsDueDate()
    {
        var world = await factory.SeedInvoicingWorldAsync("Installments");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var withDueDate = await client.CreateInvoiceAsync(contact, dueDate: "2026-04-01");
        var withoutDueDate = await client.CreateInvoiceAsync(contact);
        _ = await client.PayOkAsync(withDueDate.Id(), 22m);

        var dated = Assert.Single(Rows(await client.InstallmentsOkAsync(withDueDate.Id())));
        var undated = Assert.Single(Rows(await client.InstallmentsOkAsync(withoutDueDate.Id())));

        Assert.Equal(("2026-04-01", "122.00", "22.00", "100.00"), (dated.GetProperty("due_date").GetString(), dated.GetProperty("amount").GetString(), dated.GetProperty("paid").GetString(), dated.GetProperty("open").GetString()));
        Assert.Equal(JsonValueKind.Null, undated.GetProperty("due_date").ValueKind);
        Assert.Equal(("122.00", "0.00"), (undated.GetProperty("amount").GetString(), undated.GetProperty("paid").GetString()));
    }

    [Fact]
    public async Task CreditNote_HasASettledInstallment()
    {
        var world = await factory.SeedInvoicingWorldAsync("Installments");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var original = await client.CreateInvoiceAsync(contact);
        var note = await client.CreateAsync(InvoicingTestSupport.CreditNotesRoot, new { original_invoice_id = original.Id(), date = "2026-04-01", items = new[] { new { description = "Return", quantity = 1, unit_price = 50, tax_rate = 22 } } });

        var row = Assert.Single(Rows(await client.InstallmentsOkAsync(note.Id())));

        Assert.Equal(("61.00", "61.00", "0.00"), (row.GetProperty("amount").GetString(), row.GetProperty("paid").GetString(), row.GetProperty("open").GetString()));
    }

    [Fact]
    public async Task Installments_OfAnUnknownInvoice_AreNotFound()
    {
        var world = await factory.SeedInvoicingWorldAsync("Installments");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.InstallmentsAsync(Guid.CreateVersion7().ToString());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithAPaymentTermOfAnotherTenant_IsRejected()
    {
        var world = await factory.SeedInvoicingWorldAsync("Installments");
        var other = await factory.SeedInvoicingWorldAsync("InstallmentsOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreignTerm = await intruder.CreatePaymentTermAsync(30, endOfMonth: false, (100m, 30));

        using var response = await client.PostAsJsonAsync(InvoicesTestSupport.Root, InvoiceBody(contact, foreignTerm));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("payment_term_id"));
    }

    private static object InvoiceBody(Guid contact, string term, bool splitPayment = false) => new
    {
        contact_id = contact,
        invoice_type = "standard",
        date = "2026-03-01",
        currency = "EUR",
        jurisdiction = "IT",
        payment_term_id = term,
        split_payment = splitPayment,
        items = new[] { new { description = "Widget", quantity = 2m, unit_price = 50m, tax_rate = 22m } },
    };

    private static List<JsonElement> Rows(JsonElement schedule) => [.. schedule.GetProperty("installments").EnumerateArray()];
}
