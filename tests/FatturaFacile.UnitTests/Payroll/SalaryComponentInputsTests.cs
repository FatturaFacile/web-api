// <copyright file="SalaryComponentInputsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payroll.Employees;
using FatturaFacile.Domain.Entities;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.UnitTests.Payroll;

/// <summary>The payroll inputs derived from the salary components of the contract.</summary>
public sealed class SalaryComponentInputsTests
{
    [Fact]
    public void ForMonth_PaysMonthlyInFullAndAnnualInTwelfths()
    {
        var employee = Employee(
            Component("2000", 300m, "monthly"),
            Component("3000", 1200m, "annual"),
            Component("4000", 0m, "monthly"));

        var inputs = SalaryComponentInputs.ForMonth(employee, 2026, 3, []);

        Assert.Equal([("2000", 300m), ("3000", 100m)], inputs.Select(i => (i.WageTypeCode, i.Amount)));
        Assert.All(inputs, i => Assert.Equal((employee.Id, 2026, 3, "note"), (i.EmployeeId, i.Year, i.Month, i.Note)));
    }

    [Fact]
    public void ForMonth_ProratesPartialMonthsAndSkipsOutsideAndEnteredCodes()
    {
        var half = Component("2000", 300m, "monthly");
        half.ValidFrom = new DateOnly(2026, 4, 16);
        var over = Component("2100", 300m, "monthly");
        over.ValidTo = new DateOnly(2026, 3, 31);
        var employee = Employee(half, over, Component("2200", 50m, "monthly"));

        var inputs = SalaryComponentInputs.ForMonth(employee, 2026, 4, [new PayrollInput { WageTypeCode = "2200" }]);

        Assert.Equal(("2000", 150m), (Assert.Single(inputs).WageTypeCode, inputs[0].Amount));
    }

    [Fact]
    public void ForMonth_ProratesTheExitMonth()
    {
        var employee = Employee(Component("2000", 310m, "monthly"));
        employee.TerminationDate = new DateTime(2026, 3, 10);

        Assert.Equal(100m, Assert.Single(SalaryComponentInputs.ForMonth(employee, 2026, 3, [])).Amount);
    }

    [Fact]
    public void AnnualAmount_CountsOnlyTheValidComponents()
    {
        var ended = Component("9000", 500m, "monthly");
        ended.ValidTo = new DateOnly(2025, 1, 1);
        var employee = Employee(Component("2000", 100m, "monthly"), Component("3000", 50m, "annual"), ended);

        Assert.Equal(1250m, SalaryComponentInputs.AnnualAmount(employee, new DateTime(2026, 3, 1)));
    }

    private static ContractSalaryComponent Component(string code, decimal amount, string frequency) => new()
    {
        WageTypeCode = code,
        Amount = amount,
        Frequency = frequency,
        Description = "note",
        ValidFrom = new DateOnly(2020, 1, 1),
    };

    private static PayrollEmployee Employee(params ContractSalaryComponent[] components) => new()
    {
        HireDate = new DateTime(2020, 1, 1),
        SalaryComponents = components,
    };
}
