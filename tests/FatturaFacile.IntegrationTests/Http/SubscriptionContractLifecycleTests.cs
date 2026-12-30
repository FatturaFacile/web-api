// <copyright file="SubscriptionContractLifecycleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The life of a subscription contract: billing, pause, suspension, reactivation, cancellation, plan and quantity changes with their
/// proration, the billed periods, the failed collections, the dunning cases and the indexation.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class SubscriptionContractLifecycleTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Contracts = "/api/v1/sub/contracts";

    private const string Plans = "/api/v1/subscriptions/plans";

    private const string Indices = "/api/v1/subscriptions/indexation/indices";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Bill_InvoicesTheDuePeriod_AdvancesIt_AndNeverBillsItTwice()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbBill");
        var customer = await factory.AddContactAsync(world.Tenant, "Bill SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "BILL", "Bill plan", basePrice: 100, setupFee: 20);
        var id = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-10));

        using var billed = await client.PostAsJsonAsync($"{Contracts}/{id}/bill", new { });
        using var again = await client.PostAsJsonAsync($"{Contracts}/{id}/bill", new { });
        using var list = await client.GetAtAsync($"{Contracts}/{id}/invoices");
        using var shown = await client.GetAtAsync($"{Contracts}/{id}");

        Assert.Equal(HttpStatusCode.OK, billed.StatusCode);
        var body = await billed.ReadJsonAsync();
        var periods = body.GetProperty("data").EnumerateArray().ToArray();
        Assert.Single(periods);
        Assert.Equal(("recurring", "invoiced", 120m), (periods[0].GetProperty("billing_kind").GetString(), periods[0].GetProperty("status").GetString(), periods[0].GetProperty("net_amount").GetDecimal()));
        Assert.True(!body.GetProperty("meta").TryGetProperty("error", out var error) || error.ValueKind == JsonValueKind.Null);
        Assert.Empty((await again.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        var listed = (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single();
        Assert.Equal(("posted", true), (listed.GetProperty("invoice_status").GetString(), listed.GetProperty("invoice_number").GetString()!.Length > 0));
        var data = await shown.ReportDataAsync();
        Assert.True(DateOnly.Parse(data.GetProperty("current_period_start").GetString()!, CultureInfo.InvariantCulture) > Today);
    }

    [Fact]
    public async Task Bill_DoesNothing_ForAFuturePeriod_AMissingSubscription_AndAFreePlan()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbBillNone");
        var customer = await factory.AddContactAsync(world.Tenant, "Free SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var paid = await CreatePlanAsync(client, "FUT", "Future plan", basePrice: 10);
        var free = await CreatePlanAsync(client, "FREE", "Free plan", basePrice: 0);
        var future = await CreateSubscriptionAsync(client, customer, paid, Today.AddDays(10));
        var zero = await CreateSubscriptionAsync(client, customer, free, Today.AddDays(-5));

        using var none = await client.PostAsJsonAsync($"{Contracts}/{future}/bill", new { });
        using var skipped = await client.PostAsJsonAsync($"{Contracts}/{zero}/bill", new { });
        using var unknown = await client.PostAsJsonAsync($"{Contracts}/{Guid.NewGuid()}/bill", new { });
        using var periods = await client.GetAtAsync($"{Contracts}/{zero}/invoices");
        using var unknownList = await client.GetAtAsync($"{Contracts}/{Guid.NewGuid()}/invoices");

        Assert.Empty((await none.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await skipped.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownList.StatusCode);
        var row = (await periods.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single();
        Assert.Equal(("skipped", "Nothing to invoice for the period."), (row.GetProperty("status").GetString(), row.GetProperty("error").GetString()));
    }

    [Fact]
    public async Task Bill_ConvertsAnEndedTrial_AndSkipsAPausedSubscription()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbBillTrial");
        var customer = await factory.AddContactAsync(world.Tenant, "Trial SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "TRL", "Trial plan", basePrice: 40);
        var trial = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-20), trialDays: 5);
        var paused = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-10));
        using var pause = await client.PostAsJsonAsync($"{Contracts}/{paused}/pause", new { });

        using var billedTrial = await client.PostAsJsonAsync($"{Contracts}/{trial}/bill", new { });
        using var billedPaused = await client.PostAsJsonAsync($"{Contracts}/{paused}/bill", new { });
        using var shown = await client.GetAtAsync($"{Contracts}/{trial}");

        Assert.Single((await billedTrial.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Empty((await billedPaused.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        var data = await shown.ReportDataAsync();
        Assert.Equal(("active", 40m), (data.GetProperty("status").GetString(), data.GetProperty("mrr").GetDecimal()));
        Assert.Contains(data.GetProperty("versions").EnumerateArray(), v => string.Equals(v.GetProperty("change_type").GetString(), "trial_conversion", StringComparison.Ordinal));
    }

    [Fact]
    public async Task PauseSuspendAndReactivate_ChangeTheStatus_AndTheRecurringRevenue()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbPause");
        var customer = await factory.AddContactAsync(world.Tenant, "Pause SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "PAU", "Pause plan", basePrice: 30);
        var first = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-3));
        var second = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-3));

        using var paused = await client.PostAsJsonAsync($"{Contracts}/{first}/pause", new { reason = "Holiday", resume_on = Today.AddDays(20).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        using var pausedAgain = await client.PostAsJsonAsync($"{Contracts}/{first}/pause", new { });
        using var reactivated = await client.PostAsJsonAsync($"{Contracts}/{first}/reactivate", new { });
        using var reactivatedAgain = await client.PostAsJsonAsync($"{Contracts}/{first}/reactivate", new { });
        using var suspended = await client.PostAsJsonAsync($"{Contracts}/{second}/suspend", new { });
        using var suspendedWithReason = await client.PostAsJsonAsync($"{Contracts}/{second}/reactivate", new { });
        using var plainPause = await client.PostAsync($"{Contracts}/{second}/pause", content: null);

        var pausedData = await paused.ReportDataAsync();
        Assert.Equal(("paused", 0m), (pausedData.GetProperty("status").GetString(), pausedData.GetProperty("mrr").GetDecimal()));
        Assert.Equal(Today.AddDays(20).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), pausedData.GetProperty("resume_on").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, pausedAgain.StatusCode);
        (await pausedAgain.ReadJsonAsync()).AssertErrors("status");
        var resumed = await reactivated.ReportDataAsync();
        Assert.Equal(("active", 30m, JsonValueKind.Null), (resumed.GetProperty("status").GetString(), resumed.GetProperty("mrr").GetDecimal(), resumed.GetProperty("resume_on").ValueKind));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reactivatedAgain.StatusCode);
        var suspendedData = await suspended.ReportDataAsync();
        var versions = suspendedData.GetProperty("versions").EnumerateArray().ToArray();
        Assert.Equal(("paused", "pause", "Administrative suspension"), (suspendedData.GetProperty("status").GetString(), versions[^1].GetProperty("change_type").GetString(), versions[^1].GetProperty("change_reason").GetString()));
        Assert.Equal(HttpStatusCode.OK, suspendedWithReason.StatusCode);
        Assert.Equal("Paused", (await plainPause.ReportDataAsync()).GetProperty("versions").EnumerateArray().Last().GetProperty("change_reason").GetString());
    }

    [Fact]
    public async Task PauseSuspendAndReactivate_RefuseInvalidInput_AndUnknownSubscriptions()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbPauseBad");
        var customer = await factory.AddContactAsync(world.Tenant, "Bad SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "PBD", "Bad plan");
        var id = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-3));

        using var past = await client.PostAsJsonAsync($"{Contracts}/{id}/pause", new { resume_on = Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        using var longReason = await client.PostAsJsonAsync($"{Contracts}/{id}/pause", new { reason = new string('r', 256) });
        using var typed = await client.PostAsJsonAsync($"{Contracts}/{id}/pause", new { resume_on = "soon" });
        using var suspendLong = await client.PostAsJsonAsync($"{Contracts}/{id}/suspend", new { reason = new string('r', 256) });
        using var unknownPause = await client.PostAsJsonAsync($"{Contracts}/{Guid.NewGuid()}/pause", new { });
        using var unknownReactivate = await client.PostAsJsonAsync($"{Contracts}/{Guid.NewGuid()}/reactivate", new { });

        (await past.ReadJsonAsync()).AssertErrors("resume_on");
        (await longReason.ReadJsonAsync()).AssertErrors("reason");
        (await typed.ReadJsonAsync()).AssertErrors("resume_on");
        (await suspendLong.ReadJsonAsync()).AssertErrors("reason");
        Assert.Equal(HttpStatusCode.NotFound, unknownPause.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownReactivate.StatusCode);
    }

    [Fact]
    public async Task Cancel_AtTheEndOfTheTerm_SchedulesTheCancellation()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbCancelEot");
        var customer = await factory.AddContactAsync(world.Tenant, "Eot SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "EOT", "Eot plan", basePrice: 25);
        var id = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-3));

        using var cancelled = await client.PostAsJsonAsync($"{Contracts}/{id}/cancel", new { reason = "Moving", reason_code = "unused", cancellation_type = "end_of_term" });

        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        var data = await cancelled.ReportDataAsync();
        Assert.Equal(("active", true, "end_of_term", "unused", 25m), (data.GetProperty("status").GetString(), data.GetProperty("cancel_at_period_end").GetBoolean(), data.GetProperty("cancellation_type").GetString(), data.GetProperty("cancellation_reason_code").GetString(), data.GetProperty("mrr").GetDecimal()));
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("cancellation_effective_date").ValueKind);
        Assert.Equal("cancellation_scheduled", data.GetProperty("versions").EnumerateArray().Last().GetProperty("change_type").GetString());
    }

    [Fact]
    public async Task Cancel_Immediately_RefundsTheUnusedDays_AndClosesTheSubscription()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbCancelNow");
        var customer = await factory.AddContactAsync(world.Tenant, "Now SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "NOW", "Now plan", basePrice: 90);
        var refunded = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-5));
        var kept = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-5));
        var scheduled = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-5));
        foreach (var subscription in new[] { refunded, kept, scheduled })
        {
            using var bill = await client.PostAsJsonAsync($"{Contracts}/{subscription}/bill", new { });
            Assert.Equal(HttpStatusCode.OK, bill.StatusCode);
        }

        using var now = await client.PostAsJsonAsync($"{Contracts}/{refunded}/cancel", new { reason = "Closing", reason_code = "business_closed" });
        using var noRefund = await client.PostAsJsonAsync($"{Contracts}/{kept}/cancel", new { reason = "Closing", refund = false });
        using var later = await client.PostAsJsonAsync($"{Contracts}/{scheduled}/cancel", new { reason = "Later", cancellation_date = Today.AddDays(5).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        using var again = await client.PostAsJsonAsync($"{Contracts}/{refunded}/cancel", new { reason = "Again" });
        using var credits = await client.GetAtAsync($"{Contracts}/{refunded}/invoices");
        using var noCredits = await client.GetAtAsync($"{Contracts}/{kept}/invoices");

        var closed = await now.ReportDataAsync();
        Assert.Equal(("cancelled", 0m, "immediate"), (closed.GetProperty("status").GetString(), closed.GetProperty("mrr").GetDecimal(), closed.GetProperty("cancellation_type").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        (await again.ReadJsonAsync()).AssertErrors("status");
        var kinds = (await credits.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(p => p.GetProperty("billing_kind").GetString()!).ToArray();
        Assert.Equal(["recurring", "credit"], kinds);
        Assert.Single((await noCredits.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal("cancelled", (await noRefund.ReportDataAsync()).GetProperty("status").GetString());
        var future = await later.ReportDataAsync();
        Assert.Equal(("active", "cancellation_scheduled"), (future.GetProperty("status").GetString(), future.GetProperty("versions").EnumerateArray().Last().GetProperty("change_type").GetString()));
    }

    [Fact]
    public async Task Cancel_RefusesInvalidInput()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbCancelBad");
        var customer = await factory.AddContactAsync(world.Tenant, "Bad SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "CBD", "Bad plan");
        var id = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-3));

        using var empty = await client.PostAsJsonAsync($"{Contracts}/{id}/cancel", new { });
        using var invalid = await client.PostAsJsonAsync($"{Contracts}/{id}/cancel", new { reason = new string('r', 256), reason_code = "boredom", cancellation_type = "never" });
        using var prohibited = await client.PostAsJsonAsync($"{Contracts}/{id}/cancel", new { reason = "x", cancellation_type = "end_of_term", cancellation_date = "2030-01-01" });
        using var typed = await client.PostAsJsonAsync($"{Contracts}/{id}/cancel", new { reason = "x", refund = "maybe", cancellation_date = "later" });
        using var unknown = await client.PostAsJsonAsync($"{Contracts}/{Guid.NewGuid()}/cancel", new { reason = "x" });

        (await empty.ReadJsonAsync()).AssertErrors("reason");
        (await invalid.ReadJsonAsync()).AssertErrors("reason", "reason_code", "cancellation_type");
        (await prohibited.ReadJsonAsync()).AssertErrors("cancellation_date");
        (await typed.ReadJsonAsync()).AssertErrors("refund", "cancellation_date");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task UpgradeAndDowngrade_ProrateTheBilledPeriod_WithAnInvoiceAndACreditNote()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbChange");
        var customer = await factory.AddContactAsync(world.Tenant, "Change SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var basic = await CreatePlanAsync(client, "BAS", "Basic", basePrice: 100);
        var pro = await CreatePlanAsync(client, "PRO", "Pro", basePrice: 200);
        var lite = await CreatePlanAsync(client, "LITE", "Lite", basePrice: 50);
        var yearly = await CreatePlanAsync(client, "YRL", "Yearly", interval: "annual", basePrice: 900);
        var id = await CreateSubscriptionAsync(client, customer, basic, Today.AddDays(-10));
        using var bill = await client.PostAsJsonAsync($"{Contracts}/{id}/bill", new { });
        using var preview = await client.GetAtAsync($"{Contracts}/{id}/proration-preview?new_plan_id={pro}&quantity=1");
        using var downgradeToDearer = await client.PostAsJsonAsync($"{Contracts}/{id}/downgrade", new { new_plan_id = pro });
        using var mismatch = await client.PostAsJsonAsync($"{Contracts}/{id}/upgrade", new { new_plan_id = yearly });

        using var upgraded = await client.PostAsJsonAsync($"{Contracts}/{id}/upgrade", new { new_plan_id = pro, change_reason = "Growth" });
        using var upgradeToCheaper = await client.PostAsJsonAsync($"{Contracts}/{id}/upgrade", new { new_plan_id = lite });
        using var downgraded = await client.PostAsJsonAsync($"{Contracts}/{id}/downgrade", new { new_plan_id = lite, effective_date = Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        using var periods = await client.GetAtAsync($"{Contracts}/{id}/invoices");

        var previewData = await preview.ReportDataAsync();
        Assert.Equal((100m, 200m), (previewData.GetProperty("current_period_amount").GetDecimal(), previewData.GetProperty("new_period_amount").GetDecimal()));
        Assert.True(previewData.GetProperty("net_proration").GetDecimal() > 0m);
        Assert.Equal(previewData.GetProperty("total_period_days").GetInt32() - 10, previewData.GetProperty("remaining_days").GetInt32());
        (await downgradeToDearer.ReadJsonAsync()).AssertErrors("new_plan_id");
        (await mismatch.ReadJsonAsync()).AssertErrors("new_plan_id");
        var up = await upgraded.ReportDataAsync();
        Assert.Equal(("Pro", 200m), (up.GetProperty("plan_name").GetString(), up.GetProperty("mrr").GetDecimal()));
        var upVersion = up.GetProperty("versions").EnumerateArray().Last();
        Assert.Equal(("upgrade", "Growth"), (upVersion.GetProperty("change_type").GetString(), upVersion.GetProperty("change_reason").GetString()));
        Assert.True(upVersion.GetProperty("proration_amount").GetDecimal() > 0m);
        (await upgradeToCheaper.ReadJsonAsync()).AssertErrors("new_plan_id");
        var down = await downgraded.ReportDataAsync();
        Assert.Equal(("Lite", 50m), (down.GetProperty("plan_name").GetString(), down.GetProperty("mrr").GetDecimal()));
        var kinds = (await periods.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(p => p.GetProperty("billing_kind").GetString()!).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(["credit", "proration", "recurring"], kinds);
    }

    [Fact]
    public async Task Quantity_ChangesTheSeats_AndInvoicesOrCreditsTheDifference()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbQuantity");
        var customer = await factory.AddContactAsync(world.Tenant, "Seats SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "SEAT", "Seats", pricingModel: "per_seat", basePrice: 10);
        var id = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-10), quantity: 5);
        using var bill = await client.PostAsJsonAsync($"{Contracts}/{id}/bill", new { });

        using var more = await client.PostAsJsonAsync($"{Contracts}/{id}/quantity", new { quantity = 10 });
        using var fewer = await client.PostAsJsonAsync($"{Contracts}/{id}/quantity", new { quantity = 4, reason = "Downsizing" });
        using var invalid = await client.PostAsJsonAsync($"{Contracts}/{id}/quantity", new { quantity = 0, reason = new string('r', 256) });
        using var missing = await client.PostAsJsonAsync($"{Contracts}/{id}/quantity", new { });
        using var unknown = await client.PostAsJsonAsync($"{Contracts}/{Guid.NewGuid()}/quantity", new { quantity = 2 });
        using var periods = await client.GetAtAsync($"{Contracts}/{id}/invoices");

        var increase = (await more.ReportDataAsync()).GetProperty("versions").EnumerateArray().Last();
        Assert.Equal("quantity_increase", increase.GetProperty("change_type").GetString());
        Assert.StartsWith("Quantity 5", increase.GetProperty("change_reason").GetString(), StringComparison.Ordinal);
        var decrease = await fewer.ReportDataAsync();
        Assert.Equal((40m, "quantity_decrease", "Downsizing"), (decrease.GetProperty("mrr").GetDecimal(), decrease.GetProperty("versions").EnumerateArray().Last().GetProperty("change_type").GetString(), decrease.GetProperty("versions").EnumerateArray().Last().GetProperty("change_reason").GetString()));
        (await invalid.ReadJsonAsync()).AssertErrors("quantity", "reason");
        (await missing.ReadJsonAsync()).AssertErrors("quantity");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        var kinds = (await periods.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(p => p.GetProperty("billing_kind").GetString()!).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(["credit", "proration", "recurring"], kinds);
    }

    [Fact]
    public async Task PlanChanges_AreRefused_ForAPendingOrACancelledSubscription_AndInvalidInput()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbChangeBad");
        var customer = await factory.AddContactAsync(world.Tenant, "Refused SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "RFS", "Refused plan");
        var other = await CreatePlanAsync(client, "RFS2", "Other plan", basePrice: 20);
        var withdrawn = await CreatePlanAsync(client, "RFS3", "Withdrawn plan", basePrice: 30);
        using var withdraw = await client.PutAsJsonAsync($"{Plans}/{withdrawn}", new { is_active = false });
        var id = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-3));
        using var cancel = await client.PostAsJsonAsync($"{Contracts}/{id}/cancel", new { reason = "Done" });

        using var closed = await client.PostAsJsonAsync($"{Contracts}/{id}/upgrade", new { new_plan_id = other });
        using var closedQuantity = await client.PostAsJsonAsync($"{Contracts}/{id}/quantity", new { quantity = 2 });
        using var empty = await client.PostAsJsonAsync($"{Contracts}/{id}/upgrade", new { });
        using var unknownPlan = await client.PostAsJsonAsync($"{Contracts}/{id}/upgrade", new { new_plan_id = withdrawn, quantity = 0, change_reason = new string('r', 256) });
        using var typed = await client.PostAsJsonAsync($"{Contracts}/{id}/downgrade", new { new_plan_id = "x", quantity = "many", effective_date = "later" });
        using var previewInvalid = await client.GetAtAsync($"{Contracts}/{id}/proration-preview?new_plan_id={Guid.NewGuid()}&quantity=0");
        using var previewUnknown = await client.GetAtAsync($"{Contracts}/{Guid.NewGuid()}/proration-preview");
        using var previewPlain = await client.GetAtAsync($"{Contracts}/{id}/proration-preview?effective_date={Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, closed.StatusCode);
        (await closed.ReadJsonAsync()).AssertErrors("status");
        (await closedQuantity.ReadJsonAsync()).AssertErrors("status");
        (await empty.ReadJsonAsync()).AssertErrors("new_plan_id");
        (await unknownPlan.ReadJsonAsync()).AssertErrors("new_plan_id", "quantity", "change_reason");
        (await typed.ReadJsonAsync()).AssertErrors("new_plan_id", "quantity", "effective_date");
        (await previewInvalid.ReadJsonAsync()).AssertErrors("new_plan_id", "quantity");
        Assert.Equal(HttpStatusCode.NotFound, previewUnknown.StatusCode);
        Assert.Equal(0m, (await previewPlain.ReportDataAsync()).GetProperty("net_proration").GetDecimal());
    }

    [Fact]
    public async Task CollectionFailures_OpenADunningCase_ScheduleRetries_AndEscalateWhenTheyAreUsedUp()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbDunning");
        var customer = await factory.AddContactAsync(world.Tenant, "Dunning SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "DUN", "Dunning plan", basePrice: 60);
        var id = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-10));
        using var bill = await client.PostAsJsonAsync($"{Contracts}/{id}/bill", new { });
        var invoice = (await bill.ReadJsonAsync()).GetProperty("data")[0].GetProperty("invoice_id").GetGuid();

        using var first = await client.PostAsJsonAsync($"{Contracts}/{id}/collection-failures", new { invoice_id = invoice, reason = "Card declined" });
        JsonElement escalated = default;
        for (var attempt = 0; attempt < 3; attempt++)
        {
            using var next = await client.PostAsJsonAsync($"{Contracts}/{id}/collection-failures", new { invoice_id = invoice });
            escalated = await next.ReportDataAsync();
        }

        using var shown = await client.GetAtAsync($"{Contracts}/{id}");
        using var cases = await client.GetAtAsync($"{Contracts}/{id}/dunning");
        using var empty = await client.PostAsJsonAsync($"{Contracts}/{id}/collection-failures", new { });
        using var strange = await client.PostAsJsonAsync($"{Contracts}/{id}/collection-failures", new { invoice_id = Guid.NewGuid(), reason = new string('r', 256) });
        using var unknown = await client.PostAsJsonAsync($"{Contracts}/{Guid.NewGuid()}/collection-failures", new { invoice_id = invoice });
        using var unknownList = await client.GetAtAsync($"{Contracts}/{Guid.NewGuid()}/dunning");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var opened = await first.ReportDataAsync();
        Assert.Equal((0, "active", 1, "Card declined"), (opened.GetProperty("dunning_level").GetInt32(), opened.GetProperty("status").GetString(), opened.GetProperty("retry_count").GetInt32(), opened.GetProperty("last_failure_reason").GetString()));
        Assert.NotEqual(JsonValueKind.Null, opened.GetProperty("next_retry_at").ValueKind);
        Assert.Equal((2, "formal_notice", 4, JsonValueKind.Null), (escalated.GetProperty("dunning_level").GetInt32(), escalated.GetProperty("action_taken").GetString(), escalated.GetProperty("retry_count").GetInt32(), escalated.GetProperty("next_retry_at").ValueKind));
        Assert.Equal(5, escalated.GetProperty("communications_log").GetArrayLength());
        Assert.Equal("past_due", (await shown.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Single((await cases.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        (await empty.ReadJsonAsync()).AssertErrors("invoice_id");
        (await strange.ReadJsonAsync()).AssertErrors("invoice_id", "reason");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownList.StatusCode);
    }

    [Fact]
    public async Task CollectionFailures_RefuseAnInvoiceThatBelongsToAnotherSubscription()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbDunningOther");
        var customer = await factory.AddContactAsync(world.Tenant, "Other SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "DNO", "Other plan", basePrice: 60);
        var billed = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-10));
        var stranger = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-10));
        using var bill = await client.PostAsJsonAsync($"{Contracts}/{billed}/bill", new { });
        var invoice = (await bill.ReadJsonAsync()).GetProperty("data")[0].GetProperty("invoice_id").GetGuid();

        using var refused = await client.PostAsJsonAsync($"{Contracts}/{stranger}/collection-failures", new { invoice_id = invoice });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        (await refused.ReadJsonAsync()).AssertErrors("invoice_id");
    }

    [Fact]
    public async Task Indexation_ConfiguresPreviewsAndAppliesTheClause_OncePerCycle()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbIndex2");
        var customer = await factory.AddContactAsync(world.Tenant, "Index SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "IXP", "Indexed plan", basePrice: 100);
        var id = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-30));
        var baseMonth = new DateOnly(2026, 1, 1);
        var latest = new DateOnly(Today.Year, Today.Month, 1).AddMonths(-1);
        var latestText = latest.ToString("yyyy-MM", CultureInfo.InvariantCulture);

        using var noClause = await client.GetAtAsync($"{Contracts}/{id}/indexation/preview");
        using var noClauseApply = await client.PostAsJsonAsync($"{Contracts}/{id}/indexation/apply", new { });
        using var configured = await client.PutAsJsonAsync($"{Contracts}/{id}/indexation", new { indexation_type = "istat_foi", indexation_ratio_pct = 100, indexation_cap_pct = 5, indexation_base_month = "2026-01", next_indexation_date = Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        using var noBase = await client.GetAtAsync($"{Contracts}/{id}/indexation/preview");
        using var baseIndex = await client.PostAsJsonAsync(Indices, new { index_type = "istat_foi", reference_month = "2026-01", index_value = 100 });
        using var noNew = await client.GetAtAsync($"{Contracts}/{id}/indexation/preview");
        using var newIndex = await client.PostAsJsonAsync(Indices, new { index_type = "istat_foi", reference_month = latestText, index_value = 103 });

        using var preview = await client.GetAtAsync($"{Contracts}/{id}/indexation/preview");
        using var applied = await client.PostAsJsonAsync($"{Contracts}/{id}/indexation/apply", new { });
        // The applied day is named: without it the request is about the next cycle, which has no newer index yet
        using var repeated = await client.PostAsJsonAsync($"{Contracts}/{id}/indexation/apply", new { effective_date = Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        using var shown = await client.GetAtAsync($"{Contracts}/{id}");
        using var removed = await client.PutAsJsonAsync($"{Contracts}/{id}/indexation", new { indexation_type = (string?)null });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noClause.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noClauseApply.StatusCode);
        var clause = await configured.ReportDataAsync();
        Assert.Equal(("istat_foi", 100m, 5m), (clause.GetProperty("indexation_type").GetString(), clause.GetProperty("indexation_ratio_pct").GetDecimal(), clause.GetProperty("indexation_cap_pct").GetDecimal()));
        (await noBase.ReadJsonAsync()).AssertErrors("indexation_base_month");
        Assert.Equal(HttpStatusCode.Created, baseIndex.StatusCode);
        (await noNew.ReadJsonAsync()).AssertErrors("effective_date");
        Assert.Equal(HttpStatusCode.Created, newIndex.StatusCode);
        var sheet = await preview.ReportDataAsync();
        Assert.Equal((3m, 3m, 100m, 103m, false), (sheet.GetProperty("variation_pct").GetDecimal(), sheet.GetProperty("applied_pct").GetDecimal(), sheet.GetProperty("old_recurring_amount").GetDecimal(), sheet.GetProperty("new_recurring_amount").GetDecimal(), sheet.GetProperty("cap_applied").GetBoolean()));
        Assert.Equal(1.03m, sheet.GetProperty("items")[0].GetProperty("new_price_factor").GetDecimal());
        Assert.Equal(HttpStatusCode.Created, applied.StatusCode);
        var adjustment = await applied.ReportDataAsync();
        Assert.Equal((latestText, 100m, 103m), (adjustment.GetProperty("reference_month").GetString(), adjustment.GetProperty("old_mrr").GetDecimal(), adjustment.GetProperty("new_mrr").GetDecimal()));
        Assert.Equal("2026-01", adjustment.GetProperty("base_month").GetString());
        Assert.Equal(adjustment.GetProperty("id").GetGuid(), (await repeated.ReportDataAsync()).GetProperty("id").GetGuid());
        var data = await shown.ReportDataAsync();
        Assert.Equal((103m, 1.03m, "indexation"), (data.GetProperty("mrr").GetDecimal(), data.GetProperty("items")[0].GetProperty("price_factor").GetDecimal(), data.GetProperty("versions").EnumerateArray().Last().GetProperty("change_type").GetString()));
        var cleared = await removed.ReportDataAsync();
        Assert.Equal((JsonValueKind.Null, 100m), (cleared.GetProperty("indexation_type").ValueKind, cleared.GetProperty("indexation_ratio_pct").GetDecimal()));
        Assert.True(baseMonth < latest);
    }

    [Fact]
    public async Task Indexation_CapsTheIncrease_AndRefusesInvalidInput()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbIndexCap");
        var customer = await factory.AddContactAsync(world.Tenant, "Cap SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var plan = await CreatePlanAsync(client, "CAP", "Cap plan", basePrice: 100);
        var id = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-30));
        var latestText = new DateOnly(Today.Year, Today.Month, 1).AddMonths(-1).ToString("yyyy-MM", CultureInfo.InvariantCulture);
        using var baseIndex = await client.PostAsJsonAsync(Indices, new { index_type = "lik", reference_month = "2026-01", index_value = 100 });
        using var newIndex = await client.PostAsJsonAsync(Indices, new { index_type = "lik", reference_month = latestText, index_value = 110 });
        using var configured = await client.PutAsJsonAsync($"{Contracts}/{id}/indexation", new { indexation_type = "lik", indexation_cap_pct = 2, indexation_base_month = "2026-01" });

        using var preview = await client.GetAtAsync($"{Contracts}/{id}/indexation/preview?effective_date={Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}");
        using var missing = await client.PutAsJsonAsync($"{Contracts}/{id}/indexation", new { });
        using var invalid = await client.PutAsJsonAsync($"{Contracts}/{id}/indexation", new { indexation_type = "cpi", indexation_ratio_pct = 101, indexation_cap_pct = -1, indexation_base_month = "2026-13" });
        using var typed = await client.PutAsJsonAsync($"{Contracts}/{id}/indexation", new { indexation_type = "lik", next_indexation_date = "soon" });
        using var applyTyped = await client.PostAsJsonAsync($"{Contracts}/{id}/indexation/apply", new { effective_date = "soon" });
        using var unknown = await client.PutAsJsonAsync($"{Contracts}/{Guid.NewGuid()}/indexation", new { indexation_type = "lik" });
        using var unknownPreview = await client.GetAtAsync($"{Contracts}/{Guid.NewGuid()}/indexation/preview");
        using var unknownApply = await client.PostAsJsonAsync($"{Contracts}/{Guid.NewGuid()}/indexation/apply", new { });

        var sheet = await preview.ReportDataAsync();
        Assert.Equal((10m, 2m, true, 102m), (sheet.GetProperty("variation_pct").GetDecimal(), sheet.GetProperty("applied_pct").GetDecimal(), sheet.GetProperty("cap_applied").GetBoolean(), sheet.GetProperty("new_recurring_amount").GetDecimal()));
        Assert.Equal(HttpStatusCode.OK, configured.StatusCode);
        (await missing.ReadJsonAsync()).AssertErrors("indexation_type");
        (await invalid.ReadJsonAsync()).AssertErrors("indexation_type", "indexation_ratio_pct", "indexation_cap_pct", "indexation_base_month");
        (await typed.ReadJsonAsync()).AssertErrors("next_indexation_date");
        (await applyTyped.ReadJsonAsync()).AssertErrors("effective_date");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownPreview.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownApply.StatusCode);
    }

    [Fact]
    public async Task TheContractRoutes_NeedAccessToTheSubscriptionsModule_AndIsolateCompanies()
    {
        var world = await factory.SeedInvoicingWorldAsync("SbLifeAccess");
        var other = await factory.SeedInvoicingWorldAsync("SbLifeOther");
        var customer = await factory.AddContactAsync(world.Tenant, "Access SA");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "SbLifeDenied", TenantRoles.Member, "deny:subscriptions");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var plan = await CreatePlanAsync(client, "ACC", "Access plan");
        var id = await CreateSubscriptionAsync(client, customer, plan, Today.AddDays(-3));
        foreach (var route in new[] { "bill", "pause", "suspend", "reactivate", "cancel", "upgrade", "downgrade", "quantity", "collection-failures", "indexation/apply" })
        {
            using var readerPost = await reader.PostAsJsonAsync($"{Contracts}/{id}/{route}", new { });
            using var foreignPost = await foreign.PostAsJsonAsync($"{Contracts}/{id}/{route}", new { reason = "x", new_plan_id = Guid.NewGuid(), quantity = 1, invoice_id = Guid.NewGuid() });
            Assert.Equal(HttpStatusCode.Forbidden, readerPost.StatusCode);
            Assert.True(foreignPost.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.UnprocessableEntity, route);
        }

        foreach (var route in new[] { "invoices", "dunning", "proration-preview", "indexation/preview" })
        {
            using var deniedGet = await denied.GetAtAsync($"{Contracts}/{id}/{route}");
            using var anonymousGet = await anonymous.GetAtAsync($"{Contracts}/{id}/{route}");
            using var foreignGet = await foreign.GetAtAsync($"{Contracts}/{id}/{route}");
            Assert.Equal(HttpStatusCode.Forbidden, deniedGet.StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousGet.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, foreignGet.StatusCode);
        }

        using var readerPut = await reader.PutAsJsonAsync($"{Contracts}/{id}/indexation", new { indexation_type = (string?)null });
        Assert.Equal(HttpStatusCode.Forbidden, readerPut.StatusCode);
    }

    private static async Task<Guid> CreatePlanAsync(HttpClient client, string code, string name, string interval = "monthly", string pricingModel = "flat_fee", decimal basePrice = 10m, decimal setupFee = 0m)
    {
        using var response = await client.PostAsJsonAsync(Plans, new { plan_code = code, name, billing_interval = interval, pricing_model = pricingModel, base_price = basePrice, setup_fee = setupFee });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReportDataAsync()).GetProperty("id").GetGuid();
    }

    private static async Task<Guid> CreateSubscriptionAsync(HttpClient client, Guid customer, Guid plan, DateOnly start, int? trialDays = null, decimal? quantity = null)
    {
        using var response = await client.PostAsJsonAsync(Contracts, new { customer_id = customer, plan_id = plan, start_date = start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), trial_days = trialDays ?? 0, quantity });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReportDataAsync()).GetProperty("id").GetGuid();
    }
}
