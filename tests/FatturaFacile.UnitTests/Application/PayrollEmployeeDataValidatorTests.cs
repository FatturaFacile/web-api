// <copyright file="PayrollEmployeeDataValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.PayrollManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators of the absence, child and annual parameter requests of the payroll module and the JSON of the figures.</summary>
public sealed class PayrollEmployeeDataValidatorTests
{
    private static readonly DateTime Today = new(2026, 6, 15, 0, 0, 0, DateTimeKind.Utc);

    /// <summary>An absence needs the employee, a known type and two days in order; the percent is between 1 and 100.</summary>
    [Fact]
    public void Absence_IsValidated()
    {
        var validator = new CreatePayrollAbsenceCommandValidator();
        var valid = new CreatePayrollAbsenceCommand
        {
            EmployeeId = new Optional<Guid?>(Guid.NewGuid()),
            AbsenceType = new Optional<string?>("sickness"),
            StartDate = new Optional<DateOnly?>(new DateOnly(2026, 3, 2)),
            EndDate = new Optional<DateOnly?>(new DateOnly(2026, 3, 2)),
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { Percent = new Optional<decimal?>(1m), Note = new Optional<string?>(new string('n', 255)) }).IsValid);
        Assert.True(validator.Validate(valid with { Percent = new Optional<decimal?>(100m) }).IsValid);
        Assert.Equal(["employee_id", "absence_type", "start_date", "end_date"], validator.Validate(new CreatePayrollAbsenceCommand()).Errors.Select(e => e.PropertyName));
        Assert.Equal("absence_type", Assert.Single(validator.Validate(valid with { AbsenceType = new Optional<string?>("holiday") }).Errors).PropertyName);
        Assert.Equal("end_date", Assert.Single(validator.Validate(valid with { EndDate = new Optional<DateOnly?>(new DateOnly(2026, 3, 1)) }).Errors).PropertyName);
        Assert.Equal("percent", Assert.Single(validator.Validate(valid with { Percent = new Optional<decimal?>(0.99m) }).Errors).PropertyName);
        Assert.Equal("percent", Assert.Single(validator.Validate(valid with { Percent = new Optional<decimal?>(100.01m) }).Errors).PropertyName);
        Assert.Equal("percent", Assert.Single(validator.Validate(valid with { Percent = new Optional<decimal?>(value: null) }).Errors).PropertyName);
        Assert.Equal("note", Assert.Single(validator.Validate(valid with { Note = new Optional<string?>(new string('n', 256)) }).Errors).PropertyName);
        Assert.True(new UpdatePayrollAbsenceCommandValidator().Validate(new UpdatePayrollAbsenceCommand
        {
            Id = Guid.NewGuid(),
            EmployeeId = valid.EmployeeId,
            AbsenceType = valid.AbsenceType,
            StartDate = valid.StartDate,
            EndDate = valid.EndDate,
        }).IsValid);
    }

    /// <summary>The list of the absences accepts the periods of the calendar and rejects the others.</summary>
    [Fact]
    public void AbsenceList_IsValidated()
    {
        var validator = new ListPayrollAbsencesQueryValidator();
        var grid = new GridRequest();

        Assert.True(validator.Validate(new ListPayrollAbsencesQuery(grid, null, null, null)).IsValid);
        Assert.True(validator.Validate(new ListPayrollAbsencesQuery(grid, Guid.NewGuid(), 2000, 1)).IsValid);
        Assert.True(validator.Validate(new ListPayrollAbsencesQuery(grid, null, 2100, 12)).IsValid);
        Assert.Equal("year", Assert.Single(validator.Validate(new ListPayrollAbsencesQuery(grid, null, 1999, null)).Errors).PropertyName);
        Assert.Equal("year", Assert.Single(validator.Validate(new ListPayrollAbsencesQuery(grid, null, 2101, null)).Errors).PropertyName);
        Assert.Equal("month", Assert.Single(validator.Validate(new ListPayrollAbsencesQuery(grid, null, 2026, 0)).Errors).PropertyName);
        Assert.Equal("month", Assert.Single(validator.Validate(new ListPayrollAbsencesQuery(grid, null, 2026, 13)).Errors).PropertyName);
    }

    /// <summary>A child needs the employee, a name and a date of birth that is not later than nine months from now.</summary>
    [Fact]
    public void Child_IsValidated()
    {
        var clock = new Mock<IDateTimeProvider>();
        _ = clock.SetupGet(c => c.UtcNow).Returns(Today);
        var validator = new CreatePayrollChildCommandValidator(clock.Object);
        var valid = new CreatePayrollChildCommand
        {
            EmployeeId = new Optional<Guid?>(Guid.NewGuid()),
            FirstName = new Optional<string?>("Luca"),
            DateOfBirth = new Optional<DateOnly?>(new DateOnly(2015, 5, 5)),
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { DateOfBirth = new Optional<DateOnly?>(new DateOnly(2027, 3, 15)) }).IsValid);
        Assert.True(validator.Validate(valid with { FirstName = new Optional<string?>(new string('f', 100)), LastName = new Optional<string?>(new string('l', 100)), InEducation = new Optional<bool?>(true), AllowanceEligible = new Optional<bool?>(false) }).IsValid);
        Assert.Equal(["employee_id", "first_name", "date_of_birth"], validator.Validate(new CreatePayrollChildCommand()).Errors.Select(e => e.PropertyName));
        Assert.Equal("first_name", Assert.Single(validator.Validate(valid with { FirstName = new Optional<string?>(string.Empty) }).Errors).PropertyName);
        Assert.Equal("first_name", Assert.Single(validator.Validate(valid with { FirstName = new Optional<string?>(new string('f', 101)) }).Errors).PropertyName);
        Assert.Equal("last_name", Assert.Single(validator.Validate(valid with { LastName = new Optional<string?>(new string('l', 101)) }).Errors).PropertyName);
        Assert.Equal("date_of_birth", Assert.Single(validator.Validate(valid with { DateOfBirth = new Optional<DateOnly?>(new DateOnly(2027, 3, 16)) }).Errors).PropertyName);
        Assert.Equal("in_education", Assert.Single(validator.Validate(valid with { InEducation = new Optional<bool?>(value: null) }).Errors).PropertyName);
        Assert.Equal("allowance_eligible", Assert.Single(validator.Validate(valid with { AllowanceEligible = new Optional<bool?>(value: null) }).Errors).PropertyName);
        Assert.True(new UpdatePayrollChildCommandValidator(clock.Object).Validate(new UpdatePayrollChildCommand
        {
            Id = Guid.NewGuid(),
            EmployeeId = valid.EmployeeId,
            FirstName = valid.FirstName,
            DateOfBirth = valid.DateOfBirth,
        }).IsValid);
    }

    /// <summary>The annual parameters need a two letter country, a year in range, named figures and a short reference.</summary>
    [Fact]
    public void AnnualParameters_AreValidated()
    {
        var validator = new SavePayrollAnnualParametersCommandValidator();
        var valid = new SavePayrollAnnualParametersCommand
        {
            Country = "CH",
            Year = 2026,
            Parameters = new Optional<IReadOnlyDictionary<string, decimal>?>(new Dictionary<string, decimal> { ["avs_rate"] = 5.3m }),
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { Country = "it", Year = 2000, LegalReference = new Optional<string?>(new string('r', 255)) }).IsValid);
        Assert.Equal("country", Assert.Single(validator.Validate(valid with { Country = "CHE" }).Errors).PropertyName);
        Assert.Equal("country", Assert.Single(validator.Validate(valid with { Country = "1A" }).Errors).PropertyName);
        Assert.Equal("year", Assert.Single(validator.Validate(valid with { Year = 1999 }).Errors).PropertyName);
        Assert.Equal("year", Assert.Single(validator.Validate(valid with { Year = 2101 }).Errors).PropertyName);
        Assert.Equal("parameters", Assert.Single(validator.Validate(valid with { Parameters = default }).Errors).PropertyName);
        Assert.Equal("parameters", Assert.Single(validator.Validate(valid with { Parameters = new Optional<IReadOnlyDictionary<string, decimal>?>(new Dictionary<string, decimal>()) }).Errors).PropertyName);
        Assert.Equal("parameters", Assert.Single(validator.Validate(valid with { Parameters = new Optional<IReadOnlyDictionary<string, decimal>?>(new Dictionary<string, decimal> { [" "] = 1m }) }).Errors).PropertyName);
        Assert.Equal("parameters", Assert.Single(validator.Validate(valid with { Parameters = new Optional<IReadOnlyDictionary<string, decimal>?>(new Dictionary<string, decimal> { [new string('p', 101)] = 1m }) }).Errors).PropertyName);
        Assert.Equal("legal_reference", Assert.Single(validator.Validate(valid with { LegalReference = new Optional<string?>(new string('r', 256)) }).Errors).PropertyName);
    }

    /// <summary>The figures are written ordered by name and read back; a blank or damaged text gives no figures.</summary>
    [Fact]
    public void AnnualParameterJson_RoundTrips()
    {
        var text = PayrollAnnualParameterJson.Write(new Dictionary<string, decimal> { ["b"] = 2.5m, ["a"] = 1m });

        Assert.Equal(/*lang=json,strict*/ "{\"a\":1,\"b\":2.5}", text);
        Assert.Equal(2.5m, PayrollAnnualParameterJson.Read(text)["b"]);
        Assert.Empty(PayrollAnnualParameterJson.Read(null));
        Assert.Empty(PayrollAnnualParameterJson.Read("  "));
        Assert.Empty(PayrollAnnualParameterJson.Read("{not json"));
        Assert.Empty(PayrollAnnualParameterJson.Read("null"));
    }

    /// <summary>The teleworking requests are validated.</summary>
    [Fact]
    public void Telework_IsValidated()
    {
        var logs = new SaveTeleworkLogsCommandValidator();
        var day = new FrontierWorkLogInput { WorkDate = new Optional<DateOnly?>(new DateOnly(2026, 3, 2)), Location = new Optional<string?>("swiss_office") };
        var command = new SaveTeleworkLogsCommand { Year = new Optional<int?>(2026), Logs = new Optional<IReadOnlyList<FrontierWorkLogInput>?>([day]) };

        Assert.True(logs.Validate(command).IsValid);
        Assert.True(logs.Validate(command with { Logs = new Optional<IReadOnlyList<FrontierWorkLogInput>?>([day with { DayFraction = new Optional<decimal?>(0.25m), Note = new Optional<string?>(new string('n', 255)) }]) }).IsValid);
        Assert.Equal(["year", "logs"], logs.Validate(new SaveTeleworkLogsCommand()).Errors.Select(e => e.PropertyName));
        Assert.True(logs.Validate(command with { Year = new Optional<int?>(2026) }).IsValid);
        Assert.Equal("year", Assert.Single(logs.Validate(command with { Year = new Optional<int?>(2023) }).Errors, e => string.Equals(e.PropertyName, "year", StringComparison.Ordinal)).PropertyName);
        Assert.Equal("logs", Assert.Single(logs.Validate(command with { Logs = new Optional<IReadOnlyList<FrontierWorkLogInput>?>([]) }).Errors).PropertyName);
        Assert.Equal("logs", Assert.Single(logs.Validate(command with { Logs = new Optional<IReadOnlyList<FrontierWorkLogInput>?>(value: null) }).Errors).PropertyName);
        Assert.Equal("logs.1.work_date", Assert.Single(logs.Validate(command with { Logs = new Optional<IReadOnlyList<FrontierWorkLogInput>?>([day, day]) }).Errors).PropertyName);
        Assert.Equal("logs.0.location", Assert.Single(logs.Validate(command with { Logs = new Optional<IReadOnlyList<FrontierWorkLogInput>?>([day with { Location = new Optional<string?>("moon") }]) }).Errors).PropertyName);
        Assert.Equal("logs.0.day_fraction", Assert.Single(logs.Validate(command with { Logs = new Optional<IReadOnlyList<FrontierWorkLogInput>?>([day with { DayFraction = new Optional<decimal?>(1.01m) }]) }).Errors).PropertyName);
        Assert.Equal("logs.0.note", Assert.Single(logs.Validate(command with { Logs = new Optional<IReadOnlyList<FrontierWorkLogInput>?>([day with { Note = new Optional<string?>(new string('n', 256)) }]) }).Errors).PropertyName);
        Assert.Equal("logs", Assert.Single(logs.Validate(command with { Logs = new Optional<IReadOnlyList<FrontierWorkLogInput>?>([.. Enumerable.Repeat(day, 367)]) }).Errors, e => string.Equals(e.PropertyName, "logs", StringComparison.Ordinal)).PropertyName);

        var notice = new SendTeleworkNoticeCommandValidator();
        Assert.True(notice.Validate(new SendTeleworkNoticeCommand { Year = new Optional<int?>(2026), Message = new Optional<string?>(new string('m', 500)) }).IsValid);
        Assert.Equal("year", Assert.Single(notice.Validate(new SendTeleworkNoticeCommand()).Errors).PropertyName);
        Assert.Equal("year", Assert.Single(notice.Validate(new SendTeleworkNoticeCommand { Year = new Optional<int?>(2101) }).Errors).PropertyName);
        Assert.Equal("message", Assert.Single(notice.Validate(new SendTeleworkNoticeCommand { Year = new Optional<int?>(2026), Message = new Optional<string?>(new string('m', 501)) }).Errors).PropertyName);

        var check = new ValidateTeleworkRequestQueryValidator();
        var request = new ValidateTeleworkRequestQuery { StartDate = new Optional<DateOnly?>(new DateOnly(2026, 3, 2)), EndDate = new Optional<DateOnly?>(new DateOnly(2026, 3, 6)) };
        Assert.True(check.Validate(request).IsValid);
        Assert.True(check.Validate(request with { IncludeWeekends = new Optional<bool?>(true) }).IsValid);
        Assert.Equal(["start_date", "end_date"], check.Validate(new ValidateTeleworkRequestQuery()).Errors.Select(e => e.PropertyName));
        Assert.Equal("start_date", Assert.Single(check.Validate(request with { StartDate = new Optional<DateOnly?>(new DateOnly(2023, 12, 31)), EndDate = new Optional<DateOnly?>(new DateOnly(2023, 12, 31)) }).Errors).PropertyName);
        Assert.Equal("end_date", Assert.Single(check.Validate(request with { EndDate = new Optional<DateOnly?>(new DateOnly(2026, 3, 1)) }).Errors).PropertyName);
        Assert.Equal("end_date", Assert.Single(check.Validate(request with { EndDate = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)) }).Errors).PropertyName);
        Assert.Equal("include_weekends", Assert.Single(check.Validate(request with { IncludeWeekends = new Optional<bool?>(value: null) }).Errors).PropertyName);
        Assert.Equal("end_date", Assert.Single(check.Validate(new ValidateTeleworkRequestQuery { StartDate = request.StartDate }).Errors).PropertyName);

        Assert.True(new GetTeleworkLogsQueryValidator().Validate(new GetTeleworkLogsQuery(Guid.NewGuid(), new FrontierFilter(2026, null, null))).IsValid);
        Assert.True(new ImportTeleworkAttendanceCommandValidator().Validate(new ImportTeleworkAttendanceCommand(Guid.NewGuid(), new FrontierFilter(2026, null, null))).IsValid);
        Assert.False(new GetArt165StatementPdfQueryValidator().Validate(new GetArt165StatementPdfQuery(Guid.NewGuid(), new FrontierStatementOptions(1999, null, null))).IsValid);
    }
}
