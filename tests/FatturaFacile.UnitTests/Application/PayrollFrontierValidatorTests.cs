// <copyright file="PayrollFrontierValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.PayrollManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators of the frontier requests of the payroll module.</summary>
public sealed class PayrollFrontierValidatorTests
{
    /// <summary>The year must be inside the years of the agreement, the regime must be known and the search is limited in length.</summary>
    [Fact]
    public void Filter_IsValidated()
    {
        var validator = new GetFrontierProfileQueryValidator();
        var employee = Guid.NewGuid();

        Assert.True(validator.Validate(new GetFrontierProfileQuery(employee, new FrontierFilter(null, null, null))).IsValid);
        Assert.True(validator.Validate(new GetFrontierProfileQuery(employee, new FrontierFilter(2024, "all", new string('s', 120)))).IsValid);
        Assert.True(validator.Validate(new GetFrontierProfileQuery(employee, new FrontierFilter(2100, "new", null))).IsValid);
        Assert.Equal("year", Assert.Single(validator.Validate(new GetFrontierProfileQuery(employee, new FrontierFilter(2023, null, null))).Errors).PropertyName);
        Assert.Equal("year", Assert.Single(validator.Validate(new GetFrontierProfileQuery(employee, new FrontierFilter(2101, null, null))).Errors).PropertyName);
        Assert.Equal("regime", Assert.Single(validator.Validate(new GetFrontierProfileQuery(employee, new FrontierFilter(null, "bogus", null))).Errors).PropertyName);
        Assert.Equal("search", Assert.Single(validator.Validate(new GetFrontierProfileQuery(employee, new FrontierFilter(null, null, new string('s', 121)))).Errors).PropertyName);
    }

    /// <summary>The exchange rate must be positive with six decimals and the other income must not be negative with two decimals.</summary>
    [Fact]
    public void StatementOptions_AreValidated()
    {
        var validator = new GetArt165StatementQueryValidator();
        var employee = Guid.NewGuid();

        Assert.True(validator.Validate(new GetArt165StatementQuery(employee, new FrontierStatementOptions(null, null, null))).IsValid);
        Assert.True(validator.Validate(new GetArt165StatementQuery(employee, new FrontierStatementOptions(2026, 1.123456m, 100.5m))).IsValid);
        Assert.Equal("year", Assert.Single(validator.Validate(new GetArt165StatementQuery(employee, new FrontierStatementOptions(1999, null, null))).Errors).PropertyName);
        Assert.Equal("exchange_rate", Assert.Single(validator.Validate(new GetArt165StatementQuery(employee, new FrontierStatementOptions(null, 0m, null))).Errors).PropertyName);
        Assert.Equal("exchange_rate", Assert.Single(validator.Validate(new GetArt165StatementQuery(employee, new FrontierStatementOptions(null, 1.1234567m, null))).Errors).PropertyName);
        Assert.Equal("other_income_eur", Assert.Single(validator.Validate(new GetArt165StatementQuery(employee, new FrontierStatementOptions(null, null, -1m))).Errors).PropertyName);
        Assert.Equal("other_income_eur", Assert.Single(validator.Validate(new GetArt165StatementQuery(employee, new FrontierStatementOptions(null, null, 1.234m))).Errors).PropertyName);
    }

