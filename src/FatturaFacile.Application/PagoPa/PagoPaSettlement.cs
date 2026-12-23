// <copyright file="PagoPaSettlement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;

namespace FatturaFacile.Application.PagoPa;

/// <summary>The payment state of a debt position and of its installments after money arrived (Laravel "DebtPositionSettlement").</summary>
public static class PagoPaSettlement
{
    /// <summary>Tells whether a position still takes money: one that was withdrawn or is settled does not.</summary>
    /// <param name="position">The debt position.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    public static bool CanReceive(PagoPaDebtPosition position)
    {
        ArgumentNullException.ThrowIfNull(position);
        return !string.Equals(position.GpdSyncStatus, GpdSyncStatuses.Cancelled, StringComparison.Ordinal)
            && position.PaymentStatus is not (PagoPaPaymentStatuses.PaidRt or PagoPaPaymentStatuses.ReconciledFdr or PagoPaPaymentStatuses.Refunded);
    }

    /// <summary>Adds a collection to a position, and to its installment when the installment was paid, and derives the statuses.</summary>
    /// <param name="position">The tracked debt position.</param>
    /// <param name="installment">The installment that was paid, one of <paramref name="plan"/>, or <see langword="null"/>.</param>
    /// <param name="plan">The tracked installments of the position.</param>
    /// <param name="paidCents">What was paid, in cents.</param>
    public static void Apply(PagoPaDebtPosition position, PagoPaInstallment? installment, IReadOnlyCollection<PagoPaInstallment> plan, long paidCents)
    {
        ArgumentNullException.ThrowIfNull(position);
        ArgumentNullException.ThrowIfNull(plan);
        if (installment is not null)
        {
            installment.PaidAmountCents += paidCents;
            if (installment.PaidAmountCents >= installment.AmountCents)
            {
                installment.Status = PagoPaInstallmentStatuses.Paid;
            }
        }

        position.PaidAmountCents += paidCents;
        var settled = position.PaidAmountCents >= position.AmountCents
            || (plan.Count > 0 && plan.All(i => string.Equals(i.Status, PagoPaInstallmentStatuses.Paid, StringComparison.Ordinal)));
        position.PaymentStatus = settled ? PagoPaPaymentStatuses.PaidRt : PagoPaPaymentStatuses.PartiallyPaid;

        // The whole amount paid with the identifier of the position closes every installment of its plan.
        if (settled && installment is null)
        {
            foreach (var planned in plan)
            {
                planned.Status = PagoPaInstallmentStatuses.Paid;
            }
        }
    }
}
