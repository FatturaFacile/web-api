// <copyright file="ItalianVatLipeReconciler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Compares each settlement with what its settlement journal holds on the Erario c/IVA account.
/// </summary>
/// <param name="erario">The erario.</param>
/// <param name="lines">The JournalLine repository.</param>
public sealed class ItalianVatLipeReconciler(ItalianVatErarioAccount erario, IRepository<JournalLine> lines)
{
    private const decimal Tolerance = 0.01m;

    /// <summary>Reconciles the settlements.</summary>
    /// <param name="settlements">The settlements in period order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciliation.</returns>
    public Task<ItalianVatLipeReconciliation> ReconcileAsync(IReadOnlyList<VatSettlement> settlements, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settlements);
        return ReconcileCoreAsync(settlements, cancellationToken);
    }

    private static bool Matches(string status) =>
        string.Equals(status, ItalianVatLipeStatuses.Balanced, StringComparison.Ordinal)
        || string.Equals(status, ItalianVatLipeStatuses.CarriedForward, StringComparison.Ordinal);

    private static string Outcome(VatSettlement settlement, decimal expected, decimal ledger)
    {
        if (Math.Abs(expected - ledger) < Tolerance)
        {
            return ItalianVatLipeStatuses.Balanced;
        }

        // A debt below the minimum is carried to the next period: the entry holds no payable amount.
        return settlement.BelowMinimumPayment && ledger == 0m ? ItalianVatLipeStatuses.CarriedForward : ItalianVatLipeStatuses.Difference;
    }

    private async Task<ItalianVatLipeReconciliation> ReconcileCoreAsync(IReadOnlyList<VatSettlement> settlements, CancellationToken cancellationToken)
    {
        var account = await erario.FindAsync(cancellationToken).ConfigureAwait(false);
        List<ItalianVatLipeReconciliationRow> rows = [];
        var expectedTotal = 0m;
        var ledgerTotal = 0m;

        foreach (var settlement in settlements)
        {
            var expected = ItalianVatMoney.Round2(settlement.PayableAmount);
            decimal? ledger = null;
            var status = ItalianVatLipeStatuses.MissingEntry;

            if (settlement.SettlementJournalId is { } journal && account is { } accountId)
            {
                var found = await lines.ListAsync(l => l.JournalEntryId == journal && l.AccountId == accountId, cancellationToken).ConfigureAwait(false);
                ledger = ItalianVatMoney.Round2(found.Sum(l => l.CreditAmount) - found.Sum(l => l.DebitAmount));
                status = Outcome(settlement, expected, ledger.Value);
            }

            expectedTotal += expected;
            ledgerTotal += ledger ?? 0m;
            rows.Add(new ItalianVatLipeReconciliationRow(
                settlement.Id,
                $"{LedgerDateFormat.Day(settlement.PeriodFrom)}/{LedgerDateFormat.Day(settlement.PeriodTo)}",
                ItalianVatMoney.Text(expected),
                ledger is { } held ? ItalianVatMoney.Text(held) : null,
                ledger is { } booked ? ItalianVatMoney.Text(expected - booked) : null,
                status));
        }

        var balanced = rows.Count > 0 && rows.TrueForAll(r => Matches(r.Status));
        return new ItalianVatLipeReconciliation(
            balanced ? ItalianVatLipeStatuses.Balanced : ItalianVatLipeStatuses.Unbalanced,
            rows,
            ItalianVatMoney.Text(expectedTotal),
            ItalianVatMoney.Text(ledgerTotal),
            ItalianVatMoney.Text(expectedTotal - ledgerTotal));
    }
}
