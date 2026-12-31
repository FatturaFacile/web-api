// <copyright file="PeriodCalendarSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A tenant with posting accounts and a fiscal year opened from the calendar-year template.
/// </summary>
public static class PeriodCalendarSupport
{
    /// <summary>The accounting period routes.</summary>
    public const string PeriodsRoot = Root + "/accounting-periods";

    /// <summary>The controlled subledgers to lock before a period closes.</summary>
    public static readonly IReadOnlyList<string> Subledgers = ["AR", "AP", "INVENTORY", "FIXED_ASSETS"];

    /// <summary>
    /// Creates the debit, revenue and retained earnings accounts and opens a year.
    /// </summary>
    /// <param name="client">The owner client.</param>
    /// <param name="year">The fiscal year.</param>
    /// <returns>The ledger.</returns>
    public static async Task<PeriodLedger> SeedPeriodLedgerAsync(this HttpClient client, int year = 2026)
    {
        var debit = await client.CreateAccountAsync("1100");
        var credit = await client.CreateAccountAsync("4000", type: "revenue");
        var retained = await client.CreateAccountAsync("2900", type: "equity");
        using var settings = await client.PutAsJsonAsync(SettingsRoot, new { posting_accounts = new { retained_earnings = retained.Id() } });
        Assert.Equal(HttpStatusCode.OK, settings.StatusCode);
        var yearId = await client.OpenYearAsync(year);
        return new PeriodLedger(yearId, debit.Id(), credit.Id(), retained.Id(), await client.PeriodIdsAsync(yearId));
    }

    /// <summary>
    /// Opens a fiscal year from the calendar-year template.
    /// </summary>
    /// <param name="client">The owner client.</param>
    /// <param name="year">The fiscal year.</param>
    /// <returns>The fiscal year identifier.</returns>
    public static async Task<string> OpenYearAsync(this HttpClient client, int year)
    {
        var calendar = (await client.ReadDataAsync(PeriodsRoot + "/calendars"))
            .EnumerateArray()
            .Single(c => string.Equals(c.GetProperty("code").GetString(), "calendar_year", StringComparison.Ordinal));
        using var opened = await client.PostAsJsonAsync(FiscalYearsRoot + "/open", new { calendar_id = calendar.Id(), fiscal_year = year });
        Assert.Equal(HttpStatusCode.Created, opened.StatusCode);
        return (await opened.ReadJsonAsync()).GetProperty("data").Id();
    }

    /// <summary>
    /// Lists the periods of a year by date.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="yearId">The fiscal year.</param>
    /// <returns>The period identifiers.</returns>
    public static async Task<IReadOnlyList<string>> PeriodIdsAsync(this HttpClient client, string yearId) =>
        [.. (await client.ReadDataAsync(PeriodsRoot + "?fiscal_year_id=" + yearId)).EnumerateArray().Select(p => p.Id())];

    /// <summary>
    /// Posts a two-line journal.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="ledger">The ledger.</param>
    /// <param name="date">The posting date, "yyyy-MM-dd".</param>
    /// <returns>The status and the problem code.</returns>
    public static async Task<(HttpStatusCode Status, string? Code)> PostSaleAsync(this HttpClient client, PeriodLedger ledger, string date)
    {
        var lines = new object[] { new { account_id = ledger.Debit, debit_amount = 100 }, new { account_id = ledger.Credit, credit_amount = 100 } };
        using var response = await client.PostAsJsonAsync(JournalsRoot, new { posting_date = date, description = "Sale", lines });
        if (response.IsSuccessStatusCode)
        {
            return (response.StatusCode, null);
        }

        var problem = await response.ReadJsonAsync();
        return (response.StatusCode, problem.TryGetProperty("code", out var code) ? code.GetString() : null);
    }

    /// <summary>
    /// Posts to a period route.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="periodId">The period.</param>
    /// <param name="action">The action.</param>
    /// <param name="body">The body.</param>
    /// <returns>The status and the answer.</returns>
    public static async Task<(HttpStatusCode Status, JsonElement Body)> PeriodActionAsync(this HttpClient client, string periodId, string action, object? body = null)
    {
        using var response = await client.PostAsJsonAsync($"{PeriodsRoot}/{periodId}/{action}", body ?? new { });
        return (response.StatusCode, (await response.ReadJsonAsync()).Clone());
    }

    /// <summary>
    /// Soft closes a period and locks its controlled subledgers, leaving only the full lock to do.
    /// </summary>
    /// <param name="client">The owner client.</param>
    /// <param name="periodId">The period.</param>
    /// <returns>A task.</returns>
    public static async Task PrepareLockAsync(this HttpClient client, string periodId)
    {
        Assert.Equal(HttpStatusCode.OK, (await client.PeriodActionAsync(periodId, "soft-close")).Status);
        foreach (var subledger in Subledgers)
        {
            Assert.Equal(HttpStatusCode.OK, (await client.PeriodActionAsync(periodId, "lock", new { subledger })).Status);
        }
    }

    /// <summary>
    /// Adds a user of the tenant with a role and permissions.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenant">The tenant.</param>
    /// <param name="role">The role.</param>
    /// <param name="permissions">The permissions of the membership.</param>
    /// <returns>The e-mail of the user.</returns>
    public static Task<string> AddLedgerUserAsync(this ApiFactory factory, Guid tenant, string role, params string[] permissions)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, $"period-{Guid.NewGuid():N}@api.test", activeTenantId: tenant);
            _ = await TestData.AddMembershipAsync(ctx, tenant, user.Id, role, permissions);
            return user.Email!;
        });
    }
}
