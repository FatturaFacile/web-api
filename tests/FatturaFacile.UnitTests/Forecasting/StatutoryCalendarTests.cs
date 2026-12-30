// <copyright file="StatutoryCalendarTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Forecasting;

namespace FatturaFacile.UnitTests.Forecasting;

/// <summary>The statutory outflows of Italy and Switzerland.</summary>
public sealed class StatutoryCalendarTests
{
    private static readonly StatutoryProfile Profile = new()
    {
        MonthlyPayroll = 1000m,
        MonthlyWithholdingAndContributions = 100m,
        QuarterlyVat = 300m,
        VatAdvance = 264m,
        AnnualIncomeTaxAdvance = 1000m,
        QuarterlySocialSecurity = 450m,
        SocialSecurityReconciliation = 60m,
        PaysFourteenthSalary = true,
    };

    [Fact]
    public void Italy_HasTheF24TheVatTheAdvancesAndTheExtraSalaries()
    {
        var events = StatutoryCalendar.Between("IT", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), Profile);

        Assert.Equal(12, events.Count(e => Is(e, "F24")));
        Assert.Equal((400m, 600m), (events.Single(e => Is(e, "TAX_ADVANCE_JUN")).Amount, events.Single(e => Is(e, "TAX_ADVANCE_NOV")).Amount));
        Assert.Equal(StatutoryCalendar.Payroll, events.Single(e => Is(e, "SALARY_14TH")).Category);
        Assert.Single(events, e => Is(e, "SALARY_13TH"));
        Assert.DoesNotContain(events, e => Is(e, "AVS_LPP"));
    }

    [Fact]
    public void AWeekendDateRollsToMonday_AndKeepsTheNominalDate()
    {
        var events = StatutoryCalendar.Between("IT", new DateOnly(2026, 5, 1), new DateOnly(2026, 5, 31), Profile);

        var vat = events.Single(e => Is(e, "LIPE_Q1"));
        Assert.Equal(("2026-05-18", "2026-05-16"), (vat.Date, vat.NominalDate));
    }

    [Fact]
    public void Switzerland_HasMwstSocialSecurityAndTheThirteenthSalaryOfTheChosenMonth()
    {
        var events = StatutoryCalendar.Between("ch", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), Profile with { SwissThirteenthSalaryMonth = 12 });

        Assert.Equal(4, events.Count(e => Is(e, "AVS_LPP")));
        Assert.Equal(StatutoryCalendar.SocialSecurity, events.Single(e => Is(e, "AVS_LPP_RECONCILIATION")).Category);
        Assert.Contains(events, e => Is(e, "MWST_Q1"));
        Assert.StartsWith("2026-12", events.Single(e => Is(e, "SALARY_13TH")).Date, StringComparison.Ordinal);
        Assert.DoesNotContain(events, e => Is(e, "F24"));
    }

    [Fact]
    public void EventsWithoutAmount_AreLeftOut()
    {
        var events = StatutoryCalendar.Between("CH", new DateOnly(2026, 1, 1), new DateOnly(2027, 12, 31), new StatutoryProfile { PaysThirteenthSalary = false });

        Assert.Empty(events);
    }

    private static bool Is(StatutoryEventDto entry, string code) => string.Equals(entry.Code, code, StringComparison.Ordinal);
}
