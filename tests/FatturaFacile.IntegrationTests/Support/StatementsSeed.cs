// <copyright file="StatementsSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The ledger data the financial statement tests read: a classified chart, the 2026 fiscal year with its January and February
/// periods and three posted journals in January.
/// </summary>
/// <param name="Year">The 2026 fiscal year.</param>
/// <param name="January">The January period.</param>
/// <param name="Cash">The cash account 1100 (class cash).</param>
/// <param name="Capital">The capital account 3000 (class equity).</param>
/// <param name="Revenue">The revenue account 4000.</param>
/// <param name="Expense">The expense account 6000.</param>
internal sealed record StatementsSeed(string Year, string January, string Cash, string Capital, string Revenue, string Expense)
{
    /// <summary>
    /// Seeds the chart, the fiscal year and the journals: capital of 1000 paid in cash on 2026-01-05, a sale of 300 for cash on
    /// 2026-01-10 and an expense of 100 paid on 2026-01-15. Net income is 200 and cash goes up by 1200.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <returns>The seeded data.</returns>
    public static Task<StatementsSeed> SeedAsync(HttpClient client)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SeedCoreAsync(client);
    }

    private static async Task<StatementsSeed> SeedCoreAsync(HttpClient client)
    {
        var cash = await client.CreateAccountAsync("1100", configure: new Dictionary<string, object?>(StringComparer.Ordinal) { ["reporting_class"] = "cash" });
        var capital = await client.CreateAccountAsync("3000", type: "equity", configure: new Dictionary<string, object?>(StringComparer.Ordinal) { ["reporting_class"] = "equity" });
        var revenue = await client.CreateAccountAsync("4000", type: "revenue");
        var expense = await client.CreateAccountAsync("6000", type: "expense", configure: new Dictionary<string, object?>(StringComparer.Ordinal) { ["normal_balance"] = "debit" });
        var year = await client.CreateFiscalYearAsync(2026);
        var january = await client.CreateFiscalPeriodAsync(year.Id(), 2026, 1);
        _ = await client.CreateFiscalPeriodAsync(year.Id(), 2026, 2);
        await LedgerActivity.PostAsync(client, "2026-01-05", [new { account_id = cash.Id(), debit_amount = 1000 }, new { account_id = capital.Id(), credit_amount = 1000 }]);
        await LedgerActivity.PostAsync(client, "2026-01-10", [new { account_id = cash.Id(), debit_amount = 300 }, new { account_id = revenue.Id(), credit_amount = 300 }]);
        await LedgerActivity.PostAsync(client, "2026-01-15", [new { account_id = expense.Id(), debit_amount = 100 }, new { account_id = cash.Id(), credit_amount = 100 }]);
        return new StatementsSeed(year.Id(), january.Id(), cash.Id(), capital.Id(), revenue.Id(), expense.Id());
    }
}
