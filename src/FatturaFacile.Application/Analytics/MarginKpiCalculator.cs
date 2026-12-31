// <copyright file="MarginKpiCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.StatutoryFinancials;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Analytics;

/// <summary>Gross margin (revenue minus cost of goods sold) of the period, from the posted statutory ledger.</summary>
/// <param name="ledger">The ledger.</param>
public sealed class MarginKpiCalculator(StatutoryLedgerReader ledger) : IKpiCalculator
{
    /// <inheritdoc/>
    public string Key => AnalyticsVocabulary.Margin;

    /// <inheritdoc/>
    public string Label => "Gross margin";

    /// <inheritdoc/>
    public string Unit => AnalyticsVocabulary.UnitCurrency;

    /// <inheritdoc/>
    public string Kind => AnalyticsVocabulary.KindPeriod;

    /// <inheritdoc/>
    public string RequiredModule => "ledger";

    /// <inheritdoc/>
    public Task<KpiFigure> CalculateAsync(ReportPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return BuildFigureAsync(period, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<KpiTable> TableAsync(ReportPeriod period, int limit, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return BuildTableAsync(period, limit, cancellationToken);
    }

    private static decimal Natural(StatutoryAccountBalance account) =>
        string.Equals(account.Type, LedgerAccountTypes.Revenue, StringComparison.Ordinal) ? account.Credit - account.Debit : account.Debit - account.Credit;

    private async Task<KpiTable> BuildTableAsync(ReportPeriod period, int limit, CancellationToken cancellationToken)
    {
        var accounts = await AccountsAsync(period, cancellationToken).ConfigureAwait(false);
        return new KpiTable(
            ["account_code", "account", "type", "amount"],
            [.. accounts.Take(limit).Select(a => (IReadOnlyList<object?>)[a.Code, a.Name, a.Type, KpiAmounts.Text(Natural(a))])]);
    }

    private async Task<KpiFigure> BuildFigureAsync(ReportPeriod period, CancellationToken cancellationToken)
    {
        var accounts = await AccountsAsync(period, cancellationToken).ConfigureAwait(false);
        var revenue = accounts.Where(a => string.Equals(a.Type, LedgerAccountTypes.Revenue, StringComparison.Ordinal)).Sum(Natural);
        var cogs = accounts.Where(a => string.Equals(a.Type, LedgerAccountTypes.Cogs, StringComparison.Ordinal)).Sum(Natural);
        var empty = accounts.Count == 0;
        return new KpiFigure(
            empty ? null : KpiAmounts.Text(revenue - cogs),
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["revenue"] = empty ? null : KpiAmounts.Text(revenue),
                ["cost_of_goods_sold"] = empty ? null : KpiAmounts.Text(cogs),
                ["margin_percent"] = empty || revenue == 0m ? null : KpiAmounts.Text((revenue - cogs) * 100m / revenue),
            });
    }

    private async Task<List<StatutoryAccountBalance>> AccountsAsync(ReportPeriod period, CancellationToken cancellationToken)
    {
        var movements = await ledger.MovementsAsync(period.From, period.To, companyId: null, cancellationToken).ConfigureAwait(false);
        return
        [
            .. movements.Where(a => string.Equals(a.Type, LedgerAccountTypes.Revenue, StringComparison.Ordinal)
                || string.Equals(a.Type, LedgerAccountTypes.Cogs, StringComparison.Ordinal)),
        ];
    }
}
