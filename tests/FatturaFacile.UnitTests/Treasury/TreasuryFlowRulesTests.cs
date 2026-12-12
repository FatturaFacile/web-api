// <copyright file="TreasuryFlowRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.FxRisk;
using FatturaFacile.Application.Treasury.PaymentFlows;
using FatturaFacile.Application.Treasury.Scadenzario;

namespace FatturaFacile.UnitTests.Treasury;

/// <summary>The tax calendar, the value at risk and the payment flow rules.</summary>
public sealed class TreasuryFlowRulesTests
{
    [Theory]
    [InlineData(2025, 4, 20)]
    [InlineData(2026, 4, 5)]
    public void Easter_IsFound(int year, int month, int day) => Assert.Equal(new DateOnly(year, month, day), F24DeadlineCalendar.Easter(year));

    [Fact]
    public void Calendar_MovesHolidaysAndWeekends()
    {
        Assert.Equal(new DateOnly(2026, 4, 7), F24DeadlineCalendar.NextWorkingDay(new DateOnly(2026, 4, 6)));
        Assert.Equal(new DateOnly(2026, 8, 17), F24DeadlineCalendar.NextWorkingDay(new DateOnly(2026, 8, 15)));
        Assert.Equal(48, F24DeadlineCalendar.ForYear(2026).Count);
    }

    [Fact]
    public void ValueAtRisk_NeedsTenRates()
    {
        Assert.Null(ValueAtRisk.At95(1000m, [1m, 1.1m]));
        Assert.Equal(0m, ValueAtRisk.At95(1000m, [.. Enumerable.Repeat(1.1m, 12)]));
    }

    [Fact]
    public void Rules_AcceptAPlainSepaPayment_AndReportWhatIsWrong()
    {
        var flow = PaymentFlowDefinition.Find(PaymentFlowDefinition.SepaPain001V03)!;
        var good = new PaymentFlowLineInput("Supplier", "DE89370400440532013000", null, 10m, "EUR", "Invoice 1", null, "E2E-1", null);
        var bad = new PaymentFlowLineInput(new string('x', 71) + "|", "BR1800360305000010009795493C1", null, 0m, "CHF", new string('y', 141), "XX", "E2E-2", null);

        Assert.Empty(PaymentFlowRules.Check(flow, "IT60X0542811101000000123456", [good], cuc: null));
        var issues = PaymentFlowRules.Check(flow, "nope", [good, bad], cuc: "x");

        Assert.Contains("bank_account_id", issues.Keys);
        Assert.Contains("cuc", issues.Keys);
        Assert.Contains("lines", issues.Keys);
        Assert.Contains("lines.1.amount", issues.Keys);
        Assert.Contains("lines.1.currency", issues.Keys);
        Assert.Contains("lines.1.recipient_name", issues.Keys);
        Assert.Contains("lines.1.recipient_iban", issues.Keys);
        Assert.Contains("lines.1.remittance_reference", issues.Keys);
        Assert.Contains("lines.1.structured_creditor_ref", issues.Keys);
    }
}
