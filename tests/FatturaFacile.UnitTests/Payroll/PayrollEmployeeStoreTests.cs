// <copyright file="PayrollEmployeeStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Constants;
using FatturaFacile.Application.Payroll.Employees;
using FatturaFacile.Domain.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Payroll;

/// <summary>The payroll view of the employees over the consolidated records.</summary>
public sealed class PayrollEmployeeStoreTests
{
    private readonly FakeRepository<Employee> _employees = new();
    private readonly FakeRepository<PayrollEmployeeProfile> _profiles = new();
    private readonly FakeRepository<EmploymentContract> _contracts = new();
    private readonly FakeRepository<ContractSalaryComponent> _components = new();
    private readonly FakeRepository<PayrollAbsence> _absences = new();
    private readonly FakeRepository<PayrollEmployeeChild> _children = new();
    private readonly Guid _tenant = Guid.NewGuid();

    [Fact]
    public async Task Save_CreatesEmployeeProfileAndContractAndReadsThemBack()
    {
        var store = Store();
        var record = Record();

        var id = await store.SaveAsync(record);
        var read = await store.GetAsync(id);

        Assert.NotNull(read);
        Assert.NotEqual(record.Id, id);
        Assert.Single(_profiles.Rows);
        Assert.Equal(_tenant, Assert.Single(_contracts.Rows).TenantId);
        Assert.Equivalent(
            new { record.EmployeeNumber, record.FirstName, record.LastName, record.Email, record.Phone, record.SocialSecurityNumber, record.Iban },
            read);
        Assert.Equivalent(
            new { record.DepartmentName, record.JobTitle, record.BaseAnnualSalary, record.SalaryInstallmentsPerYear, record.DateOfBirth, record.WeeklyHours },
            read);
        Assert.Equivalent(
            new { record.TimeRecordingMode, record.LegalMaxWeeklyHours, record.WorkDaysPerWeek, record.TimeRecordingAgreementDate, record.WorkScheduleCode },
            read);
        Assert.Equivalent(
            new { record.IsFixedTermContract, record.TerminationDate, record.WithholdingTaxCode, record.HourlyWage, record.Gender, record.Nationality },
            read);
    }

    [Fact]
    public async Task Save_UpdatesTheStoredRecordsWithoutDuplicatingThem()
    {
        var store = Store();
        var id = await store.SaveAsync(Record());
        var changed = await store.GetAsync(id);
        changed!.BaseAnnualSalary = 99_000m;
        changed.IsFixedTermContract = false;

        Assert.Equal(id, await store.SaveAsync(changed));

        Assert.Single(_employees.Rows);
        Assert.Single(_profiles.Rows);
        var contract = Assert.Single(_contracts.Rows);
        Assert.Equal(("permanent", 99_000m), (contract.ContractType, contract.BaseAnnualSalary));
    }

    [Fact]
    public async Task List_ComposesTheContractInForceWithItsComponents()
    {
        var store = Store();
        var id = await store.SaveAsync(Record());
        var contract = _contracts.Rows[0];
        _components.Rows.Add(new ContractSalaryComponent { ContractId = contract.Id, WageTypeCode = "2000", Amount = 100m });
        _contracts.Rows.Add(new EmploymentContract { EmployeeId = id, IsActive = false, StartDate = new DateOnly(2030, 1, 1), BaseAnnualSalary = 1m });
        _employees.Rows.Add(new Employee { FirstName = "No", LastName = "Profile", BaseAnnualSalary = 10m, SwissAhvNumber = "756" });

        var list = await store.ListAsync();

        var saved = list.Single(e => e.Id == id);
        Assert.Equal(65_000m, saved.BaseAnnualSalary);
        Assert.Equal("2000", Assert.Single(saved.SalaryComponents).WageTypeCode);
        var bare = list.Single(e => e.Id != id);
        Assert.Equal((10m, "756", 42m, 12), (bare.BaseAnnualSalary, bare.SocialSecurityNumber, bare.WeeklyHours, bare.SalaryInstallmentsPerYear));
    }

