// <copyright file="CashFlowService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Reads the postings of a range and builds its cash flow statement (see <see cref="CashFlowCalculator"/>) from the statutory book.
/// </summary>
/// <param name="reader">The postings reader.</param>
/// <param name="classes">The reporting classes of the accounts.</param>
/// <param name="scales">The presentation currency resolver.</param>
public sealed class CashFlowService(LedgerReportReader reader, AccountReportingClasses classes, PresentationScaleResolver scales)
{
    /// <summary>
    /// Builds the cash flow statement of a range.
    /// </summary>
    /// <param name="scope">The period or year.</param>
    /// <param name="presentationCurrency">The currency the amounts are translated into, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement.</returns>
    public Task<CashFlowDto> BuildAsync(CashFlowScope scope, string? presentationCurrency, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(scope);
        return BuildCoreAsync(scope, presentationCurrency, cancellationToken);
    }

    private async Task<CashFlowDto> BuildCoreAsync(CashFlowScope scope, string? presentationCurrency, CancellationToken cancellationToken)
    {
        var filter = ReportFilter.From(ledger: null, costCenterId: null, profitCenterId: null, projectId: null);
        var scale = await scales.ResolveAsync(presentationCurrency, scope.To, cancellationToken).ConfigureAwait(false);
        var byAccount = await classes.LoadAsync(cancellationToken).ConfigureAwait(false);
        var before = await reader.MovementsAsync(first: null, scope.From.AddDays(-1), filter, excludeClosing: false, cancellationToken).ConfigureAwait(false);
        var period = await reader.MovementsAsync(scope.From, scope.To, filter, excludeClosing: true, cancellationToken).ConfigureAwait(false);
        var openingCash = before
            .Where(m => byAccount.TryGetValue(m.AccountId, out var found) && string.Equals(found, ReportingClasses.Cash, StringComparison.Ordinal))
            .Sum(m => m.Net);
        return CashFlowCalculator.Build(scope, period, byAccount, openingCash, scale);
    }
}
