// <copyright file="EntryEligibility.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The eligibility rules of a ledger entry. With the invoiced basis the whole effective commission is payable at issuance; with
/// the collected basis only the share of the amount due that was collected and reconciled with the bank is payable (partial
/// payments release the commission proportionally, an unreconciled payment releases nothing, and undoing a reconciliation takes
/// the release back). Credit notes reduce the effective commission, so a commission already settled becomes a negative amount
/// (clawback) in the next statement.
/// </summary>
public static class EntryEligibility
{
    /// <summary>Evaluates an entry against the state of its invoice.</summary>
    /// <param name="entry">The entry.</param>
    /// <param name="ratios">The shares of the invoice.</param>
    /// <returns>The credited, effective and payable amounts, the change and the new status.</returns>
    public static EntryEligibilityResult Evaluate(CommissionEntry entry, InvoiceRatios ratios)
    {
        ArgumentNullException.ThrowIfNull(entry);
        var commission = entry.CommissionAmount;
        var credited = ratios.Credit > 0m ? CommissionMath.Round(commission * ratios.Credit) : 0m;
        var effective = commission - credited;
        var collectedBasis = string.Equals(entry.AccrualBasis, AccrualBases.Collected, StringComparison.Ordinal);
        var target = !collectedBasis || ratios.Reconciled >= 1m
            ? effective
            : CommissionMath.Round(effective * ratios.Reconciled);
        var rounded = CommissionMath.Round(target);
        return new EntryEligibilityResult(
            credited,
            effective,
            rounded,
            rounded - entry.EligibleAmount,
            StatusOf(entry, effective, target, ratios));
    }

    /// <summary>Gets the kind of movement that explains a change of the payable amount.</summary>
    /// <param name="collectedBasis">Whether the entry accrues on the collected basis.</param>
    /// <param name="delta">The signed change.</param>
    /// <param name="voided">Whether the invoice is void.</param>
    /// <returns>The kind, one of <see cref="MovementKinds"/>.</returns>
    public static string MovementKindOf(bool collectedBasis, decimal delta, bool voided) =>
        (voided, collectedBasis, delta < 0m) switch
        {
            (true, _, _) => MovementKinds.CreditNote,
            (_, false, true) => MovementKinds.CreditNote,
            (_, false, false) => MovementKinds.Accrual,
            (_, true, true) => MovementKinds.Reversal,
            (_, true, false) => MovementKinds.Release,
        };

    /// <summary>Gets the status of an entry once its payable amount is known.</summary>
    /// <param name="entry">The entry, with the amounts it had before the evaluation.</param>
    /// <param name="effective">The commission after credit notes.</param>
    /// <param name="eligible">The payable amount.</param>
    /// <param name="ratios">The shares of the invoice.</param>
    /// <returns>The status, one of <see cref="EntryStatuses"/>.</returns>
    public static string StatusOf(CommissionEntry entry, decimal effective, decimal eligible, InvoiceRatios ratios)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return (effective == 0m && entry.CommissionAmount != 0m, eligible == effective) switch
        {
            (true, _) => EntryStatuses.Cancelled,
            (_, true) => SettledOrEligible(entry, eligible),
            _ => Unreleased(ratios),
        };
    }

    private static string Unreleased(InvoiceRatios ratios) =>
        ratios.Reconciled > 0m ? EntryStatuses.PartiallyEligible : WaitingStatus(ratios);

    private static string SettledOrEligible(CommissionEntry entry, decimal eligible) =>
        entry.SettledAmount == eligible && eligible != 0m ? EntryStatuses.Settled : EntryStatuses.Eligible;

    private static string WaitingStatus(InvoiceRatios ratios) =>
        ratios.Collected > 0m ? EntryStatuses.AwaitingReconciliation : EntryStatuses.PendingCollection;
}
