// <copyright file="SaveEnasarcoParameterCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Enasarco;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveEnasarcoParameterCommandValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsACompleteCommand()
    {
        var result = await new SaveEnasarcoParameterCommandValidator().ValidateAsync(Valid());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_AcceptsTheBoundaryValues()
    {
        var command = Valid() with { Year = 2000, RatePercent = 100m, AgentSharePercent = 100m, MinimumContribution = 0m, Source = new string('s', 255) };

        var result = await new SaveEnasarcoParameterCommandValidator().ValidateAsync(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresEveryField()
    {
        var result = await new SaveEnasarcoParameterCommandValidator().ValidateAsync(new SaveEnasarcoParameterCommand());

        Assert.Equal(["agent_share_percent", "agent_type", "annual_ceiling", "rate_percent", "source", "year"], Names(result));
    }

    [Fact]
    public async Task Validate_RejectsValuesOutOfRange()
    {
        var command = Valid() with
        {
            Year = 1999,
            AgentType = "other",
            RatePercent = 0m,
            AgentSharePercent = 100.01m,
            AnnualCeiling = 0m,
            MinimumContribution = -1m,
            Source = new string('s', 256),
        };

        var result = await new SaveEnasarcoParameterCommandValidator().ValidateAsync(command);

        Assert.Equal(["agent_share_percent", "agent_type", "annual_ceiling", "minimum_contribution", "rate_percent", "source", "year"], Names(result));
    }

    [Fact]
    public async Task Validate_RejectsAYearAfter2100AndARateAbove100()
    {
        var result = await new SaveEnasarcoParameterCommandValidator().ValidateAsync(Valid() with { Year = 2101, RatePercent = 100.5m, AgentSharePercent = -1m });

        Assert.Equal(["agent_share_percent", "rate_percent", "year"], Names(result));
    }

    private static SaveEnasarcoParameterCommand Valid() => new()
    {
        Year = 2026,
        AgentType = "single_mandate",
        RatePercent = 10m,
        AgentSharePercent = 50m,
        AnnualCeiling = 1000m,
        Source = "Circular",
    };

    private static IEnumerable<string> Names(FluentValidation.Results.ValidationResult result) =>
        result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);
}
