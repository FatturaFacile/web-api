// <copyright file="SubscriptionDunningTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The dunning policy of subscription billing: the built-in days, saving the policy, the escalation rules, the access and the
/// isolation between companies.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class SubscriptionDunningTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Policy = "/api/v1/subscriptions/dunning-policy";

    [Fact]
    public async Task Show_ReturnsTheBuiltinDays_UntilAPolicyIsSaved()
    {
        var world = await factory.SeedInvoicingWorldAsync("DnBuiltin");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Policy);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = await response.ReportDataAsync();
        Assert.Equal((JsonValueKind.Null, false, 3, 10, 25, 45, 3, 3), (data.GetProperty("id").ValueKind, data.GetProperty("is_default").GetBoolean(), data.GetProperty("soft_reminder_days").GetInt32(), data.GetProperty("formal_notice_days").GetInt32(), data.GetProperty("suspension_days").GetInt32(), data.GetProperty("termination_days").GetInt32(), data.GetProperty("max_collection_retries").GetInt32(), data.GetProperty("retry_interval_days").GetInt32()));
    }

    [Fact]
    public async Task Update_SavesThePolicy_AndSavingAgainChangesTheSameOne()
    {
        var world = await factory.SeedInvoicingWorldAsync("DnSave");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PutAsJsonAsync(Policy, new { policy_name = "Strict", soft_reminder_days = 1, formal_notice_days = 5, suspension_days = 10, termination_days = 20, max_collection_retries = 5, retry_interval_days = 2 });
        using var changed = await client.PutAsJsonAsync(Policy, new { policy_name = "Relaxed", soft_reminder_days = 7, formal_notice_days = 14, suspension_days = 30, termination_days = 60 });
        using var shown = await client.GetAtAsync(Policy);

        var first = await created.ReportDataAsync();
        Assert.Equal(("Strict", true, 1, 5, 10, 20, 5, 2), (first.GetProperty("policy_name").GetString(), first.GetProperty("is_default").GetBoolean(), first.GetProperty("soft_reminder_days").GetInt32(), first.GetProperty("formal_notice_days").GetInt32(), first.GetProperty("suspension_days").GetInt32(), first.GetProperty("termination_days").GetInt32(), first.GetProperty("max_collection_retries").GetInt32(), first.GetProperty("retry_interval_days").GetInt32()));
        var second = await changed.ReportDataAsync();
        Assert.Equal(first.GetProperty("id").GetString(), second.GetProperty("id").GetString());
        Assert.Equal(("Relaxed", 7, 60, 5, 2), (second.GetProperty("policy_name").GetString(), second.GetProperty("soft_reminder_days").GetInt32(), second.GetProperty("termination_days").GetInt32(), second.GetProperty("max_collection_retries").GetInt32(), second.GetProperty("retry_interval_days").GetInt32()));
        Assert.Equal(second.GetProperty("id").GetString(), (await shown.ReportDataAsync()).GetProperty("id").GetString());
    }

    [Fact]
    public async Task Update_RefusesDaysThatDoNotGrow_AndValuesOutOfRange()
    {
        var world = await factory.SeedInvoicingWorldAsync("DnInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PutAsJsonAsync(Policy, new { });
        using var flat = await client.PutAsJsonAsync(Policy, new { policy_name = "Flat", soft_reminder_days = 5, formal_notice_days = 5, suspension_days = 5, termination_days = 5 });
        using var high = await client.PutAsJsonAsync(Policy, new { policy_name = new string('p', 101), soft_reminder_days = 366, formal_notice_days = 400, suspension_days = 731, termination_days = 1096, max_collection_retries = 11, retry_interval_days = 0 });
        using var typed = await client.PutAsJsonAsync(Policy, new { policy_name = "T", soft_reminder_days = "soon", formal_notice_days = 10, suspension_days = 20, termination_days = 30 });
        using var lowRetries = await client.PutAsJsonAsync(Policy, new { policy_name = "L", soft_reminder_days = -1, formal_notice_days = 10, suspension_days = 20, termination_days = 30, max_collection_retries = -1, retry_interval_days = 31 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("policy_name", "soft_reminder_days", "formal_notice_days", "suspension_days", "termination_days");
        (await flat.ReadJsonAsync()).AssertErrors("formal_notice_days", "suspension_days", "termination_days");
        (await high.ReadJsonAsync()).AssertErrors("policy_name", "soft_reminder_days", "formal_notice_days", "suspension_days", "termination_days", "max_collection_retries", "retry_interval_days");
        (await typed.ReadJsonAsync()).AssertErrors("soft_reminder_days");
        (await lowRetries.ReadJsonAsync()).AssertErrors("soft_reminder_days", "max_collection_retries", "retry_interval_days");
    }

    [Fact]
    public async Task Policy_IsPerCompany_AndNeedsAccessToTheSubscriptionsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("DnAccess");
        var other = await factory.SeedInvoicingWorldAsync("DnAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "DnDenied", TenantRoles.Member, "deny:subscriptions");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var saved = await client.PutAsJsonAsync(Policy, new { policy_name = "Mine", soft_reminder_days = 2, formal_notice_days = 4, suspension_days = 8, termination_days = 16 });

        using var elsewhere = await foreign.GetAtAsync(Policy);
        using var deniedShow = await denied.GetAtAsync(Policy);
        using var readerShow = await reader.GetAtAsync(Policy);
        using var readerSave = await reader.PutAsJsonAsync(Policy, new { });
        using var anonymousShow = await anonymous.GetAtAsync(Policy);

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(3, (await elsewhere.ReportDataAsync()).GetProperty("soft_reminder_days").GetInt32());
        Assert.Equal(HttpStatusCode.Forbidden, deniedShow.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(2, (await readerShow.ReportDataAsync()).GetProperty("soft_reminder_days").GetInt32());
        Assert.Equal(HttpStatusCode.Forbidden, readerSave.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousShow.StatusCode);
    }
}
