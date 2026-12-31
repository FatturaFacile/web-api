// <copyright file="RunValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TransferPricing;

namespace FatturaFacile.UnitTests.Application.TransferPricing;

/// <summary>Covers the rules of the run requests.</summary>
public sealed class RunValidatorTests
{
    /// <summary>An empty simulation misses its period and agreements.</summary>
    [Fact]
    public void Simulation_RequiresPeriodAndAgreements()
    {
        var input = new RunInput(null, null, "WEEKLY", null, 0m, "USD", new string('x', 2001), [new RunOverrideInput(null, "OTHER", "ab")]);

        var fields = new CreateRunCommandValidator().Validate(new CreateRunCommand(input)).Errors.ConvertAll(e => e.PropertyName);
        var preview = new PreviewRunQueryValidator().Validate(new PreviewRunQuery(input));

        foreach (var field in new[] { "period_start", "period_end", "period_kind", "agreement_ids", "exchange_rate", "currency", "notes", "overrides.0.source_reference_id", "overrides.0.classification", "overrides.0.note" })
        {
            Assert.Contains(field, fields);
        }

        Assert.False(preview.IsValid);
    }

    /// <summary>A complete simulation passes; the end cannot precede the start.</summary>
    [Fact]
    public void Simulation_ChecksThePeriodOrder()
    {
        var validator = new CreateRunCommandValidator();
        var input = new RunInput(new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), null, [Guid.NewGuid()], null, null, null, null);

        Assert.True(validator.Validate(new CreateRunCommand(input)).IsValid);
        Assert.False(validator.Validate(new CreateRunCommand(input with { PeriodEnd = new DateOnly(2025, 1, 1) })).IsValid);
        Assert.False(validator.Validate(new CreateRunCommand(input with { AgreementIds = [null] })).IsValid);
    }

    /// <summary>A reversal needs a reason of three characters.</summary>
    /// <param name="reason">The reason.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData(null, false)]
    [InlineData("no", false)]
    [InlineData("Wrong period", true)]
    public void Reversal_RequiresAReason(string? reason, bool valid) =>
        Assert.Equal(valid, new ReverseRunCommandValidator().Validate(new ReverseRunCommand(Guid.NewGuid(), reason)).IsValid);
}
