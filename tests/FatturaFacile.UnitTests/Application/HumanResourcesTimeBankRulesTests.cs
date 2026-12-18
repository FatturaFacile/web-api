// <copyright file="HumanResourcesTimeBankRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Hcm;
using FatturaFacile.Application.HumanResources.Reconciliation;
using FatturaFacile.Application.HumanResources.Shifts;
using FatturaFacile.Application.HumanResources.TimeBank;
using FatturaFacile.Application.Messaging;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The field rules and the arithmetic of the time bank, the reconciliation, the dashboard and the own shifts.</summary>
public sealed class HumanResourcesTimeBankRulesTests
{
    /// <summary>Signed minutes are required, bounded and may refuse zero.</summary>
    [Fact]
    public void SignedMinutes_AreRequired_Bounded_AndMayRefuseZero()
    {
        var missing = Run(failures => TimeBankValidation.SignedMinutes(failures, default, allowZero: false));
        var zero = Run(failures => TimeBankValidation.SignedMinutes(failures, new Optional<int?>(0), allowZero: false));
        var allowed = Run(failures => TimeBankValidation.SignedMinutes(failures, new Optional<int?>(0), allowZero: true));
        var tooMuch = Run(failures => TimeBankValidation.SignedMinutes(failures, new Optional<int?>(TimeBankValidation.MaximumMinutes + 1), allowZero: false));
        var negative = Run(failures => TimeBankValidation.SignedMinutes(failures, new Optional<int?>(-30), allowZero: false));

        Assert.Equal(["minutes"], Fields(missing));
        Assert.Equal(["minutes"], Fields(zero));
        Assert.Empty(allowed);
        Assert.Equal(["minutes"], Fields(tooMuch));
        Assert.Empty(negative);
    }

    /// <summary>A month is a required period and a limit may be cleared with null but not left out.</summary>
    [Fact]
    public void Month_AndLimit_FollowTheirRules()
    {
        var month = Run(failures => TimeBankValidation.MonthText(failures, new Optional<string?>("2020-13")));
        var goodMonth = Run(failures => TimeBankValidation.MonthText(failures, new Optional<string?>("2020-06")));
        var absent = Run(failures => TimeBankValidation.Limit(failures, "cap_minutes", default, 0, 100));
        var cleared = Run(failures => TimeBankValidation.Limit(failures, "cap_minutes", new Optional<int?>(null), 0, 100));
        var inside = Run(failures => TimeBankValidation.Limit(failures, "cap_minutes", new Optional<int?>(50), 0, 100));
        var outside = Run(failures => TimeBankValidation.Limit(failures, "cap_minutes", new Optional<int?>(101), 0, 100));

        Assert.Equal(["month"], Fields(month));
        Assert.Empty(goodMonth);
        Assert.Equal(["cap_minutes"], Fields(absent));
        Assert.Empty(cleared);
        Assert.Empty(inside);
        Assert.Equal(["cap_minutes"], Fields(outside));
    }

    /// <summary>The anomalies are blocking or warnings and every code has a severity.</summary>
    [Fact]
    public void AnomalyCodes_HaveASeverity()
    {
        Assert.Equal(ReconciliationAnomalyCodes.Blocking, ReconciliationAnomalyCodes.SeverityOf(ReconciliationAnomalyCodes.MissingClockOut));
        Assert.Equal(ReconciliationAnomalyCodes.Warning, ReconciliationAnomalyCodes.SeverityOf(ReconciliationAnomalyCodes.NoTimeAccount));
        Assert.All(ReconciliationAnomalyCodes.All, code => Assert.Contains(ReconciliationAnomalyCodes.SeverityOf(code), ReconciliationAnomalyCodes.Severities));
        Assert.Equal(ReconciliationAnomalyCodes.All.Count, ReconciliationAnomalyCodes.All.Distinct(StringComparer.Ordinal).Count());
    }

    /// <summary>Minutes become hours with two decimals, rounded away from zero.</summary>
    [Fact]
    public void Hours_AreRounded_ToTwoDecimals()
    {
        Assert.Equal(1.5m, PayableHoursDto.HoursOf(90));
        Assert.Equal(0.02m, PayableHoursDto.HoursOf(1));
        Assert.Equal(-0.02m, PayableHoursDto.HoursOf(-1));
        Assert.Equal(0m, PayableHoursDto.HoursOf(0));
        var hours = new PayableHoursDto { WorkedMinutes = 600, CreditedMinutes = 60, TargetMinutes = 480 };
        Assert.Equal(660, hours.PayableMinutes);
        Assert.Equal(180, hours.BalanceMinutes);
        Assert.Equal(11m, hours.PayableHours);
        Assert.Equal(3m, hours.BalanceHours);
    }

    /// <summary>The own shifts need a period of at most one year and a day.</summary>
    [Fact]
    public void MyShifts_NeedABoundedPeriod()
    {
        var validator = new GetMyShiftsQueryValidator();
        var missing = validator.Validate(new GetMyShiftsQuery(null, null));
        var reversed = validator.Validate(new GetMyShiftsQuery(new DateOnly(2027, 3, 2), new DateOnly(2027, 3, 1)));
        var tooLong = validator.Validate(new GetMyShiftsQuery(new DateOnly(2027, 1, 1), new DateOnly(2028, 6, 1)));
        var valid = validator.Validate(new GetMyShiftsQuery(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31)));

        Assert.Equal(["from", "to"], Fields(missing));
        Assert.Equal(["to"], Fields(reversed));
        Assert.Equal(["to"], Fields(tooLong));
        Assert.True(valid.IsValid);
    }

    /// <summary>The dashboard window is bounded and the payroll month needs both its year and its month.</summary>
    [Fact]
    public void HcmDashboard_BoundsItsWindow_AndPeriod()
    {
        var validator = new GetHcmDashboardQueryValidator();

        Assert.True(validator.Validate(new GetHcmDashboardQuery(null, null, null)).IsValid);
        Assert.True(validator.Validate(new GetHcmDashboardQuery(30, 2020, 6)).IsValid);
        Assert.Equal(["days"], Fields(validator.Validate(new GetHcmDashboardQuery(0, null, null))));
        Assert.Equal(["days"], Fields(validator.Validate(new GetHcmDashboardQuery(366, null, null))));
        Assert.Contains("month", Fields(validator.Validate(new GetHcmDashboardQuery(null, 2020, null))));
        Assert.Contains("year", Fields(validator.Validate(new GetHcmDashboardQuery(null, null, 6))));
    }

    private static List<ValidationFailure> Run(Action<ICollection<ValidationFailure>> check)
    {
        List<ValidationFailure> failures = [];
        check(failures);
        return failures;
    }

    private static string[] Fields(IEnumerable<ValidationFailure> failures) => [.. failures.Select(x => x.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static string[] Fields(ValidationResult result) => Fields(result.Errors);
}