    /// <summary>The simulation needs the year and the four figures.</summary>
    [Fact]
    public void Simulation_NeedsTheFigures()
    {
        var validator = new SimulateArt165QueryValidator();

        Assert.True(validator.Validate(new SimulateArt165Query(2026, 50000m, 3000m, 4000m, 1.05m, null)).IsValid);
        Assert.Equal(
            ["year", "gross_income_chf", "social_contributions_chf", "swiss_tax_paid_chf", "exchange_rate"],
            validator.Validate(new SimulateArt165Query(null, null, null, null, null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(
            ["year", "gross_income_chf", "social_contributions_chf", "swiss_tax_paid_chf", "other_income_eur", "exchange_rate"],
            validator.Validate(new SimulateArt165Query(2023, -1m, 1.234m, -0.01m, 0m, 2.345m)).Errors.Select(e => e.PropertyName));
        Assert.Equal("exchange_rate", Assert.Single(validator.Validate(new SimulateArt165Query(2101, 1m, 1m, 1m, 1.1234567m, null)).Errors, e => string.Equals(e.PropertyName, "exchange_rate", StringComparison.Ordinal)).PropertyName);
    }

    /// <summary>The profile fields are checked when they are sent and ignored when they are not.</summary>
    [Fact]
    public void Profile_IsValidated()
    {
        var validator = new SaveFrontierProfileCommandValidator();

        Assert.True(validator.Validate(new SaveFrontierProfileCommand { EmployeeId = Guid.NewGuid() }).IsValid);
        Assert.True(validator.Validate(new SaveFrontierProfileCommand
        {
            Year = new Optional<int?>(2026),
            Regime = new Optional<string?>(null),
            ResidenceMunicipalityIstat = new Optional<string?>("013075"),
            WorkCanton = new Optional<string?>("TI"),
            SwissPermitType = new Optional<string?>("G"),
            ReturnsDaily = new Optional<bool?>(false),
        }).IsValid);

        var invalid = validator.Validate(new SaveFrontierProfileCommand
        {
            Year = new Optional<int?>(1999),
            Regime = new Optional<string?>("bogus"),
            EmploymentInterrupted = new Optional<bool?>(null),
            ReturnsDaily = new Optional<bool?>(null),
            Apply80PercentBasis = new Optional<bool?>(null),
            ResidenceMunicipalityIstat = new Optional<string?>("12"),
            WorkCanton = new Optional<string?>("T1"),
            SwissPermitType = new Optional<string?>(new string('p', 11)),
        });
        Assert.Equal(
            ["year", "regime", "employment_interrupted", "returns_daily", "apply_80_percent_basis", "residence_municipality_istat", "work_canton", "swiss_permit_type"],
            invalid.Errors.Select(e => e.PropertyName));

        Assert.Equal("year", Assert.Single(validator.Validate(new SaveFrontierProfileCommand { Year = new Optional<int?>(null) }).Errors).PropertyName);
        Assert.Equal("work_canton", Assert.Single(validator.Validate(new SaveFrontierProfileCommand { WorkCanton = new Optional<string?>("TIX") }).Errors).PropertyName);
    }

    /// <summary>A municipality needs a code of six digits and a name.</summary>
    [Fact]
    public void Municipality_IsValidated()
    {
        var validator = new SaveFrontierMunicipalityCommandValidator();

        Assert.True(validator.Validate(new SaveFrontierMunicipalityCommand { IstatCode = "012001", Name = "Comune" }).IsValid);
        Assert.True(validator.Validate(new SaveFrontierMunicipalityCommand
        {
            IstatCode = "012001",
            Name = "Comune",
            Province = new Optional<string?>("VA"),
            DistanceKm = new Optional<decimal?>(999m),
            InBorderZone = new Optional<bool?>(false),
        }).IsValid);
        Assert.Equal(["istat_code", "name"], validator.Validate(new SaveFrontierMunicipalityCommand()).Errors.Select(e => e.PropertyName));
        Assert.Equal(
            ["istat_code", "name", "province", "distance_km", "in_border_zone"],
            validator.Validate(new SaveFrontierMunicipalityCommand
            {
                IstatCode = "12",
                Name = new string('n', 121),
                Province = new Optional<string?>("V1"),
                DistanceKm = new Optional<decimal?>(1000m),
                InBorderZone = new Optional<bool?>(null),
            }).Errors.Select(e => e.PropertyName));
        Assert.Equal("province", Assert.Single(validator.Validate(new SaveFrontierMunicipalityCommand { IstatCode = "012001", Name = "C", Province = new Optional<string?>("VAR") }).Errors).PropertyName);
        Assert.Equal("distance_km", Assert.Single(validator.Validate(new SaveFrontierMunicipalityCommand { IstatCode = "012001", Name = "C", DistanceKm = new Optional<decimal?>(-1m) }).Errors).PropertyName);
    }
}
