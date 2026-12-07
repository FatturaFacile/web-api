// <copyright file="LedgerUs1099PaymentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.Us1099TestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerUs1099PaymentsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Payment_IsCreatedAndListedLatestFirst()
    {
        using var world = await factory.SeedVatWorldAsync("U9PayList");
        var recipient = (await world.Client.CreateRecipientAsync(RecipientBody())).Id();

        using var created = await world.Client.PostAsJsonAsync(Us1099PaymentsRoot, PaymentBody(recipient, "2026-03-10", 125.456m));
        var json = await created.ReadJsonAsync();
        _ = await world.Client.CreatePaymentAsync(PaymentBody(recipient, "2026-08-01"));
        _ = await world.Client.CreatePaymentAsync(PaymentBody(recipient, "2025-08-01"));
        var list = await world.Client.ReadDataAsync(Us1099PaymentsRoot);

        var data = json.GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("1099 payment created successfully", json.GetProperty("message").GetString());
        Assert.Equal((recipient, "2026-03-10", "125.46", "USD", "1099-NEC", "1", "check", "REF-1"), (data.GetProperty("recipient_id").GetString(), data.GetProperty("paid_on").GetString(), data.GetProperty("amount").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("form_type").GetString(), data.GetProperty("box").GetString(), data.GetProperty("payment_method").GetString(), data.GetProperty("reference").GetString()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("supplier_payment_id").ValueKind);
        Assert.Equal(["2026-08-01", "2026-03-10", "2025-08-01"], list.EnumerateArray().Select(p => p.GetProperty("paid_on").GetString()!));
    }

    [Fact]
    public async Task Payments_AreFilteredByYearAndRecipient()
    {
        using var world = await factory.SeedVatWorldAsync("U9PayFilter");
        var first = (await world.Client.CreateRecipientAsync(RecipientBody("First"))).Id();
        var second = (await world.Client.CreateRecipientAsync(RecipientBody("Second"))).Id();
        _ = await world.Client.CreatePaymentAsync(PaymentBody(first, "2026-01-01"));
        _ = await world.Client.CreatePaymentAsync(PaymentBody(first, "2025-12-31"));
        _ = await world.Client.CreatePaymentAsync(PaymentBody(second, "2026-12-31"));

        var byYear = await world.Client.ReadDataAsync(Us1099PaymentsRoot + "?year=2026");
        var byRecipient = await world.Client.ReadDataAsync(Us1099PaymentsRoot + "?recipient_id=" + first);
        var both = await world.Client.ReadDataAsync($"{Us1099PaymentsRoot}?year=2026&recipient_id={first}");

        Assert.Equal(2, byYear.GetArrayLength());
        Assert.Equal(2, byRecipient.GetArrayLength());
        Assert.Equal("2026-01-01", Assert.Single(both.EnumerateArray()).GetProperty("paid_on").GetString());
    }

    [Fact]
    public async Task List_RejectsABadYearOrRecipientWith422()
    {
        using var world = await factory.SeedVatWorldAsync("U9PayListInvalid");

        using var early = await world.Client.GetAtAsync(Us1099PaymentsRoot + "?year=1999");
        using var late = await world.Client.GetAtAsync(Us1099PaymentsRoot + "?year=2101");
        using var text = await world.Client.GetAtAsync(Us1099PaymentsRoot + "?year=abc&recipient_id=x");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, late.StatusCode);
        Assert.Equal(["recipient_id", "year"], await Us1099ErrorKeysAsync(text));
    }

    [Fact]
    public async Task Payment_TakesTheDayAndTheAmountOfASupplierPayment()
    {
        using var world = await factory.SeedVatWorldAsync("U9PaySupplier");
        var recipient = (await world.Client.CreateRecipientAsync(RecipientBody())).Id();
        var supplierPayment = await factory.AddSupplierPaymentAsync(world.World.Tenant, new DateOnly(2026, 4, 15), 321.5m);

        var payment = await world.Client.CreatePaymentAsync(new { recipient_id = recipient, supplier_payment_id = supplierPayment, form_type = "1099-NEC", box = "1" });

        Assert.Equal((supplierPayment.ToString(), "2026-04-15", "321.50"), (payment.GetProperty("supplier_payment_id").GetString(), payment.GetProperty("paid_on").GetString(), payment.GetProperty("amount").GetString()));
    }

    [Fact]
    public async Task Create_RejectsSupplierPaymentsThatCannotBeReported()
    {
        using var world = await factory.SeedVatWorldAsync("U9PaySupplierInvalid");
        var recipient = (await world.Client.CreateRecipientAsync(RecipientBody())).Id();
        var reported = await factory.AddSupplierPaymentAsync(world.World.Tenant, new DateOnly(2026, 4, 15), 10m, "FT-A");
        var euro = await factory.AddSupplierPaymentAsync(world.World.Tenant, new DateOnly(2026, 4, 15), 10m, "FT-B", "EUR");
        var noCurrency = await factory.AddSupplierPaymentAsync(world.World.Tenant, new DateOnly(2026, 4, 15), 10m, "FT-C", currency: null);
        var fee = await factory.AddSupplierPaymentAsync(world.World.Tenant, new DateOnly(2026, 4, 15), 10m, "FT-D", type: "bank_fee");
        _ = await world.Client.CreatePaymentAsync(new { recipient_id = recipient, supplier_payment_id = reported, form_type = "1099-NEC", box = "1" });

        using var twice = await world.Client.PostAsJsonAsync(Us1099PaymentsRoot, new { recipient_id = recipient, supplier_payment_id = reported, form_type = "1099-NEC", box = "1" });
        using var unknown = await world.Client.PostAsJsonAsync(Us1099PaymentsRoot, new { recipient_id = recipient, supplier_payment_id = Guid.NewGuid(), form_type = "1099-NEC", box = "1" });
        using var inEuro = await world.Client.PostAsJsonAsync(Us1099PaymentsRoot, new { recipient_id = recipient, supplier_payment_id = euro, form_type = "1099-NEC", box = "1" });
        using var blank = await world.Client.PostAsJsonAsync(Us1099PaymentsRoot, new { recipient_id = recipient, supplier_payment_id = noCurrency, form_type = "1099-NEC", box = "1" });
        using var notAPayment = await world.Client.PostAsJsonAsync(Us1099PaymentsRoot, new { recipient_id = recipient, supplier_payment_id = fee, form_type = "1099-NEC", box = "1" });

        foreach (var response in new[] { twice, unknown, inEuro, blank, notAPayment })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.Equal(["supplier_payment_id"], await Us1099ErrorKeysAsync(response));
        }
    }

    [Fact]
    public async Task Create_RejectsInvalidBodiesWith422()
    {
        using var world = await factory.SeedVatWorldAsync("U9PayInvalid");
        var recipient = (await world.Client.CreateRecipientAsync(RecipientBody())).Id();

        using var empty = await world.Client.PostAsJsonAsync(Us1099PaymentsRoot, new { });
        using var unknownRecipient = await world.Client.PostAsJsonAsync(Us1099PaymentsRoot, PaymentBody(Guid.NewGuid().ToString()));
        using var badAmount = await world.Client.PostAsJsonAsync(Us1099PaymentsRoot, PaymentBody(recipient, amount: 0m));
        using var badForm = await world.Client.PostAsJsonAsync(Us1099PaymentsRoot, PaymentBody(recipient, form: "1099-K"));
        using var wrongBox = await world.Client.PostAsJsonAsync(Us1099PaymentsRoot, PaymentBody(recipient, box: "10"));
        using var rounded = await world.Client.PostAsJsonAsync(Us1099PaymentsRoot, PaymentBody(recipient, amount: 0.001m));
        using var tooLong = await world.Client.PostAsJsonAsync(Us1099PaymentsRoot, new { recipient_id = recipient, paid_on = "2026-01-01", amount = 5, form_type = "1099-NEC", box = new string('1', 11), payment_method = new string('m', 21), reference = new string('r', 121) });
        using var types = await world.Client.PostAsJsonAsync(Us1099PaymentsRoot, new { recipient_id = "x", paid_on = "soon", amount = "much", form_type = 1, box = 2 });

        Assert.All(new[] { empty, unknownRecipient, badAmount, badForm, wrongBox, rounded, tooLong, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["amount", "box", "form_type", "paid_on", "recipient_id"], await Us1099ErrorKeysAsync(empty));
        Assert.Equal(["recipient_id"], await Us1099ErrorKeysAsync(unknownRecipient));
        Assert.Equal(["amount"], await Us1099ErrorKeysAsync(badAmount));
        Assert.Equal(["form_type"], await Us1099ErrorKeysAsync(badForm));
        Assert.Equal(["box"], await Us1099ErrorKeysAsync(wrongBox));
        Assert.Equal(["amount"], await Us1099ErrorKeysAsync(rounded));
        Assert.Equal(["box", "payment_method", "reference"], await Us1099ErrorKeysAsync(tooLong));
        Assert.Equal(["amount", "box", "form_type", "paid_on", "recipient_id"], await Us1099ErrorKeysAsync(types));
    }

    [Fact]
    public async Task Payment_IsUpdatedKeepingTheFieldsThatAreNotSent()
    {
        using var world = await factory.SeedVatWorldAsync("U9PayUpdate");
        var recipient = (await world.Client.CreateRecipientAsync(RecipientBody())).Id();
        var payment = await world.Client.CreatePaymentAsync(PaymentBody(recipient));
        var path = $"{Us1099PaymentsRoot}/{payment.Id()}";

        using var updated = await world.Client.PutAsJsonAsync(path, new { paid_on = "2026-06-01", amount = 50, form_type = "1099-MISC", box = "2", payment_method = (string?)null, reference = "R-2", recipient_id = Guid.NewGuid() });
        var json = await updated.ReadJsonAsync();
        using var untouched = await world.Client.PutAsJsonAsync(path, new { });

        var data = json.GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("1099 payment updated successfully", json.GetProperty("message").GetString());
        Assert.Equal((recipient, "2026-06-01", "50.00", "1099-MISC", "2", "R-2"), (data.GetProperty("recipient_id").GetString(), data.GetProperty("paid_on").GetString(), data.GetProperty("amount").GetString(), data.GetProperty("form_type").GetString(), data.GetProperty("box").GetString(), data.GetProperty("reference").GetString()));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("payment_method").ValueKind);
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
    }

    [Fact]
    public async Task Update_RejectsInvalidBodiesAndUnknownIds()
    {
        using var world = await factory.SeedVatWorldAsync("U9PayUpdateInvalid");
        var recipient = (await world.Client.CreateRecipientAsync(RecipientBody())).Id();
        var payment = await world.Client.CreatePaymentAsync(PaymentBody(recipient));
        var path = $"{Us1099PaymentsRoot}/{payment.Id()}";

        using var blank = await world.Client.PutAsJsonAsync(path, new { paid_on = (string?)null, amount = (decimal?)null, form_type = string.Empty, box = string.Empty });
        using var negative = await world.Client.PutAsJsonAsync(path, new { amount = -1 });
        using var wrongBox = await world.Client.PutAsJsonAsync(path, new { box = "10" });
        using var wrongForm = await world.Client.PutAsJsonAsync(path, new { form_type = "1099-MISC", box = "5" });
        using var missing = await world.Client.PutAsJsonAsync($"{Us1099PaymentsRoot}/{Guid.NewGuid()}", new { amount = 1 });
        using var missingDelete = await world.Client.DeleteAtAsync($"{Us1099PaymentsRoot}/{Guid.NewGuid()}");

        Assert.Equal(["amount", "box", "form_type", "paid_on"], await Us1099ErrorKeysAsync(blank));
        Assert.Equal(["amount"], await Us1099ErrorKeysAsync(negative));
        Assert.Equal(["box"], await Us1099ErrorKeysAsync(wrongBox));
        Assert.Equal(["box"], await Us1099ErrorKeysAsync(wrongForm));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingDelete.StatusCode);
    }

    [Fact]
    public async Task Payment_IsDeletedAndItsSupplierPaymentCanBeReportedAgain()
    {
        using var world = await factory.SeedVatWorldAsync("U9PayDelete");
        var recipient = (await world.Client.CreateRecipientAsync(RecipientBody())).Id();
        var supplierPayment = await factory.AddSupplierPaymentAsync(world.World.Tenant, new DateOnly(2026, 4, 15), 700m);
        var payment = await world.Client.CreatePaymentAsync(new { recipient_id = recipient, supplier_payment_id = supplierPayment, form_type = "1099-NEC", box = "1" });

        using var deleted = await world.Client.DeleteAtAsync($"{Us1099PaymentsRoot}/{payment.Id()}");
        var json = await deleted.ReadJsonAsync();
        using var again = await world.Client.DeleteAtAsync($"{Us1099PaymentsRoot}/{payment.Id()}");
        var list = await world.Client.ReadDataAsync(Us1099PaymentsRoot);
        var offered = await world.Client.ReadDataAsync(Us1099SupplierPaymentsRoot);
        _ = await world.Client.CreatePaymentAsync(new { recipient_id = recipient, supplier_payment_id = supplierPayment, form_type = "1099-NEC", box = "1" });

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("1099 payment deleted successfully", json.GetProperty("message").GetString());
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
        Assert.Equal(supplierPayment.ToString(), Assert.Single(offered.EnumerateArray()).Id());
    }

    [Fact]
    public async Task Payment_OfAnotherTenantIsInvisible()
    {
        using var world = await factory.SeedVatWorldAsync("U9PayIsolation");
        using var other = await factory.SeedVatWorldAsync("U9PayIsolationOther");
        var theirRecipient = (await other.Client.CreateRecipientAsync(RecipientBody())).Id();
        var theirs = await other.Client.CreatePaymentAsync(PaymentBody(theirRecipient));

        var own = await world.Client.ReadDataAsync(Us1099PaymentsRoot);
        using var update = await world.Client.PutAsJsonAsync($"{Us1099PaymentsRoot}/{theirs.Id()}", new { amount = 1 });
        using var delete = await world.Client.DeleteAtAsync($"{Us1099PaymentsRoot}/{theirs.Id()}");

        Assert.Equal(0, own.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }
}
