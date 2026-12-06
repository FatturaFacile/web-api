// <copyright file="BlanketAgreementsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.BlanketAgreementsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class BlanketAgreementsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Lifecycle_StoresReadsUpdatesActivatesSuspendsAndCloses()
    {
        var (client, _, contact) = await SeedAsync("BaLife");
        using var http = client;

        using var store = await http.PostAsJsonAsync(Root, Body(contact));
        var created = (await store.ReadJsonAsync()).GetProperty("data");
        var id = created.Id();
        using var show = await http.GetAtAsync($"{Root}/{id}");
        var shown = (await show.ReadJsonAsync()).GetProperty("data");
        using var put = await http.PutAsJsonAsync($"{Root}/{id}", new { notes = "Updated", lines = new[] { Line("Only", 5m, 10m) } });
        var updated = (await put.ReadJsonAsync()).GetProperty("data");
        using var activate = await http.PostActionAsync($"{Root}/{id}/activate");
        var active = (await activate.ReadJsonAsync()).GetProperty("data");
        using var lockedPut = await http.PutAsJsonAsync($"{Root}/{id}", new { notes = "Too late" });
        using var suspend = await http.PostActionAsync($"{Root}/{id}/suspend");
        var suspended = (await suspend.ReadJsonAsync()).GetProperty("data");
        using var reactivate = await http.PostActionAsync($"{Root}/{id}/activate");
        using var close = await http.PostActionAsync($"{Root}/{id}/close");
        var closed = (await close.ReadJsonAsync()).GetProperty("data");
        using var activateClosed = await http.PostActionAsync($"{Root}/{id}/activate");
        using var suspendClosed = await http.PostActionAsync($"{Root}/{id}/suspend");
        using var closeClosed = await http.PostActionAsync($"{Root}/{id}/close");

        Assert.Equal(HttpStatusCode.Created, store.StatusCode);
        Assert.EndsWith($"{Root}/{id}", store.Headers.Location!.ToString(), StringComparison.Ordinal);
        Assert.Equal(("draft", "quantity_based", "Acme", "EUR"), (created.GetProperty("status").GetString(), created.GetProperty("agreement_type").GetString(), created.GetProperty("customer_name").GetString(), created.GetProperty("currency_code").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(created.GetProperty("agreement_number").GetString()));
        Assert.Equal(contact.ToString(), created.GetProperty("contact_id").GetString());
        Assert.Equal((1900m, 0m, 1900m, 0m), (created.GetProperty("total_committed_amount").AsDecimal(), created.GetProperty("total_called_off_amount").AsDecimal(), created.GetProperty("remaining_amount").AsDecimal(), created.GetProperty("called_off_percentage").AsDecimal()));
        Assert.InRange(created.GetProperty("days_to_expiry").GetInt32(), 299, 301);
        Assert.Equal(("30 days", "DAP", "Frame contract"), (created.GetProperty("payment_terms").GetString(), created.GetProperty("incoterms").GetString(), created.GetProperty("notes").GetString()));
        var lines = created.GetProperty("lines");
        Assert.Equal(2, lines.GetArrayLength());
        Assert.Equal(("Widget", 1, "PCS", 100m, 1000m), (lines[0].GetProperty("description").GetString(), lines[0].GetProperty("line_number").GetInt32(), lines[0].GetProperty("unit_of_measure").GetString(), lines[0].GetProperty("target_quantity").AsDecimal(), lines[0].GetProperty("target_amount").AsDecimal()));
        Assert.Equal((10m, 900m, 50m), (lines[1].GetProperty("discount_percent").AsDecimal(), lines[1].GetProperty("target_amount").AsDecimal(), lines[1].GetProperty("remaining_quantity").AsDecimal()));
        Assert.Equal(JsonValueKind.Array, lines[0].GetProperty("delivery_schedule").ValueKind);
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(id, shown.Id());
        Assert.Equal(2, shown.GetProperty("lines").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal(("Updated", 50m, 1), (updated.GetProperty("notes").GetString(), updated.GetProperty("total_committed_amount").AsDecimal(), updated.GetProperty("lines").GetArrayLength()));
        Assert.Equal(HttpStatusCode.OK, activate.StatusCode);
        Assert.Equal("active", active.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, active.GetProperty("activated_at").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lockedPut.StatusCode);
        Assert.True((await lockedPut.ReadJsonAsync()).HasError("status"));
        Assert.Equal("suspended", suspended.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, reactivate.StatusCode);
        Assert.Equal("closed", closed.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, closed.GetProperty("closed_at").ValueKind);
        foreach (var refused in new[] { activateClosed, suspendClosed, closeClosed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
            Assert.True((await refused.ReadJsonAsync()).HasError("status"));
        }
    }

    [Fact]
    public async Task Store_AppliesTheDefaultTermsAndAcceptsAValueBasedAgreement()
    {
        var (client, _, contact) = await SeedAsync("BaDefaults");
        using var http = client;
        var minimal = new
        {
            contact_id = contact,
            agreement_type = "quantity_based",
            valid_from = DateText(0),
            valid_to = DateText(30),
            lines = new[] { new { description = "Bare", target_quantity = 3m, unit_price = 2m, tax_rate = 0m } },
        };

        var defaults = await http.CreateAsync(Root, minimal);
        var valued = await http.CreateAsync(Root, ValueBody(contact));

        Assert.Equal(("EUR", 1m, "fixed_contract_price", 0m), (defaults.GetProperty("currency_code").GetString(), defaults.GetProperty("exchange_rate").AsDecimal(), defaults.GetProperty("pricing_lock_mode").GetString(), defaults.GetProperty("over_release_tolerance_percent").AsDecimal()));
        Assert.Equal(6m, defaults.GetProperty("total_committed_amount").AsDecimal());
        var bare = defaults.GetProperty("lines")[0];
        Assert.Equal(("EA", JsonValueKind.Null), (bare.GetProperty("unit_of_measure").GetString(), bare.GetProperty("delivery_schedule").ValueKind));
        Assert.Equal(("value_based", 5000m), (valued.GetProperty("agreement_type").GetString(), valued.GetProperty("total_committed_amount").AsDecimal()));
        Assert.Equal(1000m, valued.GetProperty("lines")[0].GetProperty("target_amount").AsDecimal());
    }

    [Fact]
    public async Task Index_FiltersByContactStatusAndExpiry()
    {
        var (client, world, acme) = await SeedAsync("BaFilters");
        using var http = client;
        var beta = await factory.AddContactAsync(world.Tenant, "Beta");
        var near = await http.CreateActiveAgreementAsync(Body(acme, validToOffset: 10));
        var far = await http.CreateActiveAgreementAsync(Body(acme, validToOffset: 200));
        var draft = await http.CreateAsync(Root, Body(beta, validToOffset: 5));

        using var all = await http.GetAtAsync(Root);
        using var byContact = await http.GetAtAsync($"{Root}?contact_id={beta}");
        using var byStatus = await http.GetAtAsync($"{Root}?status=active");
        using var byDraft = await http.GetAtAsync($"{Root}?status=draft");
        using var expiring = await http.GetAtAsync($"{Root}?expiring_within_days=30");
        using var wide = await http.GetAtAsync($"{Root}?expiring_within_days=365");
        using var zero = await http.GetAtAsync($"{Root}?expiring_within_days=0");
        using var combined = await http.GetAtAsync($"{Root}?contact_id={acme}&status=active&expiring_within_days=30");
        using var invalid = await http.GetAtAsync($"{Root}?expiring_within_days=abc");
        using var unknownContact = await http.GetAtAsync($"{Root}?contact_id=not-a-guid");

        var allBody = await all.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(Sorted(near.Id(), far.Id(), draft.Id()), Sorted(allBody.Strings("id")));
        Assert.Equal([draft.Id()], (await byContact.ReadJsonAsync()).Strings("id"));
        Assert.Equal(Sorted(near.Id(), far.Id()), Sorted((await byStatus.ReadJsonAsync()).Strings("id")));
        Assert.Equal([draft.Id()], (await byDraft.ReadJsonAsync()).Strings("id"));
        Assert.Equal([near.Id()], (await expiring.ReadJsonAsync()).Strings("id"));
        Assert.Equal(Sorted(near.Id(), far.Id()), Sorted((await wide.ReadJsonAsync()).Strings("id")));
        Assert.Equal(3, (await zero.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal([near.Id()], (await combined.ReadJsonAsync()).Strings("id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).HasError("expiring_within_days"));
        Assert.Empty((await unknownContact.ReadJsonAsync()).Strings("id"));
        var row = allBody.GetProperty("data").EnumerateArray().Single(r => string.Equals(r.Id(), draft.Id(), StringComparison.Ordinal));
        Assert.Equal("Beta", row.GetProperty("customer_name").GetString());
        var nearRow = allBody.GetProperty("data").EnumerateArray().Single(r => string.Equals(r.Id(), near.Id(), StringComparison.Ordinal));
        Assert.InRange(nearRow.GetProperty("days_to_expiry").GetInt32(), 9, 11);
        Assert.False(nearRow.TryGetProperty("lines", out _));
    }

    [Fact]
    public async Task Index_SupportsTheGridProtocol()
    {
        var (client, _, contact) = await SeedAsync("BaGrid");
        using var http = client;
        var near = await http.CreateActiveAgreementAsync(Body(contact, validToOffset: 10));
        var far = await http.CreateActiveAgreementAsync(Body(contact, validToOffset: 200));
        var draft = await http.CreateAsync(Root, Body(contact, validToOffset: 5));

        using var descending = await http.GetAtAsync($"{Root}?sort_by=valid_to&sort_dir=desc");
        using var ascending = await http.GetAtAsync($"{Root}?sort_by=valid_to&sort_dir=asc");
        using var page = await http.GetAtAsync($"{Root}?sort_by=valid_to&sort_dir=desc&per_page=2&page=2");
        using var filtered = await http.GetAtAsync($"{Root}?filter[status][]=draft");
        using var values = await http.GetAtAsync($"{Root}?grid_values=status");

        Assert.Equal([far.Id(), near.Id(), draft.Id()], (await descending.ReadJsonAsync()).Strings("id"));
        Assert.Equal([draft.Id(), near.Id(), far.Id()], (await ascending.ReadJsonAsync()).Strings("id"));
        var pageBody = await page.ReadJsonAsync();
        var meta = pageBody.GetProperty("meta");
        Assert.Equal([draft.Id()], pageBody.Strings("id"));
        Assert.Equal((2, 2, 3, 2), (meta.GetProperty("current_page").GetInt32(), meta.GetProperty("per_page").GetInt32(), meta.GetProperty("total").GetInt32(), meta.GetProperty("last_page").GetInt32()));
        Assert.Equal([draft.Id()], (await filtered.ReadJsonAsync()).Strings("id"));
        var valuesBody = await values.ReadJsonAsync();
        Assert.Equal("status", valuesBody.GetProperty("meta").GetProperty("column").GetString());
        var counts = valuesBody.GetProperty("data").EnumerateArray().ToDictionary(v => v.GetProperty("value").GetString()!, v => v.GetProperty("count").GetInt32(), StringComparer.Ordinal);
        Assert.Equal(new Dictionary<string, int>(StringComparer.Ordinal) { ["active"] = 2, ["draft"] = 1 }, counts);
    }

    [Fact]
    public async Task CallOff_CreatesTheOrderAndCancellingItGivesTheBalanceBack()
    {
        var (client, world, contact) = await SeedAsync("BaCallOff");
        using var http = client;
        var warehouse = await factory.AddWarehouseAsync(world.Tenant);
        var agreement = await http.CreateActiveAgreementAsync(Body(contact));
        var lines = agreement.LineIds();
        var body = new
        {
            lines = new[] { Release(lines[0], quantity: 40m), Release(lines[1], quantity: 5m) },
            warehouse_id = warehouse,
            requested_delivery_date = DateText(20),
            notes = "Urgent",
        };

        using var callOff = await http.PostAsJsonAsync($"{Root}/{agreement.Id()}/call-off", body);
        var order = (await callOff.ReadJsonAsync()).GetProperty("data");
        var afterCallOff = await http.GetAgreementAsync(agreement.Id());
        using var showOrder = await http.GetAtAsync($"{SalesOrdersTestSupport.Root}/{order.Id()}");
        using var cancel = await http.PostAsJsonAsync($"{SalesOrdersTestSupport.Root}/{order.Id()}/cancel", new { reason = "Customer request" });
        var afterCancel = await http.GetAgreementAsync(agreement.Id());

        Assert.Equal(HttpStatusCode.Created, callOff.StatusCode);
        Assert.Equal(("call_off", agreement.Id(), "draft", contact.ToString()), (order.GetProperty("order_type").GetString(), order.GetProperty("blanket_agreement_id").GetString(), order.GetProperty("status").GetString(), order.GetProperty("contact_id").GetString()));
        Assert.Equal((warehouse.ToString(), "Urgent", "30 days", "EUR"), (order.GetProperty("warehouse_id").GetString(), order.GetProperty("notes").GetString(), order.GetProperty("payment_terms").GetString(), order.GetProperty("currency").GetString()));
        Assert.Equal(DateText(20), order.GetProperty("requested_delivery_date").GetString());
        Assert.NotEqual(JsonValueKind.Null, order.GetProperty("due_date").ValueKind);
        Assert.Equal(490m, order.GetProperty("total_net").AsDecimal());
        var items = order.GetProperty("items");
        Assert.Equal(2, items.GetArrayLength());
        Assert.Equal([lines[0], lines[1]], items.EnumerateArray().Select(i => i.GetProperty("blanket_agreement_line_id").GetString()));
        Assert.Equal([40m, 5m], items.EnumerateArray().Select(i => i.GetProperty("quantity").AsDecimal()));
        var first = afterCallOff.GetProperty("lines")[0];
        var second = afterCallOff.GetProperty("lines")[1];
        Assert.Equal((40m, 60m, 400m), (first.GetProperty("called_off_quantity").AsDecimal(), first.GetProperty("remaining_quantity").AsDecimal(), first.GetProperty("called_off_amount").AsDecimal()));
        Assert.Equal((5m, 45m, 90m), (second.GetProperty("called_off_quantity").AsDecimal(), second.GetProperty("remaining_quantity").AsDecimal(), second.GetProperty("called_off_amount").AsDecimal()));
        Assert.Equal((490m, 1410m, 25.78m, "active"), (afterCallOff.GetProperty("total_called_off_amount").AsDecimal(), afterCallOff.GetProperty("remaining_amount").AsDecimal(), afterCallOff.GetProperty("called_off_percentage").AsDecimal(), afterCallOff.GetProperty("status").GetString()));
        Assert.Equal(HttpStatusCode.OK, showOrder.StatusCode);
        Assert.Equal("call_off", (await showOrder.ReadJsonAsync()).GetProperty("data").GetProperty("order_type").GetString());
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        Assert.Equal((0m, 0m, 0m, "active"), (afterCancel.GetProperty("total_called_off_amount").AsDecimal(), afterCancel.GetProperty("lines")[0].GetProperty("called_off_quantity").AsDecimal(), afterCancel.GetProperty("lines")[1].GetProperty("called_off_amount").AsDecimal(), afterCancel.GetProperty("status").GetString()));
    }

    [Fact]
    public async Task CallOff_ExhaustsTheAgreementAndCancellingTheOrderReactivatesIt()
    {
        var (client, _, contact) = await SeedAsync("BaExhaust");
        using var http = client;
        var agreement = await http.CreateActiveAgreementAsync(Small(contact));
        var line = agreement.LineIds()[0];

        var order = await http.CallOffAgreementAsync(agreement.Id(), Release(line, quantity: 10m));
        var exhausted = await http.GetAgreementAsync(agreement.Id());
        using var tooMuch = await http.PostActionAsync($"{Root}/{agreement.Id()}/call-off", CallOffBody(Release(line, quantity: 1m)));
        using var cancel = await http.PostAsJsonAsync($"{SalesOrdersTestSupport.Root}/{order.Id()}/cancel", new { reason = "Mistake" });
        var reactivated = await http.GetAgreementAsync(agreement.Id());

        Assert.Equal("exhausted", exhausted.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.True((await tooMuch.ReadJsonAsync()).HasError("status"));
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        Assert.Equal(("active", 0m), (reactivated.GetProperty("status").GetString(), reactivated.GetProperty("lines")[0].GetProperty("called_off_quantity").AsDecimal()));
    }

    [Fact]
    public async Task CallOff_AllowsTheToleranceButNotMore()
    {
        var (client, _, contact) = await SeedAsync("BaTolerance");
        using var http = client;
        var agreement = await http.CreateActiveAgreementAsync(Small(contact, tolerance: 10m));
        var line = agreement.LineIds()[0];

        using var beyond = await http.PostActionAsync($"{Root}/{agreement.Id()}/call-off", CallOffBody(Release(line, quantity: 11.5m)));
        var order = await http.CallOffAgreementAsync(agreement.Id(), Release(line, quantity: 11m));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, beyond.StatusCode);
        Assert.True((await beyond.ReadJsonAsync()).HasError("lines.0.quantity"));
        Assert.Equal("call_off", order.GetProperty("order_type").GetString());
    }

    [Fact]
    public async Task CallOff_OnAValueBasedAgreement_ConvertsAmountsIntoQuantities()
    {
        var (client, _, contact) = await SeedAsync("BaValue");
        using var http = client;
        var agreement = await http.CreateActiveAgreementAsync(ValueBody(contact, 1000m, 1000m));
        var line = agreement.LineIds()[0];

        var order = await http.CallOffAgreementAsync(agreement.Id(), Release(line, amount: 250m));
        var afterFirst = await http.GetAgreementAsync(agreement.Id());
        using var exceeding = await http.PostActionAsync($"{Root}/{agreement.Id()}/call-off", CallOffBody(Release(line, amount: 800m)));
        _ = await http.CallOffAgreementAsync(agreement.Id(), Release(line, amount: 750m));
        var afterLast = await http.GetAgreementAsync(agreement.Id());

        Assert.Equal(25m, order.GetProperty("items")[0].GetProperty("quantity").AsDecimal());
        Assert.Equal((250m, 25m, 25m, 250m), (afterFirst.GetProperty("total_called_off_amount").AsDecimal(), afterFirst.GetProperty("called_off_percentage").AsDecimal(), afterFirst.GetProperty("lines")[0].GetProperty("called_off_quantity").AsDecimal(), afterFirst.GetProperty("lines")[0].GetProperty("called_off_amount").AsDecimal()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, exceeding.StatusCode);
        Assert.True((await exceeding.ReadJsonAsync()).HasError("lines"));
        Assert.Equal(("exhausted", 1000m), (afterLast.GetProperty("status").GetString(), afterLast.GetProperty("total_called_off_amount").AsDecimal()));
    }

    [Fact]
    public async Task CallOff_WithInvalidInput_IsRefusedAndConsumesNothing()
    {
        var (client, _, contact) = await SeedAsync("BaCallOffInvalid");
        using var http = client;
        var agreement = await http.CreateActiveAgreementAsync(Body(contact));
        var line = agreement.LineIds()[0];
        var draft = await http.CreateAsync(Root, Body(contact));
        var past = await http.CreateActiveAgreementAsync(Body(contact, validFromOffset: -60, validToOffset: -5));
        var path = $"{Root}/{agreement.Id()}/call-off";
        var cases = new (string Field, string Path, object Body)[]
        {
            ("lines.0.quantity", path, CallOffBody(Release(line, quantity: 100.5m))),
            ("lines.0.quantity", path, CallOffBody(Release(line, quantity: 0m))),
            ("lines.0.quantity", path, CallOffBody(Release(line, quantity: -1m))),
            ("lines.0.amount", path, CallOffBody(Release(line))),
            ("lines.0.amount", path, CallOffBody(Release(line, amount: 0m))),
            ("lines.0.blanket_agreement_line_id", path, CallOffBody(Release(Guid.CreateVersion7().ToString(), quantity: 1m))),
            ("lines.0.blanket_agreement_line_id", path, CallOffBody(new { quantity = 1m })),
            ("lines.0.blanket_agreement_line_id", path, CallOffBody(Release("not-a-uuid", quantity: 1m))),
            ("lines.0.quantity", path, CallOffBody(new { blanket_agreement_line_id = line, quantity = "abc" })),
            ("lines", path, new { }),
            ("lines", path, new { lines = Array.Empty<object>() }),
            ("lines", path, new { lines = new { } }),
            ("lines", path, new { lines = (object?)null }),
            ("warehouse_id", path, new { lines = new[] { Release(line, quantity: 1m) }, warehouse_id = Guid.CreateVersion7() }),
            ("warehouse_id", path, new { lines = new[] { Release(line, quantity: 1m) }, warehouse_id = "w" }),
            ("requested_delivery_date", path, new { lines = new[] { Release(line, quantity: 1m) }, requested_delivery_date = "tomorrow" }),
            ("notes", path, new { lines = new[] { Release(line, quantity: 1m) }, notes = 5 }),
            ("status", $"{Root}/{draft.Id()}/call-off", CallOffBody(Release(draft.LineIds()[0], quantity: 1m))),
            ("status", $"{Root}/{past.Id()}/call-off", CallOffBody(Release(past.LineIds()[0], quantity: 1m))),
        };

        foreach (var (field, target, body) in cases)
        {
            using var response = await http.PostActionAsync(target, body);
            var json = await response.ReadJsonAsync();
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True(json.HasError(field), field);
        }

        using var unknown = await http.PostActionAsync($"{Root}/{Guid.CreateVersion7()}/call-off", CallOffBody(Release(line, quantity: 1m)));
        var untouched = await http.GetAgreementAsync(agreement.Id());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal((0m, 0m), (untouched.GetProperty("total_called_off_amount").AsDecimal(), untouched.GetProperty("lines")[0].GetProperty("called_off_quantity").AsDecimal()));
    }

    [Fact]
    public async Task Renew_CopiesTheTermsAndTheLinesWithoutTheConsumption()
    {
        var (client, _, contact) = await SeedAsync("BaRenew");
        using var http = client;
        var source = await http.CreateActiveAgreementAsync(Body(contact));
        var lines = source.LineIds();
        _ = await http.CallOffAgreementAsync(source.Id(), Release(lines[0], quantity: 10m));

        using var renew = await http.PostActionAsync($"{Root}/{source.Id()}/renew");
        var renewal = (await renew.ReadJsonAsync()).GetProperty("data");
        var original = await http.GetAgreementAsync(source.Id());

        var from = DateOnly.Parse(source.GetProperty("valid_from").GetString()!, CultureInfo.InvariantCulture);
        var to = DateOnly.Parse(source.GetProperty("valid_to").GetString()!, CultureInfo.InvariantCulture);
        Assert.Equal(HttpStatusCode.Created, renew.StatusCode);
        Assert.Equal(("draft", source.Id(), "Acme"), (renewal.GetProperty("status").GetString(), renewal.GetProperty("renewed_from_id").GetString(), renewal.GetProperty("customer_name").GetString()));
        Assert.NotEqual(source.GetProperty("agreement_number").GetString(), renewal.GetProperty("agreement_number").GetString());
        Assert.Equal(to.AddDays(1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), renewal.GetProperty("valid_from").GetString());
        Assert.Equal(to.AddDays(1).AddDays(to.DayNumber - from.DayNumber).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), renewal.GetProperty("valid_to").GetString());
        Assert.Equal(("30 days", "DAP", "Frame contract", "EUR"), (renewal.GetProperty("payment_terms").GetString(), renewal.GetProperty("incoterms").GetString(), renewal.GetProperty("notes").GetString(), renewal.GetProperty("currency_code").GetString()));
        Assert.Equal((1900m, 0m), (renewal.GetProperty("total_committed_amount").AsDecimal(), renewal.GetProperty("total_called_off_amount").AsDecimal()));
        Assert.Equal(["Widget", "Gadget"], renewal.GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("description").GetString()));
        Assert.Equal([0m, 0m], renewal.GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("called_off_quantity").AsDecimal()));
        Assert.Equal(("active", 100m), (original.GetProperty("status").GetString(), original.GetProperty("total_called_off_amount").AsDecimal()));
    }

    [Fact]
    public async Task Renew_AcceptsExplicitDatesAnEmptyBodyAndAValueBasedAgreement()
    {
        var (client, _, contact) = await SeedAsync("BaRenewDates");
        using var http = client;
        var source = await http.CreateActiveAgreementAsync(Body(contact));
        var valued = await http.CreateActiveAgreementAsync(ValueBody(contact, 4200m, 1000m));

        using var explicitDates = await http.PostActionAsync($"{Root}/{source.Id()}/renew", new { valid_from = "2030-02-01", valid_to = "2030-03-31" });
        using var onlyEnd = await http.PostActionAsync($"{Root}/{source.Id()}/renew", new { valid_to = DateText(900) });
        using var onlyStart = await http.PostActionAsync($"{Root}/{source.Id()}/renew", new { valid_from = "2031-01-01" });
        using var empty = await http.PostAsync(new Uri($"{Root}/{source.Id()}/renew", UriKind.Relative), new StringContent(string.Empty, Encoding.UTF8, "application/json"));
        using var value = await http.PostActionAsync($"{Root}/{valued.Id()}/renew");

        var dates = (await explicitDates.ReadJsonAsync()).GetProperty("data");
        var end = (await onlyEnd.ReadJsonAsync()).GetProperty("data");
        var start = (await onlyStart.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, explicitDates.StatusCode);
        Assert.Equal(("2030-02-01", "2030-03-31"), (dates.GetProperty("valid_from").GetString(), dates.GetProperty("valid_to").GetString()));
        Assert.Equal(DateText(900), end.GetProperty("valid_to").GetString());
        Assert.Equal("2031-01-01", start.GetProperty("valid_from").GetString());
        Assert.Equal(HttpStatusCode.Created, empty.StatusCode);
        Assert.Equal(HttpStatusCode.Created, value.StatusCode);
        Assert.Equal(4200m, (await value.ReadJsonAsync()).GetProperty("data").GetProperty("total_committed_amount").AsDecimal());
    }

    [Fact]
    public async Task Renew_WithInvalidInput_IsRefused()
    {
        var (client, _, contact) = await SeedAsync("BaRenewInvalid");
        using var http = client;
        var source = await http.CreateActiveAgreementAsync(Body(contact));
        var path = $"{Root}/{source.Id()}/renew";

        using var reversed = await http.PostActionAsync(path, new { valid_from = "2030-03-01", valid_to = "2030-02-01" });
        using var endBeforeTheDefaultStart = await http.PostActionAsync(path, new { valid_to = DateText(-100) });
        using var malformed = await http.PostActionAsync(path, new { valid_from = "not a date", valid_to = "2030-13-45" });
        using var unknown = await http.PostActionAsync($"{Root}/{Guid.CreateVersion7()}/renew");
        using var list = await http.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.True((await reversed.ReadJsonAsync()).HasError("valid_to"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, endBeforeTheDefaultStart.StatusCode);
        Assert.True((await endBeforeTheDefaultStart.ReadJsonAsync()).HasError("valid_to"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
        var malformedBody = await malformed.ReadJsonAsync();
        Assert.True(malformedBody.HasError("valid_from") && malformedBody.HasError("valid_to"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Single((await list.ReadJsonAsync()).Strings("id"));
    }

    [Fact]
    public async Task Store_WithInvalidInput_IsRefused()
    {
        var (client, _, contact) = await SeedAsync("BaInvalid");
        using var http = client;
        var cases = new (string Field, object Body)[]
        {
            ("contact_id", new { }),
            ("agreement_type", new { }),
            ("valid_from", new { }),
            ("valid_to", new { }),
            ("lines", new { }),
            ("contact_id", new[] { 1, 2 }),
            ("contact_id", Valid(Guid.CreateVersion7())),
            ("contact_id", Valid(contact, "contact_id", "not-a-uuid")),
            ("agreement_type", Valid(contact, "agreement_type", "bogus")),
            ("agreement_type", Valid(contact, "agreement_type", 5)),
            ("valid_from", Valid(contact, "valid_from", "not a date")),
            ("valid_to", Valid(contact, "valid_to", DateText(-60))),
            ("currency_code", Valid(contact, "currency_code", "EU")),
            ("exchange_rate", Valid(contact, "exchange_rate", 0)),
            ("exchange_rate", Valid(contact, "exchange_rate", "abc")),
            ("pricing_lock_mode", Valid(contact, "pricing_lock_mode", "bogus")),
            ("over_release_tolerance_percent", Valid(contact, "over_release_tolerance_percent", -1)),
            ("over_release_tolerance_percent", Valid(contact, "over_release_tolerance_percent", 101)),
            ("total_committed_amount", Valid(contact, "total_committed_amount", -5)),
            ("payment_terms", Valid(contact, "payment_terms", new string('p', 101))),
            ("incoterms", Valid(contact, "incoterms", new string('i', 21))),
            ("notes", Valid(contact, "notes", 5)),
            ("lines", Valid(contact, "lines", Array.Empty<object>())),
            ("lines", Valid(contact, "lines", new { })),
            ("lines", Valid(contact, "lines", "text")),
            ("lines", Valid(contact, "lines", null)),
            ("lines.0.description", Valid(contact, "lines", new[] { new { unit_price = 5m, tax_rate = 22m } })),
            ("lines.0.description", Valid(contact, "lines", new[] { "text" })),
            ("lines.0.description", Valid(contact, "lines", new[] { new { description = new string('d', 256), unit_price = 5m, tax_rate = 22m } })),
            ("lines.0.product_id", Valid(contact, "lines", new[] { new { description = "x", product_id = Guid.CreateVersion7(), unit_price = 5m, tax_rate = 22m } })),
            ("lines.0.product_id", Valid(contact, "lines", new[] { new { description = "x", product_id = "nope", unit_price = 5m, tax_rate = 22m } })),
            ("lines.0.unit_of_measure", Valid(contact, "lines", new[] { new { description = "x", unit_of_measure = new string('u', 21), unit_price = 5m, tax_rate = 22m } })),
            ("lines.0.target_quantity", Valid(contact, "lines", new[] { new { description = "x", target_quantity = -1, unit_price = 5m, tax_rate = 22m } })),
            ("lines.0.target_quantity", Valid(contact, "lines", new[] { new { description = "x", target_quantity = "abc", unit_price = 5m, tax_rate = 22m } })),
            ("lines.0.unit_price", Valid(contact, "lines", new[] { new { description = "x", tax_rate = 22m } })),
            ("lines.0.unit_price", Valid(contact, "lines", new[] { new { description = "x", unit_price = -1, tax_rate = 22m } })),
            ("lines.0.tax_rate", Valid(contact, "lines", new[] { new { description = "x", unit_price = 5m } })),
            ("lines.0.tax_rate", Valid(contact, "lines", new[] { new { description = "x", unit_price = 5m, tax_rate = 101 } })),
            ("lines.0.discount_percent", Valid(contact, "lines", new[] { new { description = "x", unit_price = 5m, tax_rate = 22m, discount_percent = 101 } })),
            ("lines.0.target_amount", Valid(contact, "lines", new[] { new { description = "x", unit_price = 5m, tax_rate = 22m, target_amount = -1 } })),
            ("lines.0.delivery_schedule", Valid(contact, "lines", new[] { new { description = "x", unit_price = 5m, tax_rate = 22m, delivery_schedule = "text" } })),
            ("lines.1.description", Valid(contact, "lines", new object[] { Line("Fine", 1m, 1m), new { unit_price = 1m, tax_rate = 1m } })),
        };

        foreach (var (field, body) in cases)
        {
            using var response = await http.PostAsJsonAsync(Root, body);
            var json = await response.ReadJsonAsync();
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True(json.HasError(field), field);
        }

        using var list = await http.GetAtAsync(Root);
        Assert.Empty((await list.ReadJsonAsync()).Strings("id"));
    }

    [Fact]
    public async Task Update_WithInvalidInput_IsRefusedAndAnUnknownAgreementIsNotFound()
    {
        var (client, _, contact) = await SeedAsync("BaUpdateInvalid");
        using var http = client;
        var agreement = await http.CreateAsync(Root, Body(contact));
        var path = $"{Root}/{agreement.Id()}";
        var cases = new (string Field, object Body)[]
        {
            ("contact_id", new { contact_id = Guid.CreateVersion7() }),
            ("agreement_type", new { agreement_type = "bogus" }),
            ("valid_to", new { valid_from = DateText(10), valid_to = DateText(5) }),
            ("valid_to", new { valid_to = DateText(-60) }),
            ("lines", new { lines = Array.Empty<object>() }),
            ("lines", new { lines = new { } }),
            ("lines", new { lines = (object?)null }),
            ("lines.0.unit_price", new { lines = new[] { new { description = "x", tax_rate = 22m } } }),
            ("exchange_rate", new { exchange_rate = "abc" }),
        };

        foreach (var (field, body) in cases)
        {
            using var response = await http.PutAsJsonAsync(path, body);
            var json = await response.ReadJsonAsync();
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True(json.HasError(field), field);
        }

        using var unknown = await http.PutAsJsonAsync($"{Root}/{Guid.CreateVersion7()}", new { notes = "x" });
        using var showUnknown = await http.GetAtAsync($"{Root}/{Guid.CreateVersion7()}");
        using var activateUnknown = await http.PostActionAsync($"{Root}/{Guid.CreateVersion7()}/activate");
        using var suspendUnknown = await http.PostActionAsync($"{Root}/{Guid.CreateVersion7()}/suspend");
        using var closeUnknown = await http.PostActionAsync($"{Root}/{Guid.CreateVersion7()}/close");
        var unchanged = await http.GetAgreementAsync(agreement.Id());

        foreach (var response in new[] { unknown, showUnknown, activateUnknown, suspendUnknown, closeUnknown })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Equal(("Frame contract", 2), (unchanged.GetProperty("notes").GetString(), unchanged.GetProperty("lines").GetArrayLength()));
    }

    [Fact]
    public async Task Update_OfTheTermsAndTheValidity_KeepsTheLinesAndTheCommittedAmount()
    {
        var (client, _, contact) = await SeedAsync("BaUpdateTerms");
        using var http = client;
        var agreement = await http.CreateAsync(Root, Body(contact));
        var update = new
        {
            currency_code = "chf",
            exchange_rate = 1.1m,
            pricing_lock_mode = "spot_price_with_discount",
            over_release_tolerance_percent = 5m,
            payment_terms = (string?)null,
            incoterms = "EXW",
            valid_from = DateText(-10),
            valid_to = DateText(400),
        };

        using var put = await http.PutAsJsonAsync($"{Root}/{agreement.Id()}", update);
        var updated = (await put.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal(("CHF", 1.1m, "spot_price_with_discount", 5m), (updated.GetProperty("currency_code").GetString(), updated.GetProperty("exchange_rate").AsDecimal(), updated.GetProperty("pricing_lock_mode").GetString(), updated.GetProperty("over_release_tolerance_percent").AsDecimal()));
        Assert.Equal((JsonValueKind.Null, "EXW", "Frame contract"), (updated.GetProperty("payment_terms").ValueKind, updated.GetProperty("incoterms").GetString(), updated.GetProperty("notes").GetString()));
        Assert.Equal((DateText(-10), DateText(400)), (updated.GetProperty("valid_from").GetString(), updated.GetProperty("valid_to").GetString()));
        Assert.Equal((1900m, 2), (updated.GetProperty("total_committed_amount").AsDecimal(), updated.GetProperty("lines").GetArrayLength()));
    }

    private static string[] Sorted(params string[] values) => [.. values.Order(StringComparer.Ordinal)];

    private static Dictionary<string, object?> Valid(Guid contact) => new(StringComparer.Ordinal)
    {
        ["contact_id"] = contact,
        ["agreement_type"] = "quantity_based",
        ["valid_from"] = DateText(-30),
        ["valid_to"] = DateText(300),
        ["lines"] = new[] { Line("Widget", 10m, 5m) },
    };

    private static Dictionary<string, object?> Valid(Guid contact, string key, object? value)
    {
        var body = Valid(contact);
        body[key] = value;
        return body;
    }

    private static object Small(Guid contact, decimal tolerance = 0m) => new
    {
        contact_id = contact,
        agreement_type = "quantity_based",
        valid_from = DateText(-30),
        valid_to = DateText(100),
        over_release_tolerance_percent = tolerance,
        lines = new[] { Line("Only", 10m, 10m) },
    };

    private async Task<(HttpClient Client, CatalogWorld World, Guid Contact)> SeedAsync(string label)
    {
        var world = await factory.SeedCatalogWorldAsync(label);
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        return (await factory.CreateBearerClientAsync(world.OwnerEmail), world, contact);
    }
}
