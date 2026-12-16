// <copyright file="FxPoolingValidationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Pooling;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.FxHedging;

/// <summary>The field rules of the cash pool operations: participants, tree, scalar statement, sweeps and liquidations.</summary>
public sealed class FxPoolingValidationTests
{
    private static readonly Guid Pool = Guid.NewGuid();

    [Fact]
    public void NewParticipant_IsAccepted_WithTheSubsidiaryAndItsAccount_OrEveryField()
    {
        var validator = new AddParticipantCommandValidator();

        Assert.True(validator.Validate(New()).IsValid);
        Assert.True(validator.Validate(New() with
        {
            IntercompanyCurrentAccountId = new Optional<Guid?>(Guid.NewGuid()),
            Jurisdiction = new Optional<string?>("ch"),
            TargetFloor = new Optional<decimal?>(-10m),
            TargetCeiling = new Optional<decimal?>(1_000m),
            IsActive = new Optional<bool?>(false),
        }).IsValid);
        Assert.True(validator.Validate(New() with { Jurisdiction = new Optional<string?>(null), TargetFloor = new Optional<decimal?>(null) }).IsValid);
    }

    [Fact]
    public void NewParticipant_IsRefused_WithoutTheSubsidiary_OrWithAWrongJurisdiction()
    {
        var validator = new AddParticipantCommandValidator();

        var empty = validator.Validate(new AddParticipantCommand { PoolId = Pool });
        var short2 = validator.Validate(New() with { Jurisdiction = new Optional<string?>("C") });
        var digits = validator.Validate(New() with { Jurisdiction = new Optional<string?>("C1") });
        var long3 = validator.Validate(New() with { Jurisdiction = new Optional<string?>("CHE") });

        Assert.Equal(["subsidiary_bank_account_id", "subsidiary_company_id"], Fields(empty));
        Assert.Equal(["jurisdiction"], Fields(short2));
        Assert.Equal("The jurisdiction field must be 2 characters.", short2.Errors[0].ErrorMessage);
        Assert.Equal("The jurisdiction field must only contain letters.", digits.Errors[0].ErrorMessage);
        Assert.Equal(["jurisdiction"], Fields(long3));
    }

    [Fact]
    public void ParticipantChange_IsAccepted_WhenItSendsNothing_OrTheEditableFields()
    {
        var validator = new UpdateParticipantCommandValidator();

        Assert.True(validator.Validate(new UpdateParticipantCommand { PoolId = Pool, ParticipantId = Guid.NewGuid() }).IsValid);
        Assert.True(validator.Validate(new UpdateParticipantCommand
        {
            PoolId = Pool,
            ParticipantId = Guid.NewGuid(),
            IntercompanyCurrentAccountId = new Optional<Guid?>(null),
            Jurisdiction = new Optional<string?>("IT"),
            TargetFloor = new Optional<decimal?>(0m),
            TargetCeiling = new Optional<decimal?>(10m),
            IsActive = new Optional<bool?>(true),
        }).IsValid);
    }

    [Fact]
    public void ParticipantChange_IsRefused_WhenItSendsTheSubsidiaryOrAWrongJurisdiction()
    {
        var validator = new UpdateParticipantCommandValidator();

        var prohibited = validator.Validate(new UpdateParticipantCommand
        {
            SubsidiaryCompanyId = new Optional<Guid?>(Guid.NewGuid()),
            SubsidiaryBankAccountId = new Optional<Guid?>(null),
        });
        var wrong = validator.Validate(new UpdateParticipantCommand { Jurisdiction = new Optional<string?>("1") });

        Assert.Equal(["subsidiary_bank_account_id", "subsidiary_company_id"], Fields(prohibited));
        Assert.Equal("The subsidiary company id field is prohibited.", prohibited.Errors.Single(e => string.Equals(e.PropertyName, "subsidiary_company_id", StringComparison.Ordinal)).ErrorMessage);
        Assert.Equal(["jurisdiction"], Fields(wrong));
    }

    [Fact]
    public void Liquidation_IsAccepted_ForAYearAndAQuarter()
    {
        var validator = new RunLiquidationCommandValidator();

        Assert.True(validator.Validate(Liquidation(2030, 2)).IsValid);
        Assert.True(validator.Validate(Liquidation(2000, 1) with { Simulate = new Optional<bool?>(true), BlockOnBreach = new Optional<bool?>(false) }).IsValid);
        Assert.True(validator.Validate(Liquidation(2100, 4)).IsValid);
    }

