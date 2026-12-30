// <copyright file="QualityInstrumentRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Instruments;
using FatturaFacile.Application.Quality.Spc;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Quality;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Quality;

/// <summary>The rules of instruments, calibrations and SPC characteristics.</summary>
public sealed class QualityInstrumentRulesTests
{
    private static readonly DateOnly Today = new(2026, 6, 1);

    /// <summary>The calibration status follows the due date and the instrument status.</summary>
    /// <param name="status">The instrument status.</param>
    /// <param name="days">The days to the due date.</param>
    /// <param name="expected">The expected calibration status.</param>
    [Theory]
    [InlineData("retired", 5, "retired")]
    [InlineData("quarantined", 5, "quarantined")]
    [InlineData("active", null, "overdue")]
    [InlineData("active", -1, "overdue")]
    [InlineData("active", 0, "due_soon")]
    [InlineData("active", 30, "due_soon")]
    [InlineData("active", 31, "valid")]
    public void CalibrationStatus_FollowsTheDueDate(string status, int? days, string expected)
    {
        var instrument = new QualityInstrument { Status = status, NextDueOn = days is { } d ? Today.AddDays(d) : null };

        Assert.Equal(expected, InstrumentBook.CalibrationStatus(instrument, Today));
    }

    /// <summary>A pass must respect the tolerance, with the uncertainty under the guard band rule.</summary>
    /// <param name="result">The result.</param>
    /// <param name="error">The error found.</param>
    /// <param name="rule">The decision rule.</param>
    /// <param name="refused">Whether it is refused.</param>
    [Theory]
    [InlineData("pass", 0.2, null, true)]
    [InlineData("pass", 0.08, "guard_band", true)]
    [InlineData("pass", 0.08, "simple_acceptance", false)]
    [InlineData("pass", 0.01, "guard_band", false)]
    [InlineData("adjusted", 0.2, null, false)]
    public void Conformity_IsChecked(string result, double error, string? rule, bool refused)
    {
        var command = new RecordCalibrationCommand(Guid.NewGuid(), "t", "d")
        {
            Result = new Optional<string?>(result),
            AsFoundError = new Optional<decimal?>(Math.Round((decimal)error, 8, MidpointRounding.ToEven)),
            ExpandedUncertainty = new Optional<decimal?>(0.05m),
            DecisionRule = new Optional<string?>(rule),
        };

        var thrown = Record.Exception(() => InstrumentRules.CheckConformity(command, 0.1m));

        Assert.Equal(refused, thrown is FieldRuleViolationException);
    }

    /// <summary>Empty bodies name the required fields.</summary>
    [Fact]
    public void Creation_RequiresTheMandatoryFields()
    {
        var instrument = new List<ValidationFailure>();
        var calibration = new List<ValidationFailure>();
        var characteristic = new List<ValidationFailure>();

        InstrumentRules.Check(instrument, new CreateInstrumentCommand(), creating: true);
        InstrumentRules.Check(calibration, new RecordCalibrationCommand(Guid.NewGuid(), "t", "d"));
        SpcCharacteristicRules.Check(characteristic, new CreateSpcCharacteristicCommand(), creating: true);

        Assert.Equal(["code", "name", "calibration_interval_days"], instrument.Select(f => f.PropertyName));
        Assert.Equal(["calibrated_on", "result"], calibration.Select(f => f.PropertyName));
        Assert.Equal(["code", "name", "subgroup_size"], characteristic.Select(f => f.PropertyName));
    }
}
