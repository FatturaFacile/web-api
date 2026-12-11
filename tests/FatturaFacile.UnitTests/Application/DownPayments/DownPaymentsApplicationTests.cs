// <copyright file="DownPaymentsApplicationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.DownPayments;

public sealed class DownPaymentsApplicationTests
{
    private static readonly IReadOnlyList<VatBase> Bases = [new VatBase(10m, 500m), new VatBase(22m, 1000m)];

    [Fact]
    public void TheStatuses_TellWhichChainsAndInstrumentsAreClosedOrDeposits()
    {
        Assert.True(ChainStatuses.IsClosed(ChainStatuses.Settled));
        Assert.True(ChainStatuses.IsClosed(ChainStatuses.Cancelled));
        Assert.True(ChainStatuses.IsClosed(ChainStatuses.Forfeited));
        Assert.False(ChainStatuses.IsClosed(ChainStatuses.Active));
        Assert.False(ChainStatuses.IsClosed(null));
        Assert.True(InstrumentTypes.IsDeposit(InstrumentTypes.EarnestMoneyDeposit));
        Assert.True(InstrumentTypes.IsDeposit(InstrumentTypes.SecurityDeposit));
        Assert.False(InstrumentTypes.IsDeposit(InstrumentTypes.AdvanceInvoiceImmediate));
        Assert.False(InstrumentTypes.IsDeposit(null));
    }

    [Fact]
    public void TheErrors_CarryTheirCodesAndParameters()
    {
        Assert.IsType<EntityNotFoundException>(DownPaymentErrors.ChainNotFound());
        Assert.IsType<EntityNotFoundException>(DownPaymentErrors.InstallmentNotFound());
        Assert.IsType<EntityNotFoundException>(DownPaymentErrors.DepositNotFound());
        Assert.IsType<EntityNotFoundException>(DownPaymentErrors.LinkNotFound());
        Assert.IsType<EntityNotFoundException>(DownPaymentErrors.SourceNotFound());
        Assert.IsType<ConflictException>(DownPaymentErrors.ChainExistsForSource());

        var exceeds = DownPaymentErrors.PlanExceedsContract(1000m, 2);
        var notPlanned = DownPaymentErrors.InstallmentNotPlanned("emitted");
        var residual = DownPaymentErrors.AdvanceExceedsResidual(2, 12.5m);

        Assert.Equal("down_payments_plan_exceeds_contract", exceeds.Code);
        Assert.Equal("down_payments_installment_not_planned", notPlanned.Code);
        Assert.Equal(DownPaymentErrors.AdvanceExceedsResidualCode, residual.Code);
        Assert.Contains("12.50", residual.Message, StringComparison.Ordinal);
        Assert.Equal("1000.00", DownPaymentErrors.Money(1000m));
    }

    [Fact]
    public void ThePresets_ListEveryTemplate_AndTheGrossAddsTheVat()
    {
        var presets = InstallmentPlanner.Presets();

        Assert.Equal(InstallmentPlanner.TemplateNames.Count, presets.Count);
        Assert.Equal(3, presets[InstallmentPlanner.Template304030].Count);
        Assert.Equal(1820m, InstallmentPlanner.GrossOf(Bases));
    }

    [Fact]
    public void ThePlan_SplitsEveryAdvanceOverTheVatRates()
    {
        var rows = InstallmentPlanner.Compute(Bases, InstallmentPlanner.Presets()[InstallmentPlanner.Template5050]);

        Assert.Equal(2, rows.Count);
        Assert.Equal(1500m, rows.Sum(r => r.AmountNet));
        Assert.Equal(750m, rows[0].AmountNet);
        Assert.All(rows, r => Assert.Equal(2, r.VatBreakdown.Count));
    }

    [Fact]
    public void ThePlan_RefusesAnEmptyPlan_AMalformedInstallment_AndAnExcess()
    {
        var empty = Assert.Throws<FieldRuleViolationException>(() => InstallmentPlanner.Compute(Bases, []));
        var badInstrument = Assert.Throws<FieldRuleViolationException>(() => InstallmentPlanner.Compute(Bases, [new InstallmentInput("on_order_confirmation", "percentage", 10m, Amount: null, "magic")]));
        var badMode = Assert.Throws<FieldRuleViolationException>(() => InstallmentPlanner.Compute(Bases, [new InstallmentInput("on_order_confirmation", "magic", 10m, Amount: null, InstrumentTypes.AdvanceInvoiceImmediate)]));
        var badTrigger = Assert.Throws<FieldRuleViolationException>(() => InstallmentPlanner.Compute(Bases, [new InstallmentInput("magic", "percentage", 10m, Amount: null, InstrumentTypes.AdvanceInvoiceImmediate)]));
        var excess = Assert.Throws<FieldRuleViolationException>(() => InstallmentPlanner.Compute(Bases, [new InstallmentInput("on_order_confirmation", "percentage", 70m, Amount: null, InstrumentTypes.AdvanceInvoiceImmediate), new InstallmentInput("on_material_delivery", "percentage", 70m, Amount: null, InstrumentTypes.AdvanceInvoiceImmediate)]));

        Assert.Equal("down_payments_plan_requires_installments", empty.Code);
        Assert.Equal("down_payments_installment_invalid_instrument", badInstrument.Code);
        Assert.Equal("down_payments_installment_invalid_mode", badMode.Code);
        Assert.Equal("down_payments_installment_invalid_trigger", badTrigger.Code);
        Assert.StartsWith("down_payments_", excess.Code, StringComparison.Ordinal);
    }

    [Fact]
    public void TheAllocator_SplitsANetOverTheRates_WithoutLosingACent()
    {
        var net = MultiVatAllocator.AllocateNet(100.01m, Bases);
        var gross = MultiVatAllocator.AllocateGross(333.33m, Bases);
        var slice = MultiVatAllocator.Slice(22m, 100m);

        Assert.Equal(100.01m, net.Sum(s => s.Net));
        Assert.Equal(333.33m, gross.Sum(s => s.Gross));
        Assert.Equal((100m, 22m, 122m), (slice.Net, slice.Vat, slice.Gross));
        Assert.Equal(0m, MultiVatAllocator.Drift(333.33m, gross));
    }

    [Fact]
    public void AnAdvance_ComputedOverTheOpenBases_RefusesWhatDoesNotFit()
    {
        var row = InstallmentPlanner.ComputeAdvance("percentage", 10m, amount: null, 1500m, Bases);

        Assert.Equal(150m, row.AmountNet);
        Assert.Throws<FieldRuleViolationException>(() => InstallmentPlanner.ComputeAdvance("fixed_net", percentage: null, 5000m, 1500m, Bases));
    }
}
