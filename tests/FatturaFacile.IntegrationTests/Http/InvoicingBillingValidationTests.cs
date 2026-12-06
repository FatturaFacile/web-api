// <copyright file="InvoicingBillingValidationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoicingBillingValidationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string[] OverrideFields = ["date", "due_date", "notes", "payment_method", "payment_terms", "bank_name", "bank_iban"];

    private static readonly string[] RuleFields = ["due_date", "notes", "payment_method", "payment_terms", "bank_name", "bank_iban"];

    [Fact]
    public async Task FromOrder_WithWronglyTypedFields_ReportsEveryError()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillValidation");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.BillOrderAsync(Guid.CreateVersion7().ToString(), new { date = "nope", due_date = "nope", notes = 5, payment_method = 5, payment_terms = 5, bank_name = 5, bank_iban = 5, lines = "x" });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var field in OverrideFields.Append("lines"))
        {
            Assert.True(body.HasError(field), field);
        }
    }

    [Fact]
    public async Task FromOrder_WithInvalidOverrides_ReportsEveryRuleViolation()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillValidation");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.BillOrderAsync(Guid.CreateVersion7().ToString(), OverridesBreakingTheRules());
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var field in RuleFields)
        {
            Assert.True(body.HasError(field), field);
        }

        Assert.False(body.HasError("date"));
    }

    [Fact]
    public async Task FromOrder_WithInvalidLines_ReportsEveryRuleViolation()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillValidation");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var orderId = Guid.CreateVersion7().ToString();
        var line = Guid.CreateVersion7();

        using var empty = await client.BillOrderAsync(orderId, new { lines = Array.Empty<object>() });
        using var missing = await client.BillOrderAsync(orderId, new { lines = new object[] { new { } } });
        using var zero = await client.BillOrderAsync(orderId, new { lines = new[] { new { sales_order_item_id = line, quantity = 0m } } });
        using var negative = await client.BillOrderAsync(orderId, new { lines = new[] { new { sales_order_item_id = line, quantity = -1m } } });
        using var typed = await client.BillOrderAsync(orderId, new { lines = new[] { new { sales_order_item_id = "x", quantity = "x" } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("lines"));
        var missingBody = await missing.ReadJsonAsync();
        Assert.True(missingBody.HasError("lines.0.sales_order_item_id"));
        Assert.True(missingBody.HasError("lines.0.quantity"));
        Assert.True((await zero.ReadJsonAsync()).HasError("lines.0.quantity"));
        Assert.True((await negative.ReadJsonAsync()).HasError("lines.0.quantity"));
        var typedBody = await typed.ReadJsonAsync();
        Assert.True(typedBody.HasError("lines.0.sales_order_item_id"));
        Assert.True(typedBody.HasError("lines.0.quantity"));
    }

    [Fact]
    public async Task FromDelivery_WithWronglyTypedOrInvalidOverrides_ReportsEveryError()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillValidation");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var noteId = Guid.CreateVersion7().ToString();

        using var typed = await client.BillNoteAsync(noteId, new { date = "nope", due_date = "nope", notes = 5, payment_method = 5, payment_terms = 5, bank_name = 5, bank_iban = 5 });
        using var rules = await client.BillNoteAsync(noteId, OverridesBreakingTheRules());
        var typedBody = await typed.ReadJsonAsync();
        var rulesBody = await rules.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        foreach (var field in OverrideFields)
        {
            Assert.True(typedBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, rules.StatusCode);
        foreach (var field in RuleFields)
        {
            Assert.True(rulesBody.HasError(field), field);
        }
    }

    [Fact]
    public async Task DownPayment_WithoutOrWithBothPercentageAndAmount_IsRejected()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillValidation");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var orderId = Guid.CreateVersion7().ToString();

        using var neither = await client.DownPaymentAsync(orderId, new { });
        using var both = await client.DownPaymentAsync(orderId, new { percentage = 10m, amount = 10m });
        var neitherBody = await neither.ReadJsonAsync();
        var bothBody = await both.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, neither.StatusCode);
        Assert.True(neitherBody.HasError("percentage"));
        Assert.True(neitherBody.HasError("amount"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, both.StatusCode);
        Assert.True(bothBody.HasError("percentage"));
        Assert.True(bothBody.HasError("amount"));
    }

    [Fact]
    public async Task DownPayment_WithValuesOutOfRange_ReportsEveryRuleViolation()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillValidation");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var orderId = Guid.CreateVersion7().ToString();

        using var zero = await client.DownPaymentAsync(orderId, new { percentage = 0m });
        using var negative = await client.DownPaymentAsync(orderId, new { percentage = -5m });
        using var tooMuch = await client.DownPaymentAsync(orderId, new { percentage = 100.5m });
        using var zeroAmount = await client.DownPaymentAsync(orderId, new { amount = 0m });
        using var negativeAmount = await client.DownPaymentAsync(orderId, new { amount = -1m });
        using var decimals = await client.DownPaymentAsync(orderId, new { amount = 1.234m });

        foreach (var response in new[] { zero, negative, tooMuch })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("percentage"));
        }

        foreach (var response in new[] { zeroAmount, negativeAmount, decimals })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("amount"));
        }
    }

    [Fact]
    public async Task DownPayment_WithWronglyTypedOrInvalidOverrides_ReportsEveryError()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillValidation");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var orderId = Guid.CreateVersion7().ToString();

        using var typed = await client.DownPaymentAsync(orderId, new { percentage = "x", amount = "x", date = "nope", due_date = "nope", notes = 5, payment_method = 5, payment_terms = 5, bank_name = 5, bank_iban = 5 });
        using var rules = await client.DownPaymentAsync(orderId, new { percentage = 10m, date = "2026-03-10", due_date = "2026-03-01", notes = new string('n', 2001), payment_method = "ABCDE", payment_terms = "ABCDE", bank_name = new string('b', 256), bank_iban = new string('i', 35) });
        var typedBody = await typed.ReadJsonAsync();
        var rulesBody = await rules.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        foreach (var field in OverrideFields.Concat(["percentage", "amount"]))
        {
            Assert.True(typedBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, rules.StatusCode);
        foreach (var field in RuleFields)
        {
            Assert.True(rulesBody.HasError(field), field);
        }
    }

    [Fact]
    public async Task Deferred_WithoutOrWithInvalidDeliveryNoteIds_ReportsEveryError()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillValidation");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var unknown = Guid.CreateVersion7().ToString();

        using var missing = await client.DeferredAsync(new { });
        using var nothing = await client.DeferredAsync(new { delivery_note_ids = (string[]?)null });
        using var empty = await client.DeferredAsync(new { delivery_note_ids = Array.Empty<string>() });
        using var notAnArray = await client.DeferredAsync(new { delivery_note_ids = "x" });
        using var notStrings = await client.DeferredAsync(new { delivery_note_ids = new object[] { 5 } });
        using var tooMany = await client.DeferredAsync(new { delivery_note_ids = Enumerable.Range(0, 201).Select(_ => Guid.CreateVersion7().ToString()).ToArray() });
        using var entries = await client.DeferredAsync(new { delivery_note_ids = new[] { "not-a-uuid", unknown, unknown } });

        foreach (var response in new[] { missing, nothing, empty, notAnArray, tooMany })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("delivery_note_ids"));
        }

        Assert.True((await notStrings.ReadJsonAsync()).HasError("delivery_note_ids.0"));
        var entriesBody = await entries.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, entries.StatusCode);
        Assert.True(entriesBody.HasError("delivery_note_ids.0"));
        Assert.True(entriesBody.HasError("delivery_note_ids.1"));
        Assert.True(entriesBody.HasError("delivery_note_ids.2"));
        Assert.Contains("valid UUID", entriesBody.ErrorText("delivery_note_ids.0"), StringComparison.Ordinal);
        Assert.Contains("invalid", entriesBody.ErrorText("delivery_note_ids.1"), StringComparison.Ordinal);
        Assert.Contains("duplicate", entriesBody.ErrorText("delivery_note_ids.2"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Deferred_WithWronglyTypedOrInvalidOverrides_ReportsEveryError()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillValidation");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ids = new[] { Guid.CreateVersion7().ToString() };

        using var typed = await client.DeferredAsync(new { delivery_note_ids = ids, date = "nope", due_date = "nope", notes = 5, payment_method = 5, payment_terms = 5, bank_name = 5, bank_iban = 5 });
        using var rules = await client.DeferredAsync(new { delivery_note_ids = ids, date = "2026-03-10", due_date = "2026-03-01", notes = new string('n', 2001), payment_method = "ABCDE", payment_terms = "ABCDE", bank_name = new string('b', 256), bank_iban = new string('i', 35) });
        var typedBody = await typed.ReadJsonAsync();
        var rulesBody = await rules.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        foreach (var field in OverrideFields)
        {
            Assert.True(typedBody.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, rules.StatusCode);
        foreach (var field in RuleFields)
        {
            Assert.True(rulesBody.HasError(field), field);
        }
    }

    [Fact]
    public async Task DeferredRun_WithoutTheUpToDateOrWithWronglyTypedFields_IsRejected()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillValidation");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await client.DeferredRunAsync(new { });
        using var typed = await client.DeferredRunAsync(new { up_to_date = "nope", contact_id = "x", date = "nope", due_date = "nope" });
        var typedBody = await typed.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("up_to_date"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        foreach (var field in new[] { "up_to_date", "contact_id", "date", "due_date" })
        {
            Assert.True(typedBody.HasError(field), field);
        }
    }

    [Fact]
    public async Task DeferredRun_WithAnUnknownCustomerOrDatesBeforeTheUpToDate_IsRejected()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillValidation");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.DeferredRunAsync(new { up_to_date = "2026-03-31", contact_id = Guid.CreateVersion7(), date = "2026-03-30", due_date = "2026-03-30" });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True(body.HasError("contact_id"));
        Assert.True(body.HasError("date"));
        Assert.True(body.HasError("due_date"));
    }

    private static object OverridesBreakingTheRules() => new
    {
        date = "2026-03-10",
        due_date = "2026-03-01",
        notes = new string('n', 2001),
        payment_method = "ABCDE",
        payment_terms = "ABCDE",
        bank_name = new string('b', 256),
        bank_iban = new string('i', 35),
    };
}