    [Fact]
    public void Liquidation_IsRefused_WithoutAYearAndAQuarter_OrOutsideTheirRange()
    {
        var validator = new RunLiquidationCommandValidator();

        Assert.Equal(["quarter", "year"], Fields(validator.Validate(new RunLiquidationCommand { PoolId = Pool })));
        Assert.Equal(["year"], Fields(validator.Validate(Liquidation(1999, 1))));
        Assert.Equal(["year"], Fields(validator.Validate(Liquidation(2101, 1))));
        Assert.Equal(["quarter"], Fields(validator.Validate(Liquidation(2030, 0))));
        Assert.Equal(["quarter"], Fields(validator.Validate(Liquidation(2030, 5))));
    }

    [Fact]
    public void Sweep_NeedsNoField()
    {
        var validator = new RunSweepCommandValidator();

        Assert.True(validator.Validate(new RunSweepCommand { PoolId = Pool }).IsValid);
        Assert.True(validator.Validate(new RunSweepCommand { PoolId = Pool, SweepDate = new Optional<DateOnly?>(new DateOnly(2030, 1, 2)), Simulate = new Optional<bool?>(true) }).IsValid);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("2030-01-31", true)]
    [InlineData("31/01/2030x", false)]
    public void Tree_NeedsAValidDay_WhenOneIsSent(string? asOf, bool valid) =>
        Assert.Equal(valid, new GetCashPoolTreeQueryValidator().Validate(new GetCashPoolTreeQuery(Pool, asOf)).IsValid);

    [Theory]
    [InlineData(null, true)]
    [InlineData("2030-01-31", true)]
    [InlineData("later", false)]
    public void SweepJournal_NeedsAValidDay_WhenOneIsSent(string? date, bool valid) =>
        Assert.Equal(valid, new ListSweepsQueryValidator().Validate(new ListSweepsQuery(Pool, date, new GridRequest(page: 1, perPage: 10))).IsValid);

    [Fact]
    public void ScalarStatement_IsAccepted_ForAPeriod_WithOrWithoutAParticipant()
    {
        var validator = new GetScalarStatementQueryValidator();

        Assert.True(validator.Validate(Statement("2030-01-01", "2030-01-31")).IsValid);
        Assert.True(validator.Validate(Statement("2030-01-01", "2030-01-01")).IsValid);
        Assert.True(validator.Validate(Statement("2030-01-01", "2030-03-31") with { ParticipantId = Guid.NewGuid().ToString() }).IsValid);
        Assert.True(validator.Validate(Statement("2030-01-01", "2030-03-31") with { ParticipantId = " " }).IsValid);
    }

    [Fact]
    public void ScalarStatement_IsRefused_WithoutAPeriod_OrWithAWrongOne()
    {
        var validator = new GetScalarStatementQueryValidator();

        var empty = validator.Validate(new GetScalarStatementQuery { PoolId = Pool });
        var invalid = validator.Validate(Statement("soon", "never"));
        var reversed = validator.Validate(Statement("2030-02-01", "2030-01-31"));
        var participant = validator.Validate(Statement("2030-01-01", "2030-01-31") with { ParticipantId = "nobody" });

        Assert.Equal(["from", "to"], Fields(empty));
        Assert.Equal("The from field is required.", empty.Errors[0].ErrorMessage);
        Assert.Equal("The to field must be a valid date.", invalid.Errors[1].ErrorMessage);
        Assert.Equal(["from", "to"], Fields(invalid));
        Assert.Equal("The to field must be a date after or equal to from.", reversed.Errors.Single().ErrorMessage);
        Assert.Equal(["participant_id"], Fields(participant));
    }

    private static string[] Fields(ValidationResult result) => [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static AddParticipantCommand New() => new()
    {
        PoolId = Pool,
        SubsidiaryCompanyId = new Optional<Guid?>(Guid.NewGuid()),
        SubsidiaryBankAccountId = new Optional<Guid?>(Guid.NewGuid()),
    };

    private static RunLiquidationCommand Liquidation(int year, int quarter) => new()
    {
        PoolId = Pool,
        Year = new Optional<int?>(year),
        Quarter = new Optional<int?>(quarter),
    };

    private static GetScalarStatementQuery Statement(string from, string to) => new() { PoolId = Pool, From = from, To = to };
}
