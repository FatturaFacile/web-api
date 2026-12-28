// <copyright file="BeekeepingRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application;
using FatturaFacile.Application.Beekeeping;
using FatturaFacile.Domain.Beekeeping;

namespace FatturaFacile.UnitTests.Beekeeping;

/// <summary>
/// Unit tests of the beekeeping rules and validators.
/// </summary>
public sealed class BeekeepingRulesTests
{
    /// <summary>The queen colour follows the last digit of the year.</summary>
    /// <param name="year">The year.</param>
    /// <param name="color">The expected colour.</param>
    [Theory]
    [InlineData(2021, "white")]
    [InlineData(2022, "yellow")]
    [InlineData(2023, "red")]
    [InlineData(2024, "green")]
    [InlineData(2025, "blue")]
    [InlineData(2030, "blue")]
    public void QueenMarking_FollowsLastDigit(int year, string color) => Assert.Equal(color, QueenMarking.ColorForYear(year));

    /// <summary>Every alert is raised by its own condition.</summary>
    [Fact]
    public void ColonyAlerts_RaiseEveryCondition()
    {
        var crowded = ColonyAlerts.Evaluate(new ColonyFacts(8, 0, 2, "missing", 2020), 2026);
        var healthy = ColonyAlerts.Evaluate(new ColonyFacts(8, 1, 3, "present_laying", 2025), 2026);
        var cells = ColonyAlerts.Evaluate(new ColonyFacts(2, 1, null, null, null) { SwarmCellsLeft = 1, NoBroodNorQueen = true }, 2026);

        Assert.Equal(["swarming_risk", "queenless", "weak_colony", "old_queen"], crowded);
        Assert.Empty(healthy);
        Assert.Equal(["swarming_risk", "queenless"], cells);
    }

    /// <summary>Creating needs the mandatory apiary fields; a partial update does not.</summary>
    [Fact]
    public void ApiaryValidator_RequiresFieldsOnlyOnCreate()
    {
        var validator = new SaveApiaryCommandValidator();

        var create = validator.Validate(new SaveApiaryCommand());
        var update = validator.Validate(new SaveApiaryCommand { Id = Guid.NewGuid() });

        Assert.Equal(["code", "country", "name"], create.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.True(update.IsValid);
    }

    /// <summary>Creating needs apiary, code and type; a partial update does not.</summary>
    [Fact]
    public void HiveValidator_RequiresFieldsOnlyOnCreate()
    {
        var validator = new SaveHiveCommandValidator();

        var create = validator.Validate(new SaveHiveCommand());
        var update = validator.Validate(new SaveHiveCommand { Id = Guid.NewGuid() });

        Assert.Equal(["apiary_id", "code", "hive_type"], create.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.True(update.IsValid);
    }

    /// <summary>The slice is registered.</summary>
    [Fact]
    public void Namespace_IsRegistered() =>
        Assert.Contains("FatturaFacile.Application.Beekeeping", ApplicationLayerRegistration.RegisteredNamespaces);
}
