// <copyright file="NotesTables.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Fills the quantitative tables of the notes from the subledgers.</summary>
/// <param name="assets">The fixed assets.</param>
/// <param name="dueDates">The open items.</param>
/// <param name="leases">The leases.</param>
/// <param name="workforce">The employees.</param>
/// <param name="ledger">The general ledger.</param>
public sealed class NotesTables(
    FixedAssetRegister assets,
    DueDateSchedule dueDates,
    LeaseRegister leases,
    WorkforceRegister workforce,
    StatutoryLedgerReader ledger)
{
    /// <summary>Builds a table.</summary>
    /// <param name="name">The table name.</param>
    /// <param name="bundle">The statements.</param>
    /// <param name="year">The fiscal year.</param>
    /// <param name="texts">The labels.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The table.</returns>
    public Task<JsonObject> BuildAsync(string name, StatementBundle bundle, FiscalYear year, StatutoryTexts texts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(bundle);
        ArgumentNullException.ThrowIfNull(year);
        return BuildCoreAsync(name, bundle, year, texts, cancellationToken);
    }

    private static JsonObject Bucket(MaturityBuckets buckets) => new()
    {
        ["within_1y"] = SfMoney.Text(buckets.WithinOneYear),
        ["between_1y_5y"] = SfMoney.Text(buckets.BetweenOneAndFiveYears),
        ["beyond_5y"] = SfMoney.Text(buckets.BeyondFiveYears),
        ["total"] = SfMoney.Text(buckets.Total),
        ["secured"] = SfMoney.Text(0m),
    };

    private async Task<JsonObject> BuildCoreAsync(string name, StatementBundle bundle, FiscalYear year, StatutoryTexts texts, CancellationToken cancellationToken)
    {
        var (from, to) = (year.StartDate, year.EndDate);
        return name switch
        {
            "fixed_assets" => await assets.TableAsync(from, to, cancellationToken).ConfigureAwait(false) ?? BalanceSheetTables.FixedAssets(bundle, texts),
            "equity" => BalanceSheetTables.Equity(bundle, texts),
            "maturity" => await MaturityAsync(bundle, to, cancellationToken).ConfigureAwait(false),
            "compensation" => await CompensationAsync(bundle.Standard, year, cancellationToken).ConfigureAwait(false),
            "leases" => await leases.TableAsync(from, to, cancellationToken).ConfigureAwait(false),
            "workforce" => await WorkforceAsync(from, to, cancellationToken).ConfigureAwait(false),
            "taxes" => BalanceSheetTables.Taxes(bundle),
            _ => new JsonObject { ["source"] = "manual", ["available"] = true, ["rows"] = new JsonArray() },
        };
    }

    private async Task<JsonObject> MaturityAsync(StatementBundle bundle, DateOnly asOf, CancellationToken cancellationToken)
    {
        var (receivables, payables, soon) = await dueDates.MaturitiesAsync(asOf, cancellationToken).ConfigureAwait(false);
        return receivables.Total <= 0m && payables.Total <= 0m
            ? BalanceSheetTables.Maturity(bundle)
            : new JsonObject
            {
                ["source"] = "open_items",
                ["available"] = true,
                ["fallback"] = false,
                ["basis"] = "open_items",
                ["receivables"] = Bucket(receivables),
                ["payables"] = Bucket(payables),
                ["payables_due_6m"] = SfMoney.Text(soon),
            };
    }

    private async Task<JsonObject> CompensationAsync(string standard, FiscalYear year, CancellationToken cancellationToken)
    {
        var movements = await ledger.MovementsAsync(year.StartDate, year.EndDate, year.CompanyId, cancellationToken).ConfigureAwait(false);
        var italian = string.Equals(StatutoryStandards.For(standard).Jurisdiction, "IT", StringComparison.Ordinal);
        var rows = new JsonArray();
        foreach (var (role, prefix) in (ReadOnlySpan<(string, string)>)[("directors", italian ? "5304" : "5010"), ("auditors", italian ? "5305" : "6540")])
        {
            var fees = movements.Where(m => m.Code.StartsWith(prefix, StringComparison.Ordinal)).Sum(m => m.Debit - m.Credit);
            rows.Add(new JsonObject { ["role"] = role, ["fees"] = SfMoney.Text(fees), ["advances"] = SfMoney.Text(0m), ["guarantees"] = SfMoney.Text(0m) });
        }

        return new JsonObject { ["source"] = "general_ledger", ["available"] = true, ["rows"] = rows };
    }

    private async Task<JsonObject> WorkforceAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var figures = await workforce.AverageAsync(from, to, cancellationToken).ConfigureAwait(false);
        return new JsonObject
        {
            ["source"] = "human_resources",
            ["available"] = true,
            ["rows"] = figures.Rows,
            ["total_headcount"] = SfMoney.Text(figures.Headcount),
            ["total_fte"] = SfMoney.Text(figures.Fte),
        };
    }
}
