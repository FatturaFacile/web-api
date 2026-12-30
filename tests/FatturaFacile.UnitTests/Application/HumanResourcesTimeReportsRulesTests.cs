// <copyright file="HumanResourcesTimeReportsRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.HumanResources.TimeClockDetails;
using FatturaFacile.Application.HumanResources.TimeProfiles;
using FatturaFacile.Application.HumanResources.TimeReports;
using FatturaFacile.Application.HumanResources.Timesheets;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The compliance rules, the exports, the field rules and the views of the working time reports, profiles, timesheets, meals and punches.</summary>
public sealed class HumanResourcesTimeReportsRulesTests
{
    private static readonly DateTimeOffset Now = new(2027, 3, 10, 12, 0, 0, TimeSpan.Zero);

    private static readonly Guid Ada = new(0x11111111, 0x2222, 0x3333, 0x44, 0x44, 0x55, 0x55, 0x55, 0x55, 0x55, 0x55);

    /// <summary>A period must be sent, cannot be reversed, and a report covers at most a year.</summary>
    [Fact]
    public void PeriodRules_RequireAndBoundThePeriod()
    {
        var empty = new List<ValidationFailure>();
        TimePeriodRules.Check(empty, from: null, to: null, limitToYear: true);
        var reversed = new List<ValidationFailure>();
        TimePeriodRules.Check(reversed, new DateOnly(2027, 3, 10), new DateOnly(2027, 3, 9), limitToYear: true);
        var tooLong = new List<ValidationFailure>();
        TimePeriodRules.Check(tooLong, new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 2), limitToYear: true);
        var longButAllowed = new List<ValidationFailure>();
        TimePeriodRules.Check(longButAllowed, new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 2), limitToYear: false);
        var exactYear = new List<ValidationFailure>();
        TimePeriodRules.Check(exactYear, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), limitToYear: true);

        Assert.Equal(["from", "to"], Fields(empty));
        Assert.Equal(["to"], Fields(reversed));
        Assert.Contains("one year", tooLong[0].ErrorMessage, StringComparison.Ordinal);
        Assert.Empty(longButAllowed);
        Assert.Empty(exactYear);
    }

    /// <summary>The query validators of the reports share the period rule.</summary>
    [Fact]
    public void QueryValidators_CheckThePeriod()
    {
        var day = new DateOnly(2027, 3, 9);
        Assert.Equal(["from", "to"], Fields(new GetTimeReportQueryValidator().Validate(new GetTimeReportQuery(null, null, null))));
        Assert.True(new GetTimeReportQueryValidator().Validate(new GetTimeReportQuery(null, day, day)).IsValid);
        Assert.Equal(["from", "to"], Fields(new GetPayrollTimeViewQueryValidator().Validate(new GetPayrollTimeViewQuery(null, null, null))));
        Assert.True(new GetPayrollTimeViewQueryValidator().Validate(new GetPayrollTimeViewQuery(null, day, day)).IsValid);
        Assert.Equal(["from", "to"], Fields(new ListMealBookingsQueryValidator().Validate(new ListMealBookingsQuery(null!, null, null, null))));
        Assert.True(new ListMealBookingsQueryValidator().Validate(new ListMealBookingsQuery(null!, null, day, day)).IsValid);

        var alerts = new GetTimeComplianceAlertsQueryValidator();
        Assert.True(alerts.Validate(new GetTimeComplianceAlertsQuery(null, day, day, "it")).IsValid);
        Assert.True(alerts.Validate(new GetTimeComplianceAlertsQuery(null, day, day, null)).IsValid);
        Assert.Contains("jurisdiction", Fields(alerts.Validate(new GetTimeComplianceAlertsQuery(null, day, day, "FR"))));

        var audit = new ListTimeAuditQueryValidator();
        Assert.True(audit.Validate(new ListTimeAuditQuery(null!, null, null, null)).IsValid);
        Assert.Contains("to", Fields(audit.Validate(new ListTimeAuditQuery(null!, null, day, day.AddDays(-1)))));
    }

    /// <summary>The export needs a period, a format and a jurisdiction.</summary>
    [Fact]
    public void ExportValidator_ChecksFormatAndJurisdiction()
    {
        var validator = new ExportTimeQueryValidator();
        var day = new DateOnly(2027, 3, 9);

        Assert.Equal(["from", "to", "format", "jurisdiction"], Fields(validator.Validate(new ExportTimeQuery(null, null, null, null, null))));
        Assert.Equal(["format", "jurisdiction"], Fields(validator.Validate(new ExportTimeQuery(null, day, day, "pdf", "FR"))));
        Assert.True(validator.Validate(new ExportTimeQuery(null, day, day.AddYears(2), "lul_csv", "IT")).IsValid);
    }

    /// <summary>The rest between an exit and the next entry must be 11 hours (art. 7 D.Lgs. 66/2003).</summary>
    [Fact]
    public void ItalyRest_FlagsShortRests()
    {
        var events = new[]
        {
            Event(Ada, ClockEventTypes.In, new DateTime(2027, 3, 8, 8, 0, 0, DateTimeKind.Utc)),
            Event(Ada, ClockEventTypes.BreakStart, new DateTime(2027, 3, 8, 12, 0, 0, DateTimeKind.Utc)),
            Event(Ada, ClockEventTypes.BreakEnd, new DateTime(2027, 3, 8, 13, 0, 0, DateTimeKind.Utc)),
            Event(Ada, ClockEventTypes.Out, new DateTime(2027, 3, 8, 22, 0, 0, DateTimeKind.Utc)),
            Event(Ada, ClockEventTypes.In, new DateTime(2027, 3, 9, 6, 30, 0, DateTimeKind.Utc)),
            Event(Ada, ClockEventTypes.Out, new DateTime(2027, 3, 9, 14, 0, 0, DateTimeKind.Utc)),
            Event(Ada, ClockEventTypes.In, new DateTime(2027, 3, 10, 6, 0, 0, DateTimeKind.Utc)),
            Event(Ada, ClockEventTypes.Out, new DateTime(2027, 3, 10, 14, 0, 0, DateTimeKind.Utc)),
        };

        var violations = ItalyComplianceCalculator.CheckRestPeriods(events);

        var violation = Assert.Single(violations);
        Assert.Equal("rest_11h", violation.Type);
        Assert.Equal(8.5m, violation.ActualHours);
        Assert.Equal(11m, violation.LimitHours);
        Assert.Equal(Ada, violation.UserId);
        Assert.Equal("2027-03-09", violation.Date);
        Assert.Empty(ItalyComplianceCalculator.CheckRestPeriods([]));
    }

    /// <summary>The average of the weekly hours over the period must not pass 48.</summary>
    [Fact]
    public void ItalyWeekly_ComparesTheAverage()
    {
        var heavy = Enumerable.Range(0, 7).Select(day => Day(Ada, new DateOnly(2027, 3, 1).AddDays(day), 600)).ToArray();
        var light = Enumerable.Range(0, 7).Select(day => Day(Ada, new DateOnly(2027, 3, 1).AddDays(day), 400)).ToArray();

        var violation = Assert.Single(ItalyComplianceCalculator.CheckWeekly48Hours(heavy));
        Assert.Equal("weekly_48h_avg", violation.Type);
        Assert.Equal(70m, violation.ActualHours);
        Assert.Equal(48m, violation.LimitHours);
        Assert.Equal("2027-03-01", violation.Date);
        Assert.Empty(ItalyComplianceCalculator.CheckWeekly48Hours(light));
        Assert.Empty(ItalyComplianceCalculator.CheckWeekly48Hours([]));
    }

    /// <summary>Longer days need longer breaks (art. 15 LL) and days over 7 hours a qualifying break (art. 73 OLL 1).</summary>
    [Fact]
    public void SwissBreaks_FollowTheThresholds()
    {
        var day = new DateOnly(2027, 3, 1);
        var records = new[]
        {
            Day(Ada, day, 300),
            Day(Ada, day.AddDays(1), 340, breakMinutes: 10),
            Day(Ada, day.AddDays(2), 340, breakMinutes: 15),
            Day(Ada, day.AddDays(3), 430, breakMinutes: 15, qualifying: 0),
            Day(Ada, day.AddDays(4), 430, breakMinutes: 30, qualifying: 30),
            Day(Ada, day.AddDays(5), 545, breakMinutes: 30, qualifying: 45),
        };

        var breaks = SwitzerlandComplianceCalculator.CheckDailyBreaks(records);
        var qualifying = SwitzerlandComplianceCalculator.CheckQualifyingBreaks(records);

        Assert.Equal(["2027-03-02", "2027-03-04", "2027-03-06"], breaks.Select(x => x.Date));
        Assert.All(breaks, x => Assert.Equal("break_missing", x.Type));
        Assert.Equal([15, 30, 60], breaks.Select(x => x.RequiredBreakMinutes!.Value));
        Assert.Equal([10, 15, 30], breaks.Select(x => x.ActualBreakMinutes!.Value));
        Assert.Equal(["2027-03-04"], qualifying.Select(x => x.Date));
        Assert.Equal("qualifying_break_missing", qualifying[0].Type);
        Assert.Equal(0, qualifying[0].QualifyingBreakMinutes);
        Assert.Equal(7.17m, qualifying[0].WorkedHours);
    }

    /// <summary>The CSV text neutralizes formulas, and quotes separators, quotes and line breaks.</summary>
    [Fact]
    public void CsvText_EscapesValues()
    {
        Assert.Equal(string.Empty, CsvText.Escape(null));
        Assert.Equal("plain", CsvText.Escape("plain"));
        Assert.Equal("'=SUM(A1)", CsvText.Escape("=SUM(A1)"));
        Assert.Equal("'+1", CsvText.Escape("+1"));
        Assert.Equal("'-1", CsvText.Escape("-1"));
        Assert.Equal("'@here", CsvText.Escape("@here"));
        Assert.Equal("\"a;b\"", CsvText.Escape("a;b"));
        Assert.Equal("\"say \"\"hi\"\"\"", CsvText.Escape("say \"hi\""));
        Assert.Equal("\"line\nbreak\"", CsvText.Escape("line\nbreak"));
        Assert.Equal("a\r\nb\r\n", CsvText.Join(["a", "b"]));
    }

    /// <summary>The LUL export has one row per day, with Italian dates and decimal commas.</summary>
    [Fact]
    public void LulCsv_WritesOneRowPerDay()
    {
        var record = Day(Ada, new DateOnly(2027, 3, 9), 450, note: "Smart; day", location: WorkLocations.Remote);
        record.StartTime = new DateTime(2027, 3, 9, 7, 0, 0, DateTimeKind.Utc);
        record.EndTime = new DateTime(2027, 3, 9, 15, 30, 0, DateTimeKind.Utc);

        var csv = LulCsvBuilder.Build([record, Day(Ada, new DateOnly(2027, 3, 10), 100)], new Dictionary<Guid, string> { [Ada] = "Ada Rossi" });

        var lines = csv.Split("\r\n");
        Assert.Equal("MATRICOLA;COGNOME_NOME;DATA;ORA_INIZIO;ORA_FINE;ORE_LAVORATE;TIPO;NOTE;LUOGO_LAVORO", lines[0]);
        Assert.Equal("11111111;Ada Rossi;09/03/2027;08:00;16:30;7,50;ORD;\"Smart; day\";remote", lines[1]);
        Assert.Equal("11111111;Ada Rossi;10/03/2027;;;1,67;ORD;;", lines[2]);
        Assert.Equal(string.Empty, lines[3]);
    }

    /// <summary>The SECO export derives the break from the span and flags the night workers.</summary>
    [Fact]
    public void SecoCsv_DerivesBreaksAndNightWork()
    {
        var withSpan = Day(Ada, new DateOnly(2027, 3, 9), 450);
        withSpan.StartTime = new DateTime(2027, 3, 9, 7, 0, 0, DateTimeKind.Utc);
        withSpan.EndTime = new DateTime(2027, 3, 9, 16, 0, 0, DateTimeKind.Utc);
        var withoutSpan = Day(Ada, new DateOnly(2027, 3, 10), 100, note: "=cmd");

        var day = SecoCsvBuilder.Build([withSpan, withoutSpan], new Dictionary<Guid, string> { [Ada] = "Ada Rossi" }, new HashSet<Guid> { Ada });
        var other = SecoCsvBuilder.Build([withoutSpan], new Dictionary<Guid, string>(), new HashSet<Guid>());

        var lines = day.Split("\r\n");
        Assert.StartsWith("Mitarbeiter-Nr;Name;Datum;", lines[0], StringComparison.Ordinal);
        Assert.Equal($"{Ada};Ada Rossi;09.03.2027;08:00;17:00;90;450;J;;", lines[1]);
        Assert.Equal($"{Ada};Ada Rossi;10.03.2027;;;0;100;J;'=cmd;", lines[2]);
        Assert.Contains(";N;", other, StringComparison.Ordinal);
    }

    /// <summary>The stored history is read back with the types the chain hashes.</summary>
    [Fact]
    public void ReportJson_ReadsStoredValues()
    {
        Assert.Null(TimeReportJson.Parse(null));
        Assert.Null(TimeReportJson.Parse("  "));
        Assert.Null(TimeReportJson.ToValues(null));
        Assert.Null(TimeReportJson.ToValues("[1,2]"));

        var values = TimeReportJson.ToValues(/*lang=json,strict*/ "{\"a\":\"text\",\"b\":3,\"c\":true,\"d\":false,\"e\":null,\"f\":1.5,\"g\":[1]}")!;

        Assert.Equal("text", values["a"]);
        Assert.Equal(3L, values["b"]);
        Assert.True(values["c"] is true);
        Assert.True(values["d"] is false);
        Assert.Null(values["e"]);
        Assert.Equal(1.5m, values["f"]);
        Assert.Equal("[1]", values["g"]);
        Assert.Equal(TimeAuditChain.Canonical(values.ToDictionary(x => x.Key, x => x.Value)), TimeAuditChain.Canonical(values));
    }

    /// <summary>A report is shown with its days, weeks, balance and local instants.</summary>
    [Fact]
    public void ReportViews_ShowTheEvaluation()
    {
        var report = new WorkingTimeReport { EmployeeId = Ada, EmployeeName = "Ada Rossi", From = new DateTime(2027, 3, 1), To = new DateTime(2027, 3, 2) };
        report.Days.Add(new WorkingDayResult { Date = new DateTime(2027, 3, 1), WorkedMinutes = 480, TargetMinutes = 504, FirstIn = new DateTime(2027, 3, 1, 8, 0, 0), LastOut = new DateTime(2027, 3, 1, 17, 0, 0), RestBeforeMinutes = 700, Absence = "Holiday" });
        report.Days.Add(new WorkingDayResult { Date = new DateTime(2027, 3, 2), WorkedMinutes = 0 });
        report.Days[1].Issues.Add("Something");
        report.Weeks.Add(new WorkingWeekResult(new DateTime(2027, 3, 1), 480, 2700, 0));
        report.Issues.Add("Period issue");

        var view = TimeReportViews.View(report, new Dictionary<string, int> { ["total_days"] = 1 });

        Assert.Equal("2027-03-01", view.From);
        Assert.Equal(480, view.WorkedMinutes);
        Assert.Equal(-24, view.BalanceMinutes);
        Assert.Equal("-0:24", view.Balance);
        Assert.Equal("2027-03-01T08:00:00+01:00", view.Days[0].FirstIn);
        Assert.Equal("2027-03-01T17:00:00+01:00", view.Days[0].LastOut);
        Assert.Null(view.Days[1].FirstIn);
        Assert.Equal(700, view.Days[0].RestBeforeMinutes);
        Assert.Equal(1, view.DaysWithIssues);
        Assert.Equal("2027-03-01", view.Weeks[0].WeekStart);
        Assert.Equal(["Period issue"], view.Issues);
        Assert.Equal(1, view.WorkLocationDays["total_days"]);
    }

    /// <summary>An unconfigured profile shows the defaults; a saved one hides the salary.</summary>
    [Fact]
    public void ProfileViews_ShowDefaultsAndHideTheSalary()
    {
        var defaults = TimeProfileViews.View(Ada, profile: null);
        var saved = new TimeProfile { UserId = Ada, Mode = TimeRecordingMode.Waived, AnnualGrossSalaryProtected = "secret", AgreementDate = new DateOnly(2027, 1, 2), WeeklyHours = 40m, Canton = "TI" };
        var shown = TimeProfileViews.View(Ada, saved);
        var audit = TimeProfileViews.AuditValues(saved);

        Assert.False(defaults.IsConfigured);
        Assert.Equal("Detailed", defaults.Mode);
        Assert.Equal(45, defaults.LegalMaxWeeklyHours);
        Assert.Equal(42m, defaults.WeeklyHours);
        Assert.True(shown.IsConfigured);
        Assert.True(shown.SalaryThresholdMet);
        Assert.Equal(new DateOnly(2027, 1, 2), shown.AgreementDate);
        Assert.True(audit["salary_threshold_met"] is true);
        Assert.Equal("40.00", audit["weekly_hours"]);
        Assert.Equal("2027-01-02", audit["agreement_date"]);
        Assert.Null(audit["hire_date"]);
        Assert.DoesNotContain(audit.Values, value => Equals(value, "secret"));
    }

    /// <summary>The profile needs the mode and the hours, and the agreement as soon as the recording is not the detailed one.</summary>
    [Fact]
    public void ProfileValidator_RequiresTheAgreement()
    {
        var validator = new SaveTimeProfileCommandValidator();
        var detailed = new SaveTimeProfileCommand
        {
            Mode = new Optional<string?>("Detailed"),
            LegalMaxWeeklyHours = new Optional<int?>(45),
            WeeklyHours = new Optional<decimal?>(42m),
            WorkDaysPerWeek = new Optional<int?>(5),
        };

        Assert.True(validator.Validate(detailed).IsValid);
        Assert.Equal(["mode", "legal_max_weekly_hours", "weekly_hours", "work_days_per_week"], Fields(validator.Validate(new SaveTimeProfileCommand())));

        var simplified = Fields(validator.Validate(detailed with { Mode = new Optional<string?>("Simplified") }));
        Assert.Equal(["agreement_date", "agreement_valid_from", "agreement_basis", "autonomy_percent"], simplified);

        var waived = Fields(validator.Validate(detailed with { Mode = new Optional<string?>("Waived") }));
        Assert.Equal(["agreement_date", "agreement_valid_from", "collective_agreement_reference", "annual_gross_salary"], waived);

        var wrong = validator.Validate(detailed with
        {
            Mode = new Optional<string?>("Waived"),
            AgreementDate = new Optional<DateOnly?>(new DateOnly(2027, 3, 1)),
            AgreementValidFrom = new Optional<DateOnly?>(new DateOnly(2027, 2, 1)),
            AgreementValidTo = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)),
            CollectiveAgreementReference = new Optional<string?>("CCL"),
            AnnualGrossSalary = new Optional<decimal?>(100000.555m),
            LegalMaxWeeklyHours = new Optional<int?>(46),
            WeeklyHours = new Optional<decimal?>(169m),
            WorkDaysPerWeek = new Optional<int?>(8),
            HireDate = new Optional<DateOnly?>(new DateOnly(2027, 1, 5)),
            TerminationDate = new Optional<DateOnly?>(new DateOnly(2027, 1, 4)),
            Canton = new Optional<string?>("XX"),
            Jurisdiction = new Optional<string?>("FR"),
            Reason = new Optional<string?>("x"),
        });
        var fields = Fields(wrong);
        foreach (var field in new[] { "agreement_valid_from", "agreement_valid_to", "annual_gross_salary", "legal_max_weekly_hours", "weekly_hours", "work_days_per_week", "termination_date", "canton", "jurisdiction", "reason" })
        {
            Assert.Contains(field, fields);
        }

        var bounds = Fields(validator.Validate(detailed with
        {
            Mode = new Optional<string?>("Simplified"),
            AgreementDate = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)),
            AgreementValidFrom = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)),
            AgreementBasis = new Optional<string?>("boss"),
            AutonomyPercent = new Optional<int?>(24),
            WeeklyHours = new Optional<decimal?>(40.123m),
        }));
        Assert.Equal(["agreement_basis", "autonomy_percent", "weekly_hours"], bounds);
        Assert.True(validator.Validate(detailed with
        {
            Mode = new Optional<string?>("Simplified"),
            AgreementDate = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)),
            AgreementValidFrom = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)),
            AgreementBasis = new Optional<string?>("collective"),
            AutonomyPercent = new Optional<int?>(25),
            Canton = new Optional<string?>("ti"),
            Jurisdiction = new Optional<string?>("it"),
        }).IsValid);
    }

    /// <summary>A timesheet needs the employee, the day and the regular hours.</summary>
    [Fact]
    public void TimesheetValidator_ChecksTheHours()
    {
        var validator = new SubmitTimesheetCommandValidator();
        var valid = new SubmitTimesheetCommand
        {
            EmployeeId = new Optional<Guid?>(Ada),
            WorkDate = new Optional<DateOnly?>(new DateOnly(2027, 3, 9)),
            RegularHours = new Optional<decimal?>(8m),
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal(["employee_id", "work_date", "regular_hours"], Fields(validator.Validate(new SubmitTimesheetCommand())));
        var invalid = Fields(validator.Validate(valid with
        {
            RegularHours = new Optional<decimal?>(25m),
            OvertimeHours = new Optional<decimal?>(-1m),
            BillableHours = new Optional<decimal?>(30m),
            Description = new Optional<string?>(new string('d', 1001)),
        }));
        Assert.Equal(["regular_hours", "overtime_hours", "billable_hours", "description"], invalid);
    }

    /// <summary>A meal needs its kind, and a booking cannot be in the future.</summary>
    [Fact]
    public void MealValidator_ChecksTheBooking()
    {
        var validator = new BookMealCommandValidator(new FixedClock(Now));
        var valid = new BookMealCommand { MealType = new Optional<string?>("lunch") };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal(["meal_type"], Fields(validator.Validate(new BookMealCommand())));
        var invalid = Fields(validator.Validate(valid with
        {
            MealType = new Optional<string?>(new string('m', 31)),
            OccurredAt = new Optional<string?>("2999-01-01 12:00"),
            Source = new Optional<string?>("pigeon"),
            Note = new Optional<string?>(new string('n', 1001)),
        }));
        Assert.Equal(["meal_type", "occurred_at", "source", "note"], invalid);
    }

    /// <summary>A batch of punches needs a reader and between 1 and 5000 well formed punches.</summary>
    [Fact]
    public void PunchValidator_ChecksTheBatch()
    {
        var validator = new ImportTimePunchesCommandValidator();
        var good = new PunchInput
        {
            ExternalId = new Optional<string?>("p-1"),
            BadgeCode = new Optional<string?>("B-1"),
            OccurredAt = new Optional<string?>("2027-03-09 08:00"),
            PunchType = new Optional<string?>("In"),
        };
        var command = new ImportTimePunchesCommand { ReaderId = new Optional<string?>("door"), Punches = new Optional<IReadOnlyList<PunchInput>?>([good]) };

        Assert.True(validator.Validate(command).IsValid);
        Assert.True(validator.Validate(command with { Source = new Optional<string?>("badge") }).IsValid);
        Assert.Equal(["reader_id", "punches"], Fields(validator.Validate(new ImportTimePunchesCommand())));
        Assert.Equal(["punches"], Fields(validator.Validate(command with { Punches = new Optional<IReadOnlyList<PunchInput>?>([]) })));
        Assert.Equal(["punches"], Fields(validator.Validate(command with { Punches = new Optional<IReadOnlyList<PunchInput>?>(Enumerable.Repeat(good, 5001).ToArray()) })));
        Assert.Contains("source", Fields(validator.Validate(command with { Source = new Optional<string?>("web") })));

        var bad = new PunchInput
        {
            ExternalId = new Optional<string?>(new string('e', 191)),
            MealType = new Optional<string?>(new string('m', 31)),
            OccurredAt = new Optional<string?>("soon"),
            PunchType = new Optional<string?>("Nap"),
        };
        var broken = Fields(validator.Validate(command with { Punches = new Optional<IReadOnlyList<PunchInput>?>([good, new PunchInput(), bad]) }));
        Assert.Contains("punches.1.external_id", broken);
        Assert.Contains("punches.1.badge_code", broken);
        Assert.Contains("punches.1.occurred_at", broken);
        Assert.Contains("punches.1.punch_type", broken);
        Assert.Contains("punches.2.external_id", broken);
        Assert.Contains("punches.2.meal_type", broken);
        Assert.Contains("punches.2.occurred_at", broken);
        Assert.Contains("punches.2.punch_type", broken);
        Assert.DoesNotContain("punches.0.external_id", broken);
    }

    /// <summary>The errors of the module carry their own codes.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("hr_time_agreement_basis_not_allowed", TimeReportErrors.AgreementBasisNotAllowed().Code);
        Assert.Equal("hr_timesheet_not_found", TimeReportErrors.TimesheetNotFound().Code);
        Assert.Equal(["IT", "CH"], TimeJurisdictions.All);
        Assert.Equal(["lul_csv", "seco_csv"], TimeExportFormats.All);
        Assert.Equal("Submitted".ToUpperInvariant(), TimesheetStatuses.Submitted.ToUpperInvariant());
        Assert.Equal(TimeExportFormats.LulCsv, Encoding.UTF8.GetString(Encoding.UTF8.GetBytes(TimeExportFormats.LulCsv)));
    }

    private static string[] Fields(IEnumerable<ValidationFailure> failures) => [.. failures.Select(x => x.PropertyName).Distinct()];

    private static string[] Fields(ValidationResult result) => Fields(result.Errors);

    private static ClockEvent Event(Guid user, string type, DateTime at) => new() { UserId = user, EventType = type, OccurredAt = at };

    private static DailyTimeRecord Day(Guid user, DateOnly date, int minutes, int? breakMinutes = null, int? qualifying = null, string? note = null, string? location = null) => new()
    {
        UserId = user,
        WorkDate = date,
        WorkedMinutes = minutes,
        BreakMinutes = breakMinutes,
        QualifyingBreakMinutes = qualifying,
        Note = note,
        WorkLocation = location,
    };

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