    [Fact]
    public async Task GetAndDelete_HandleMissingAndExistingEmployees()
    {
        var store = Store();

        Assert.Null(await store.GetAsync(Guid.NewGuid()));
        Assert.False(await store.DeleteAsync(Guid.NewGuid()));

        var id = await store.SaveAsync(Record());

        Assert.True(await store.DeleteAsync(id));
        Assert.Empty(_employees.Rows);
    }

    [Fact]
    public async Task Absences_AreStoredWithTheServerCodes()
    {
        var store = Store();
        var record = new PayrollAbsenceRecord
        {
            EmployeeId = Guid.NewGuid(),
            AbsenceType = AbsenceType.Unpaid,
            StartDate = new DateTime(2026, 3, 1),
            EndDate = new DateTime(2026, 3, 2),
            Percent = 50m,
            Note = "n",
        };

        var id = await store.SaveAbsenceAsync(record);

        Assert.Equal(PayrollAbsenceTypes.UnpaidLeave, _absences.Rows[0].AbsenceType);
        record.Id = id;
        record.Percent = 100m;
        Assert.Equal(id, await store.SaveAbsenceAsync(record));
        var read = Assert.Single(await store.ListAbsencesAsync());
        Assert.Equal((AbsenceType.Unpaid, 100m, record.StartDate, record.EndDate, "n"), (read.AbsenceType, read.Percent, read.StartDate, read.EndDate, read.Note));
        Assert.True(await store.DeleteAbsenceAsync(id));
        Assert.False(await store.DeleteAbsenceAsync(id));
    }

    [Fact]
    public async Task Children_AreStoredAndRead()
    {
        var store = Store();
        var record = new PayrollChildRecord
        {
            EmployeeId = Guid.NewGuid(),
            FirstName = "Ada",
            LastName = "Meier",
            DateOfBirth = new DateTime(2015, 4, 1),
            InEducation = true,
            EducationEndDate = new DateTime(2035, 1, 1),
        };

        var id = await store.SaveChildAsync(record);
        var read = Assert.Single(await store.ListChildrenAsync());

        Assert.Equivalent(new { record.FirstName, record.LastName, record.DateOfBirth, record.EducationEndDate, record.InEducation }, read);
        Assert.True(await store.DeleteChildAsync(id));
        Assert.False(await store.DeleteChildAsync(id));
    }

    [Theory]
    [InlineData(AbsenceType.Sickness, "sickness")]
    [InlineData(AbsenceType.Military, "military_service")]
    [InlineData(AbsenceType.Vacation, "vacation")]
    [InlineData(AbsenceType.Other, "other")]
    [InlineData("Custom", "Custom")]
    public void AbsenceCodes_RoundTrip(string legacy, string stored)
    {
        Assert.Equal(stored, PayrollAbsenceCodes.ToStored(legacy));
        Assert.Equal(legacy, PayrollAbsenceCodes.FromStored(stored));
    }

    private static PayrollEmployee Record() => new()
    {
        EmployeeNumber = "E-1",
        FirstName = "Urs",
        LastName = "Meier",
        Email = "u@example.ch",
        Phone = "+41",
        SocialSecurityNumber = "756.1234.5678.90",
        Iban = "CH93",
        DepartmentName = "IT",
        JobTitle = "Engineer",
        BaseAnnualSalary = 65_000m,
        SalaryInstallmentsPerYear = 13,
        DateOfBirth = new DateTime(1980, 3, 15),
        WeeklyHours = 40m,
        TimeRecordingMode = "Simplified",
        LegalMaxWeeklyHours = 50m,
        WorkDaysPerWeek = 4,
        TimeRecordingAgreementDate = new DateTime(2024, 1, 1),
        WorkScheduleCode = "X",
        IsFixedTermContract = true,
        HireDate = new DateTime(2020, 1, 1),
        TerminationDate = new DateTime(2027, 1, 1),
        IsWithholdingTaxSubject = true,
        WithholdingTaxCode = "A0N",
        HourlyWage = 30m,
        Gender = "M",
        Nationality = "CH",
    };

    private PayrollEmployeeStore Store()
    {
        var tenant = new Mock<ICurrentTenantService>();
        _ = tenant.Setup(t => t.TenantId).Returns(_tenant);
        return new PayrollEmployeeStore(_employees, _profiles, _contracts, _components, _absences, _children, new Mock<IUnitOfWork>().Object, tenant.Object);
    }
}
