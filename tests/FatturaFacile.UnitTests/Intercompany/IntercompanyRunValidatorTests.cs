// <copyright file="IntercompanyRunValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Intercompany;

namespace FatturaFacile.UnitTests.Intercompany;

/// <summary>Tests of the validators of the run commands.</summary>
public sealed class IntercompanyRunValidatorTests
{
    [Theory]
    [InlineData("review", 1, true)]
    [InlineData("draft", 3, true)]
    [InlineData("done", 1, false)]
    [InlineData(null, 1, false)]
    [InlineData("review", null, false)]
    [InlineData("review", 0, false)]
    public void Advance_NeedsATargetAndAVersion(string? to, int? version, bool valid)
    {
        var command = new AdvanceIntercompanyRunCommand(Guid.NewGuid()) { To = to, ExpectedVersion = version };

        Assert.Equal(valid, new AdvanceIntercompanyRunCommandValidator().Validate(command).IsValid);
    }

    [Theory]
    [InlineData("A written reason", 1, true)]
    [InlineData("short", 1, false)]
    [InlineData(null, 1, false)]
    [InlineData("A written reason", null, false)]
    public void Reopen_NeedsAReasonAndAVersion(string? reason, int? version, bool valid)
    {
        var command = new ReopenIntercompanyRunCommand(Guid.NewGuid()) { Reason = reason, ExpectedVersion = version };

        Assert.Equal(valid, new ReopenIntercompanyRunCommandValidator().Validate(command).IsValid);
    }

    [Fact]
    public void ManualAdjustment_ReportsEveryLineField()
    {
        var bad = new IntercompanyManualLineInput { AccountName = new string('n', 191), AccountType = "memo", Debit = -1m, Credit = -1m };
        var command = new CreateIntercompanyManualAdjustmentCommand(Guid.NewGuid()) { Reference = "x", Reason = "short", Lines = [bad] };

        var names = new CreateIntercompanyManualAdjustmentCommandValidator().Validate(command).Errors.Select(e => e.PropertyName).Distinct().ToList();

        foreach (var name in new[] { "reference", "reason", "lines", "lines.0.account_code", "lines.0.account_name", "lines.0.account_type", "lines.0.debit", "lines.0.credit" })
        {
            Assert.Contains(name, names);
        }
    }

    [Fact]
    public void ManualAdjustment_AcceptsTwoGoodLines_AndNeedsLines()
    {
        var line = new IntercompanyManualLineInput { AccountCode = "1000", AccountType = "asset", Debit = 1m };
        var command = new CreateIntercompanyManualAdjustmentCommand(Guid.NewGuid()) { Reference = "ADJ-1", Reason = "Year end correction", Lines = [line, line] };
        var validator = new CreateIntercompanyManualAdjustmentCommandValidator();

        Assert.True(validator.Validate(command).IsValid);
        Assert.False(validator.Validate(command with { Lines = null }).IsValid);
    }
}
