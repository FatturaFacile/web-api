// <copyright file="PagoPaSettlementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PagoPa;
using FatturaFacile.Domain.PagoPaEbillHub;

namespace FatturaFacile.UnitTests.Application.PagoPa;

/// <summary>The payment state of a debt position after money arrived.</summary>
public sealed class PagoPaSettlementTests
{
    /// <summary>A withdrawn or settled position takes no more money.</summary>
    /// <param name="sync">The synchronization status.</param>
    /// <param name="payment">The payment status.</param>
    /// <param name="expected">Whether it still takes money.</param>
    [Theory]
    [InlineData(GpdSyncStatuses.Published, PagoPaPaymentStatuses.Unpaid, true)]
    [InlineData(GpdSyncStatuses.Published, PagoPaPaymentStatuses.PartiallyPaid, true)]
    [InlineData(GpdSyncStatuses.Cancelled, PagoPaPaymentStatuses.Unpaid, false)]
    [InlineData(GpdSyncStatuses.Published, PagoPaPaymentStatuses.PaidRt, false)]
    [InlineData(GpdSyncStatuses.Published, PagoPaPaymentStatuses.ReconciledFdr, false)]
    [InlineData(GpdSyncStatuses.Published, PagoPaPaymentStatuses.Refunded, false)]
    public void CanReceive_FollowsTheStatuses(string sync, string payment, bool expected) =>
        Assert.Equal(expected, PagoPaSettlement.CanReceive(new PagoPaDebtPosition { GpdSyncStatus = sync, PaymentStatus = payment }));

    /// <summary>The whole amount paid with the identifier of the position closes every installment.</summary>
    [Fact]
    public void Apply_TheWholeAmount_ClosesThePlan()
    {
        var position = new PagoPaDebtPosition { AmountCents = 100 };
        PagoPaInstallment[] plan = [new() { AmountCents = 40 }, new() { AmountCents = 60 }];

        PagoPaSettlement.Apply(position, installment: null, plan, 100);

        Assert.Equal(PagoPaPaymentStatuses.PaidRt, position.PaymentStatus);
        Assert.All(plan, i => Assert.Equal(PagoPaInstallmentStatuses.Paid, i.Status));
    }

    /// <summary>One installment paid leaves the position partly paid.</summary>
    [Fact]
    public void Apply_OneInstallment_LeavesThePositionPartlyPaid()
    {
        var position = new PagoPaDebtPosition { AmountCents = 100 };
        PagoPaInstallment[] plan = [new() { AmountCents = 40 }, new() { AmountCents = 60 }];

        PagoPaSettlement.Apply(position, plan[0], plan, 40);

        Assert.Equal(PagoPaPaymentStatuses.PartiallyPaid, position.PaymentStatus);
        Assert.Equal(PagoPaInstallmentStatuses.Paid, plan[0].Status);
        Assert.NotEqual(PagoPaInstallmentStatuses.Paid, plan[1].Status);
    }
}
