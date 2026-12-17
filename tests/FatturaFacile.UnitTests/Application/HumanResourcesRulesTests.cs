// <copyright file="HumanResourcesRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Employees;
using FatturaFacile.Application.HumanResources.Organization;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The pure rules of the human resources commands.</summary>
public sealed class HumanResourcesRulesTests
{
    /// <summary>A hiring without values names every required field.</summary>
    [Fact]
    public void Hiring_WithoutValues_NamesTheRequiredFields()
    {
        var failures = new List<ValidationFailure>();

        EmployeeValidation.Check(failures, new HireEmployeeCommand());

        Assert.Equal(["base_annual_salary", "first_name", "last_name", "work_email"], failures.Select(x => x.PropertyName).Order(StringComparer.Ordinal));
    }

    /// <summary>A position needs a code and a title only when it is new.</summary>
    [Fact]
    public void Position_RequiresCodeAndTitle_OnlyWhenNew()
    {
        var creating = new List<ValidationFailure>();
        var changing = new List<ValidationFailure>();

        OrganizationRules.Check(creating, new CreatePositionCommand(), creating: true);
        OrganizationRules.Check(changing, new UpdatePositionCommand(), creating: false);

        Assert.Equal(["code", "title"], creating.Select(x => x.PropertyName).Order(StringComparer.Ordinal));
        Assert.Empty(changing);
    }

    /// <summary>The period of a forecast is a month.</summary>
    /// <param name="period">The sent period.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData(null, true)]
    [InlineData("2026-01", true)]
    [InlineData("2026-12", true)]
    [InlineData("2026-00", false)]
    [InlineData("2026-1", false)]
    public void ForecastPeriod_IsAMonth(string? period, bool valid) =>
        Assert.Equal(valid, new ForecastPayrollQueryValidator().Validate(new ForecastPayrollQuery(period)).IsValid);
}
