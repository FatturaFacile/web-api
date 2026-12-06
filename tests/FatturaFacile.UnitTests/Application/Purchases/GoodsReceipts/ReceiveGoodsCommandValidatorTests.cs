// <copyright file="ReceiveGoodsCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.GoodsReceipts;

namespace FatturaFacile.UnitTests.Application.Purchases.GoodsReceipts;

public sealed class ReceiveGoodsCommandValidatorTests
{
    private readonly ReceiveGoodsCommandValidator _validator = new();

    [Fact]
    public void Validate_WithoutLinesOrNotes_IsValid() =>
        Assert.True(_validator.Validate(new ReceiveGoodsCommand(Guid.NewGuid(), Lines: null, Date: null, Notes: null)).IsValid);

    [Fact]
    public void Validate_PositiveQuantities_AreValid()
    {
        var lines = new Dictionary<string, decimal>(StringComparer.Ordinal) { ["a"] = 1m, ["b"] = 0.5m };

        Assert.True(_validator.Validate(new ReceiveGoodsCommand(Guid.NewGuid(), lines, Date: null, Notes: "ok")).IsValid);
    }

    [Fact]
    public void Validate_ZeroOrNegativeQuantities_AreReportedPerLine()
    {
        var lines = new Dictionary<string, decimal>(StringComparer.Ordinal) { ["a"] = 0m, ["b"] = -1m, ["c"] = 2m };

        var result = _validator.Validate(new ReceiveGoodsCommand(Guid.NewGuid(), lines, Date: null, Notes: null));

        Assert.Equal(["lines.a", "lines.b"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The lines.a field must be greater than 0.", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NotesAboveTheLimit_AreReported()
    {
        var result = _validator.Validate(new ReceiveGoodsCommand(Guid.NewGuid(), Lines: null, Date: null, Notes: new string('n', 2001)));

        Assert.Equal("Notes", Assert.Single(result.Errors).PropertyName, ignoreCase: true);
    }
}
