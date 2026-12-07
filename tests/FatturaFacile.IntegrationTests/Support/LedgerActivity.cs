// <copyright file="LedgerActivity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Http;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The postings the budget, report and audit trail tests read: three posted journals of March 2026 on an asset account (1100), a revenue
/// account (4000) and an expense account (6000) with a debit normal balance, two of them on a cost center.
/// </summary>
/// <param name="Accounts">The seeded accounts, the fiscal year and the March period.</param>
/// <param name="Expense">The expense account 6000.</param>
/// <param name="CostCenter">The cost center.</param>
/// <param name="CostCenterCode">The code of the cost center.</param>
internal sealed record LedgerActivity(LedgerJournalsTests.JournalAccounts Accounts, string Expense, string CostCenter, string CostCenterCode)
{
    /// <summary>
    /// Seeds the chart, the fiscal year with its March and April periods and the three posted journals: a sale of 100 and a cost of 40
    /// on the cost center (on 2026-03-10 and 2026-03-11) and a sale of 50 without a cost center (on 2026-03-12).
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <returns>The seeded data.</returns>
    public static Task<LedgerActivity> SeedAsync(HttpClient client)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SeedCoreAsync(client);
    }

    /// <summary>
    /// Posts a journal through the API.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="date">The posting date.</param>
    /// <param name="lines">The lines.</param>
    /// <returns>A task that completes when the journal is posted.</returns>
    public static Task PostAsync(HttpClient client, string date, object[] lines)
    {
        ArgumentNullException.ThrowIfNull(client);
        return PostCoreAsync(client, date, lines);
    }

    private static async Task<LedgerActivity> SeedCoreAsync(HttpClient client)
    {
        var accounts = await LedgerJournalsTests.SeedAsync(client);
        var expense = await client.CreateAccountAsync("6000", type: "expense", configure: new Dictionary<string, object?>(StringComparer.Ordinal) { ["normal_balance"] = "debit" });
        var center = await client.CreateCostCenterAsync("CC1");
        var activity = new LedgerActivity(accounts, expense.GetProperty("id").GetString()!, center.GetProperty("id").GetString()!, center.GetProperty("code").GetString()!);
        await PostAsync(
            client,
            "2026-03-10",
            [
                new { account_id = accounts.Debit, debit_amount = 100 },
                new { account_id = accounts.Credit, credit_amount = 100, cost_center_id = activity.CostCenter },
            ]);
        await PostAsync(
            client,
            "2026-03-11",
            [
                new { account_id = activity.Expense, debit_amount = 40, cost_center_id = activity.CostCenter },
                new { account_id = accounts.Debit, credit_amount = 40 },
            ]);
        await PostAsync(
            client,
            "2026-03-12",
            [
                new { account_id = accounts.Debit, debit_amount = 50 },
                new { account_id = accounts.Credit, credit_amount = 50 },
            ]);
        return activity;
    }

    private static async Task PostCoreAsync(HttpClient client, string date, object[] lines)
    {
        using var response = await client.PostAsJsonAsync(JournalsRoot, new { posting_date = date, description = "Activity", status = "posted", lines });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
