// <copyright file="LeaveManagementPoliciesRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.LeaveManagement;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The holiday catalog, the accrual rules, the policy and calendar validators and the JSON helpers of leave management.</summary>
public sealed class LeaveManagementPoliciesRulesTests
{
    private static readonly string[] SwissOnlyEveryCanton = ["2027-01-01", "2027-05-06", "2027-08-01", "2027-12-25"];

    /// <summary>The policy maps to its view with every setting.</summary>
    [Fact]
    public void MappingProfile_MapsThePolicy()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<LeaveManagementMappingProfile>(), NullLoggerFactory.Instance);
        configuration.AssertConfigurationIsValid();

        var view = configuration.CreateMapper().Map<LmPolicyDto>(new LmEntitlementPolicy
        {
            Code = "CH-VAC",
            Country = "CH",
            AnnualEntitlement = 25m,
            MaxCarryOver = 5m,
            ComportoMaxDays = 90,
            Legge104MonthlyDaysLimit = 3m,
        });

        Assert.Equal("CH-VAC", view.Code);
        Assert.Equal(25m, view.AnnualEntitlement);
        Assert.Equal(5m, view.MaxCarryOver);
        Assert.Equal(90, view.ComportoMaxDays);
        Assert.Equal(3m, view.Legge104MonthlyDaysLimit);
        Assert.True(view.ProrateByFte);
        Assert.Equal(12, view.ComportoWindowMonths);
    }

    /// <summary>Switzerland keeps the federal days and the days of the canton, in date order.</summary>
    [Fact]
    public void Catalog_Swiss_ListsFederalAndCantonalDays()
    {
        var ticino = LmHolidayCatalog.Generate("ch", 2027, "ti", null, null, null, LmSundayHolidayRules.CompensatoryPayOrDay);

        Assert.Equal(15, ticino.Count);
        Assert.Equal(ticino.Select(x => x.Date).Order(StringComparer.Ordinal), ticino.Select(x => x.Date));
        foreach (var day in SwissOnlyEveryCanton)
        {
            Assert.Contains(ticino, x => string.Equals(x.Date, day, StringComparison.Ordinal));
        }

        Assert.DoesNotContain(ticino, x => string.Equals(x.Date, "2027-03-26", StringComparison.Ordinal));
        Assert.Contains(ticino, x => string.Equals(x.Date, "2027-03-29", StringComparison.Ordinal));
        Assert.Equal("federal", ticino.First(x => string.Equals(x.Date, "2027-01-01", StringComparison.Ordinal)).Scope);
        Assert.Equal("cantonal", ticino.First(x => string.Equals(x.Date, "2027-06-29", StringComparison.Ordinal)).Scope);
        var nationalDay = ticino.First(x => string.Equals(x.Date, "2027-08-01", StringComparison.Ordinal));
        Assert.True(nationalDay.IsSunday);
        Assert.True(nationalDay.PaidCompensationApplicable);
        Assert.False(nationalDay.IsHalfDay);
    }

    /// <summary>The rule "none" leaves a holiday on a Sunday uncompensated.</summary>
    [Fact]
    public void Catalog_SundayRule_None_DoesNotCompensate()
    {
        var days = LmHolidayCatalog.Generate("CH", 2027, "TI", null, null, null, LmSundayHolidayRules.None);

        var nationalDay = days.First(x => string.Equals(x.Date, "2027-08-01", StringComparison.Ordinal));
        Assert.True(nationalDay.IsSunday);
        Assert.False(nationalDay.PaidCompensationApplicable);
    }

    /// <summary>Ticino is the canton when none is named.</summary>
    [Fact]
    public void Catalog_Swiss_DefaultsToTicino()
    {
        var missing = LmHolidayCatalog.Generate("CH", 2027, null, null, null, null, LmSundayHolidayRules.None);
        var blank = LmHolidayCatalog.Generate("CH", 2027, "  ", null, null, null, LmSundayHolidayRules.None);

        Assert.Contains(missing, x => string.Equals(x.Date, "2027-06-29", StringComparison.Ordinal));
        Assert.Equal(missing.Count, blank.Count);
    }

    /// <summary>The special days of Geneva, Vaud, Glarus, Valais, Neuchatel, Jura and Obwalden are included or left out.</summary>
    [Fact]
    public void Catalog_Swiss_KnowsTheSpecialDaysOfTheCantons()
    {
        var geneva = Dates(LmHolidayCatalog.Generate("CH", 2027, "GE", null, null, null, LmSundayHolidayRules.None));
        var vaud = Dates(LmHolidayCatalog.Generate("CH", 2027, "VD", null, null, null, LmSundayHolidayRules.None));
        var glarus2027 = Dates(LmHolidayCatalog.Generate("CH", 2027, "GL", null, null, null, LmSundayHolidayRules.None));
        var glarus2026 = Dates(LmHolidayCatalog.Generate("CH", 2026, "GL", null, null, null, LmSundayHolidayRules.None));
        var valais = Dates(LmHolidayCatalog.Generate("CH", 2027, "VS", null, null, null, LmSundayHolidayRules.None));
        var neuchatel = Dates(LmHolidayCatalog.Generate("CH", 2027, "NE", null, null, null, LmSundayHolidayRules.None));
        var jura = Dates(LmHolidayCatalog.Generate("CH", 2027, "JU", null, null, null, LmSundayHolidayRules.None));
        var obwalden = Dates(LmHolidayCatalog.Generate("CH", 2027, "OW", null, null, null, LmSundayHolidayRules.None));

        Assert.Contains("2027-09-09", geneva);
        Assert.Contains("2027-12-31", geneva);
        Assert.DoesNotContain("2027-12-26", geneva);
        Assert.Contains("2027-09-20", vaud);
        Assert.Contains("2027-04-01", glarus2027);
        Assert.Contains("2026-04-09", glarus2026);
        Assert.DoesNotContain("2027-03-26", valais);
        Assert.DoesNotContain("2027-03-29", valais);
        Assert.DoesNotContain("2027-05-17", valais);
        Assert.Contains("2027-03-01", neuchatel);
        Assert.Contains("2027-06-23", jura);
        Assert.Contains("2027-09-25", obwalden);
    }

    /// <summary>Italy keeps the national days, Easter included, and the patron saint of a known city.</summary>
    [Fact]
    public void Catalog_Italian_ListsTheNationalDays_AndThePatronSaintOfAKnownCity()
    {
        var national = LmHolidayCatalog.Generate("IT", 2027, null, null, null, null, LmSundayHolidayRules.CompensatoryPayOrDay);
        var milan = LmHolidayCatalog.Generate("IT", 2027, null, " Milano ", null, null, LmSundayHolidayRules.CompensatoryPayOrDay);
        var unknown = LmHolidayCatalog.Generate("IT", 2027, null, "Atlantide", null, null, LmSundayHolidayRules.CompensatoryPayOrDay);

        Assert.Equal(12, national.Count);
        var easter = national.First(x => string.Equals(x.Name, "Pasqua", StringComparison.Ordinal));
        Assert.Equal("2027-03-28", easter.Date);
        Assert.True(easter.PaidCompensationApplicable);
        Assert.Equal(13, milan.Count);
        var patron = milan.First(x => string.Equals(x.Scope, "patron_saint", StringComparison.Ordinal));
        Assert.Equal("2027-12-07", patron.Date);
        Assert.Contains("Ambrogio", patron.Name, StringComparison.Ordinal);
        Assert.Equal(12, unknown.Count);
    }

    /// <summary>A patron saint day that is sent is used, named or not; a day that does not exist is refused.</summary>
    [Fact]
    public void Catalog_Italian_UsesTheSentPatronSaint_AndRefusesAnImpossibleDay()
    {
        var named = LmHolidayCatalog.Generate("IT", 2027, null, "Lodi", "05-10", "  San Bassiano ", LmSundayHolidayRules.None);
        var unnamed = LmHolidayCatalog.Generate("IT", 2027, null, "Lodi", "05-10", " ", LmSundayHolidayRules.None);
        var anonymous = LmHolidayCatalog.Generate("IT", 2027, null, null, "05-10", null, LmSundayHolidayRules.None);
        var ignored = LmHolidayCatalog.Generate("IT", 2027, null, null, "5-10", null, LmSundayHolidayRules.None);

        Assert.Equal("San Bassiano", named.First(x => string.Equals(x.Scope, "patron_saint", StringComparison.Ordinal)).Name);
        Assert.Equal("Santo Patrono (Lodi)", unnamed.First(x => string.Equals(x.Scope, "patron_saint", StringComparison.Ordinal)).Name);
        Assert.Equal("Santo Patrono (Comune)", anonymous.First(x => string.Equals(x.Scope, "patron_saint", StringComparison.Ordinal)).Name);
        Assert.DoesNotContain(ignored, x => string.Equals(x.Scope, "patron_saint", StringComparison.Ordinal));
        _ = Assert.Throws<FieldRuleViolationException>(() => LmHolidayCatalog.Generate("IT", 2027, null, null, "02-30", null, LmSundayHolidayRules.None));
        _ = Assert.Throws<FieldRuleViolationException>(() => LmHolidayCatalog.Generate("IT", 2027, null, null, "13-01", null, LmSundayHolidayRules.None));
        _ = Assert.Throws<FieldRuleViolationException>(() => LmHolidayCatalog.Generate("IT", 2027, null, null, "00-10", null, LmSundayHolidayRules.None));
    }

    /// <summary>A country without catalog and a canton that does not exist are refused.</summary>
    [Fact]
    public void Catalog_RefusesAnUnknownCountry_AndAnUnknownCanton()
    {
        _ = Assert.Throws<FieldRuleViolationException>(() => LmHolidayCatalog.Generate("FR", 2027, null, null, null, null, LmSundayHolidayRules.None));
        _ = Assert.Throws<FieldRuleViolationException>(() => LmHolidayCatalog.Generate("CH", 2027, "XX", null, null, null, LmSundayHolidayRules.None));
        _ = Assert.Throws<ArgumentNullException>(() => LmHolidayCatalog.Generate(null!, 2027, null, null, null, null, LmSundayHolidayRules.None));
        Assert.Equal(26, LmHolidayCatalog.SwissCantons.Count);
        Assert.Equal(12, LmHolidayCatalog.ItalianPatronSaints["milano"].Month);
    }

    /// <summary>The decimal helpers cut products and quotients at eight digits and round results half away from zero.</summary>
    [Fact]
    public void Decimal_CutsAtEightDigits_AndRoundsToTwo()
    {
        Assert.Equal(0.66666666m, LmDecimal.Div(2m, 3m));
        Assert.Equal(0.33333333m, LmDecimal.Mul(0.111111111m, 3m));
        Assert.Equal(1.01m, LmDecimal.Round2(1.005m));
        Assert.Equal(-1.01m, LmDecimal.Round2(-1.005m));
    }

    /// <summary>The full-time share is at most one and defaults to one.</summary>
    [Fact]
    public void FteRatio_IsCapped_AndDefaultsToFullTime()
    {
        Assert.Equal(0.5m, LmAccrualRules.FteRatio(new Employee { FteRatio = 0.5m }));
        Assert.Equal(1m, LmAccrualRules.FteRatio(new Employee { FteRatio = 1.5m }));
        Assert.Equal(1m, LmAccrualRules.FteRatio(new Employee { FteRatio = 0m }));
        Assert.Equal(1m, LmAccrualRules.FteRatio(new Employee { FteRatio = -1m }));
    }

    /// <summary>A month accrues in full unless the employee was hired or left during it; Italy counts whole months from the minimum days, Switzerland the days.</summary>
    [Fact]
    public void ServiceFactor_FollowsTheHireAndTerminationDays()
    {
        var start = new DateOnly(2020, 3, 1);
        var end = new DateOnly(2020, 3, 31);
        var swiss = new LmEntitlementPolicy { Country = "CH" };
        var italian = new LmEntitlementPolicy { Country = "IT", MinDaysWorkedInMonthForAccrual = 15 };

        Assert.Equal(1m, LmAccrualRules.ServiceFactor(new Employee { HireDate = new DateOnly(2019, 1, 1) }, swiss, start, end));
        Assert.Equal(0m, LmAccrualRules.ServiceFactor(new Employee { HireDate = new DateOnly(2020, 4, 1) }, swiss, start, end));
        Assert.Equal(0m, LmAccrualRules.ServiceFactor(new Employee { HireDate = new DateOnly(2019, 1, 1), TerminationDate = new DateOnly(2020, 2, 29) }, swiss, start, end));
        Assert.Equal(0.67741935m, LmAccrualRules.ServiceFactor(new Employee { HireDate = new DateOnly(2020, 3, 11) }, swiss, start, end));
        Assert.Equal(0.32258064m, LmAccrualRules.ServiceFactor(new Employee { HireDate = new DateOnly(2018, 1, 1), TerminationDate = new DateOnly(2020, 3, 10) }, swiss, start, end));
        Assert.Equal(0m, LmAccrualRules.ServiceFactor(new Employee { HireDate = new DateOnly(2020, 3, 20) }, italian, start, end));
        Assert.Equal(1m, LmAccrualRules.ServiceFactor(new Employee { HireDate = new DateOnly(2020, 3, 17) }, italian, start, end));
        Assert.Equal(1m, LmAccrualRules.ServiceFactor(new Employee { HireDate = new DateOnly(2018, 1, 1), TerminationDate = new DateOnly(2020, 5, 1) }, italian, start, end));
    }

    /// <summary>The balance adds the carry-over and the accrual and takes off the curtailment, the leave taken, planned and waiting.</summary>
    [Fact]
    public void Available_AddsCredits_AndTakesOffDebits()
    {
        var ledger = new LmAccrualLedger { PriorYearCarryOver = 2m, AccruedYtd = 3m, CurtailmentReductionYtd = 1m, TakenYtd = 1m, PlannedApprovedFuture = 0.5m, PendingApprovalAmount = 0.255m };

        Assert.Equal(2.25m, LmAccrualRules.Available(ledger));
    }

    /// <summary>Without carry-over nothing expires; the projection is still computed.</summary>
    [Fact]
    public void Refresh_WithoutCarryOver_ClearsTheDeadline()
    {
        var ledger = new LmAccrualLedger { AccruedYtd = 4m, TakenYtd = 1m, ExpiringCarryOverAmount = 9m, DeadlineAlertLevel = LmDeadlineAlertLevels.Critical };

        LmAccrualRules.Refresh(ledger, new LmEntitlementPolicy { ExpirationMonths = 3 }, new DateOnly(2020, 1, 1));

        Assert.Equal(3m, ledger.ProjectedYearEndBalance);
        Assert.Equal(0m, ledger.ExpiringCarryOverAmount);
        Assert.Equal(LmDeadlineAlertLevels.None, ledger.DeadlineAlertLevel);
        Assert.Null(ledger.ExpirationDeadlineDate);
    }

    /// <summary>The Italian eighteen month rule expires the carry-over of a year on 30 June two years later, with alerts at 180 and 60 days.</summary>
    /// <param name="asOf">The day the alert is judged on.</param>
    /// <param name="expected">The expected alert level.</param>
    [Theory]
    [InlineData("2021-07-01", "expired")]
    [InlineData("2021-06-30", "critical")]
    [InlineData("2021-05-01", "critical")]
    [InlineData("2021-04-30", "warning")]
    [InlineData("2021-01-01", "warning")]
    [InlineData("2020-12-31", "none")]
    public void Refresh_ItalianEighteenMonthRule_GradesTheAlert(string asOf, string expected)
    {
        var ledger = new LmAccrualLedger { FiscalYear = 2020, PriorYearCarryOver = 5m, TakenYtd = 2m };

        LmAccrualRules.Refresh(ledger, new LmEntitlementPolicy { Inps18MonthAlertEnabled = true, ExpirationMonths = 1 }, DateOnly.Parse(asOf, CultureInfo.InvariantCulture));

        Assert.Equal(new DateOnly(2021, 6, 30), ledger.ExpirationDeadlineDate);
        Assert.Equal(3m, ledger.ExpiringCarryOverAmount);
        Assert.Equal(expected, ledger.DeadlineAlertLevel);
    }

    /// <summary>The expiration months of the policy end the carry-over after that many months of the year, with alerts at 90 and 30 days.</summary>
    /// <param name="asOf">The day the alert is judged on.</param>
    /// <param name="expected">The expected alert level.</param>
    [Theory]
    [InlineData("2020-04-01", "expired")]
    [InlineData("2020-03-31", "critical")]
    [InlineData("2020-03-01", "critical")]
    [InlineData("2020-02-29", "warning")]
    [InlineData("2020-01-01", "warning")]
    [InlineData("2019-12-31", "none")]
    public void Refresh_ExpirationMonths_GradesTheAlert(string asOf, string expected)
    {
        var ledger = new LmAccrualLedger { FiscalYear = 2020, PriorYearCarryOver = 5m };

        LmAccrualRules.Refresh(ledger, new LmEntitlementPolicy { ExpirationMonths = 3 }, DateOnly.Parse(asOf, CultureInfo.InvariantCulture));

        Assert.Equal(new DateOnly(2020, 3, 31), ledger.ExpirationDeadlineDate);
        Assert.Equal(5m, ledger.ExpiringCarryOverAmount);
        Assert.Equal(expected, ledger.DeadlineAlertLevel);
    }

    /// <summary>A carry-over that is used up, or without a policy that expires it, raises no alert.</summary>
    [Fact]
    public void Refresh_WithoutAnExpiryRule_RaisesNoAlert()
    {
        var consumed = new LmAccrualLedger { FiscalYear = 2020, PriorYearCarryOver = 2m, TakenYtd = 3m };
        var noPolicy = new LmAccrualLedger { FiscalYear = 2020, PriorYearCarryOver = 2m };
        var plain = new LmAccrualLedger { FiscalYear = 2020, PriorYearCarryOver = 2m };

        LmAccrualRules.Refresh(consumed, new LmEntitlementPolicy { ExpirationMonths = 3, Inps18MonthAlertEnabled = true }, new DateOnly(2020, 6, 1));
        LmAccrualRules.Refresh(noPolicy, null, new DateOnly(2020, 6, 1));
        LmAccrualRules.Refresh(plain, new LmEntitlementPolicy(), new DateOnly(2020, 6, 1));

        Assert.Equal(0m, consumed.ExpiringCarryOverAmount);
        Assert.Equal(LmDeadlineAlertLevels.None, consumed.DeadlineAlertLevel);
        Assert.Equal(2m, noPolicy.ExpiringCarryOverAmount);
        Assert.Equal(LmDeadlineAlertLevels.None, noPolicy.DeadlineAlertLevel);
        Assert.Equal(LmDeadlineAlertLevels.None, plain.DeadlineAlertLevel);
    }

    /// <summary>The accrual journal is written and read back; a missing or unreadable one is empty.</summary>
    [Fact]
    public void LedgerJson_RoundTripsTheJournal_AndReadsGarbageAsEmpty()
    {
        var journal = new Dictionary<string, LmJournalEntryDto>(StringComparer.Ordinal)
        {
            ["2020-03"] = new() { Amount = 2m, FteFactor = 1m, ServiceFactor = 0.68m, CalculatedAt = "2020-03-31T00:00:00.0000000+00:00" },
        };

        var json = LmLedgerJson.Serialize(journal);
        var read = LmLedgerJson.Journal(json);

        Assert.Contains("\"service_factor\":0.68", json, StringComparison.Ordinal);
        Assert.Equal(0.68m, read["2020-03"].ServiceFactor);
        Assert.Empty(LmLedgerJson.Journal(null));
        Assert.Empty(LmLedgerJson.Journal("  "));
        Assert.Empty(LmLedgerJson.Journal("{broken"));
        Assert.Empty(LmLedgerJson.Journal("null"));
    }

    /// <summary>Holidays and working days are written as the JSON a calendar stores and read back.</summary>
    [Fact]
    public void HolidayJson_WritesWhatItReads()
    {
        var holidays = LmHolidayJson.Holidays(LmHolidayJson.Serialize([new LmHolidayEntryDto { Date = "2027-08-01", Name = "National Day", Scope = "federal", IsSunday = true, PaidCompensationApplicable = true }]));
        var days = LmHolidayJson.WorkingDays(LmHolidayJson.SerializeWorkingDays(["MON", "TUE"]));

        var entry = Assert.Single(holidays);
        Assert.Equal("2027-08-01", entry.Date);
        Assert.True(entry.IsSunday);
        Assert.True(entry.PaidCompensationApplicable);
        Assert.False(entry.IsHalfDay);
        Assert.Equal(["MON", "TUE"], days);
    }

    /// <summary>The ledger view carries the balances, the deadline text and the employee.</summary>
    [Fact]
    public void LedgerView_CarriesTheBalances()
    {
        var ledger = new LmAccrualLedger
        {
            FiscalYear = 2020,
            Country = "CH",
            LeaveType = LmLeaveTypeCodes.AnnualVacation,
            AccruedYtd = 2m,
            ExpirationDeadlineDate = new DateOnly(2020, 1, 31),
            AccrualJournalJson = LmLedgerJson.Serialize(new Dictionary<string, LmJournalEntryDto>(StringComparer.Ordinal) { ["2020-03"] = new() { Amount = 2m } }),
        };

        var withEmployee = LmViews.Ledger(ledger, new Employee { FullName = "Ada Rossi", EmployeeNumber = "E-1" });
        var anonymous = LmViews.Ledger(new LmAccrualLedger(), null);

        Assert.Equal("Ada Rossi", withEmployee.EmployeeName);
        Assert.Equal("E-1", withEmployee.EmployeeNumber);
        Assert.Equal("2020-01-31", withEmployee.ExpirationDeadlineDate);
        Assert.Equal(2m, withEmployee.AccrualJournal["2020-03"].Amount);
        Assert.Null(anonymous.EmployeeName);
        Assert.Null(anonymous.ExpirationDeadlineDate);
        Assert.Empty(anonymous.AccrualJournal);
    }

    /// <summary>The policy validator follows the Laravel rules.</summary>
    /// <returns>A task that completes when the checks are done.</returns>
    [Fact]
    public async Task PolicyValidator_FollowsTheLaravelRules()
    {
        var validator = new SavePolicyCommandValidator();

        var empty = await validator.ValidateAsync(new SavePolicyCommand());
        var broken = await validator.ValidateAsync(new SavePolicyCommand
        {
            Code = new string('c', 61),
            Name = new string('n', 161),
            Country = "FR",
            LeaveType = "Nope",
            CcnlOrContractRef = new string('r', 121),
            UnitMode = "weeks",
            AnnualEntitlement = 3001m,
            AnnualEntitlementUnder20 = -1m,
            AnnualEntitlementOver50 = 3001m,
            HoursPerWorkday = 0m,
            AccrualFrequency = "daily",
            MinDaysWorkedInMonthForAccrual = 32,
            MaxCarryOver = -0.5m,
            ExpirationMonths = 0,
            WaitingPeriodDays = 366,
            EmployerIndemnityPercent = 101m,
            InsurerIndemnityPercent = -1m,
            InsurerIndemnityPercentTier2 = 100.5m,
            ComportoMaxDays = 1096,
            ComportoWindowMonths = 61,
            ChCurtailmentGraceMonths = 13,
            Legge104MonthlyDaysLimit = 32m,
        });
        var valid = await validator.ValidateAsync(new SavePolicyCommand
        {
            Code = "CH-VAC",
            Name = "Vacation",
            Country = "CH",
            LeaveType = LmLeaveTypeCodes.AnnualVacation,
            UnitMode = LmUnitModes.Days,
            AnnualEntitlement = 0m,
            AccrualFrequency = LmAccrualFrequencies.None,
        });

        foreach (var key in new[] { "code", "name", "country", "leave_type", "unit_mode", "annual_entitlement", "accrual_frequency" })
        {
            Assert.Contains(empty.Errors, e => string.Equals(e.PropertyName, key, StringComparison.Ordinal));
        }

        Assert.Equal(7, empty.Errors.Count);
        foreach (var key in new[]
        {
            "code", "name", "country", "leave_type", "ccnl_or_contract_ref", "unit_mode", "annual_entitlement", "annual_entitlement_under_20",
            "annual_entitlement_over_50", "hours_per_workday", "accrual_frequency", "min_days_worked_in_month_for_accrual", "max_carry_over",
            "expiration_months", "waiting_period_days", "employer_indemnity_percent", "insurer_indemnity_percent", "insurer_indemnity_percent_tier2",
            "comporto_max_days", "comporto_window_months", "ch_curtailment_grace_months", "legge_104_monthly_days_limit",
        })
        {
            Assert.Contains(broken.Errors, e => string.Equals(e.PropertyName, key, StringComparison.Ordinal));
        }

        Assert.Contains(broken.Errors, e => e.ErrorMessage.Contains("at least 1", StringComparison.Ordinal));
        Assert.Contains(broken.Errors, e => e.ErrorMessage.Contains("not be greater than 3000", StringComparison.Ordinal));
        Assert.True(valid.IsValid);
    }

    /// <summary>The calendar validator follows the Laravel rules.</summary>
    /// <returns>A task that completes when the checks are done.</returns>
    [Fact]
    public async Task CalendarValidator_FollowsTheLaravelRules()
    {
        var validator = new SaveHolidayCalendarCommandValidator();

        var empty = await validator.ValidateAsync(new SaveHolidayCalendarCommand());
        var broken = await validator.ValidateAsync(new SaveHolidayCalendarCommand
        {
            Code = new string('c', 61),
            Name = new string('n', 161),
            Country = "FR",
            CantonOrProvinceCode = new string('x', 21),
            MunicipalityName = new string('m', 121),
            MunicipalityPatronSaintDate = "13-40",
            MunicipalityPatronSaintName = new string('s', 121),
            Year = 1999,
            SundayHolidayRule = "always",
        });
        var tooLate = await validator.ValidateAsync(new SaveHolidayCalendarCommand { Code = "x", Name = "x", Country = "CH", Year = 2101 });
        var valid = await validator.ValidateAsync(new SaveHolidayCalendarCommand { Code = "x", Name = "x", Country = "IT", Year = 2027, MunicipalityPatronSaintDate = "12-07", SundayHolidayRule = LmSundayHolidayRules.None });

        foreach (var key in new[] { "code", "name", "country", "year" })
        {
            Assert.Contains(empty.Errors, e => string.Equals(e.PropertyName, key, StringComparison.Ordinal));
        }

        foreach (var key in new[] { "code", "name", "country", "canton_or_province_code", "municipality_name", "municipality_patron_saint_date", "municipality_patron_saint_name", "year", "sunday_holiday_rule" })
        {
            Assert.Contains(broken.Errors, e => string.Equals(e.PropertyName, key, StringComparison.Ordinal));
        }

        Assert.Contains(tooLate.Errors, e => string.Equals(e.PropertyName, "year", StringComparison.Ordinal));
        Assert.True(valid.IsValid);
    }

    /// <summary>The accrual, catalog and payroll validators check the year, month and country.</summary>
    /// <returns>A task that completes when the checks are done.</returns>
    [Fact]
    public async Task QueryValidators_CheckTheYearMonthAndCountry()
    {
        var accrual = new CalculateMonthlyAccrualsCommandValidator();
        var catalog = new GetHolidayCatalogQueryValidator();
        var payroll = new GetPayrollSummaryQueryValidator();

        var emptyAccrual = await accrual.ValidateAsync(new CalculateMonthlyAccrualsCommand());
        var brokenAccrual = await accrual.ValidateAsync(new CalculateMonthlyAccrualsCommand { FiscalYear = 1999, Month = 13, Country = "FR" });
        var validAccrual = await accrual.ValidateAsync(new CalculateMonthlyAccrualsCommand { FiscalYear = 2027, Month = 12, Country = "CH" });
        var brokenCatalog = await catalog.ValidateAsync(new GetHolidayCatalogQuery("FR", 2101, null, null, null, null));
        var validCatalog = await catalog.ValidateAsync(new GetHolidayCatalogQuery(null, null, null, null, null, null));
        var brokenPayroll = await payroll.ValidateAsync(new GetPayrollSummaryQuery(1999, 0, "fr"));
        var validPayroll = await payroll.ValidateAsync(new GetPayrollSummaryQuery(null, null, "ch"));

        Assert.Equal(["fiscal_year", "month"], emptyAccrual.Errors.Select(e => e.PropertyName));
        Assert.Equal(["fiscal_year", "month", "country"], brokenAccrual.Errors.Select(e => e.PropertyName));
        Assert.True(validAccrual.IsValid);
        Assert.Equal(["year", "country"], brokenCatalog.Errors.Select(e => e.PropertyName));
        Assert.True(validCatalog.IsValid);
        Assert.Equal(["year", "month", "country"], brokenPayroll.Errors.Select(e => e.PropertyName));
        Assert.True(validPayroll.IsValid);
    }

    private static HashSet<string> Dates(IEnumerable<LmHolidayEntryDto> entries) => [.. entries.Select(x => x.Date)];
}
