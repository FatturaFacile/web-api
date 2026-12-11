// <copyright file="GoodsReceivingWorkflowValidatorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Quality;
using FatturaFacile.Application.GoodsReceiving.Receipts;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application.GoodsReceiving;

public sealed class GoodsReceivingWorkflowValidatorsTests
{
    private static readonly DecideGoodsReceiptToleranceCommandValidator Decision = new();

    private static readonly ResolveQualityCommandValidator Resolution = new();

    private static readonly RaiseNcrCommandValidator Ncr = new();

    [Fact]
    public void Decision_NeedsNotesOfThreeToTwoThousandCharacters()
    {
        Assert.True(Decision.Validate(Decide(new Optional<string?>("ok then"))).IsValid);
        Assert.Contains(Decision.Validate(Decide(default)).Errors, e => string.Equals(e.PropertyName, "notes", StringComparison.Ordinal));
        Assert.Contains(Decision.Validate(Decide(new Optional<string?>("ab"))).Errors, e => e.ErrorMessage.Contains("at least 3", StringComparison.Ordinal));
        Assert.Contains(Decision.Validate(Decide(new Optional<string?>(new string('x', 2001)))).Errors, e => string.Equals(e.PropertyName, "notes", StringComparison.Ordinal));
    }

    [Fact]
    public void Resolution_NeedsAKnownOutcomeAndAPositiveQuantity()
    {
        var valid = new ResolveQualityCommand { Id = Guid.NewGuid(), LineId = Guid.NewGuid(), Outcome = new Optional<string?>("approve"), Quantity = new Optional<decimal?>(2m), Notes = new Optional<string?>("fine") };
        var broken = valid with { Outcome = new Optional<string?>("burn"), Quantity = new Optional<decimal?>(0m), Notes = new Optional<string?>(new string('n', 2001)) };
        var missing = valid with { Outcome = default };

        Assert.True(Resolution.Validate(valid).IsValid);
        Assert.Equal(["notes", "outcome", "quantity"], Resolution.Validate(broken).Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(Resolution.Validate(missing).Errors, e => string.Equals(e.PropertyName, "outcome", StringComparison.Ordinal));
    }

    [Fact]
    public void Ncr_NeedsASeverityAndBoundedTexts()
    {
        var valid = new RaiseNcrCommand { Id = Guid.NewGuid(), LineId = Guid.NewGuid(), Severity = new Optional<string?>("minor"), Title = new Optional<string?>("Scratch"), Quantity = new Optional<decimal?>(1m) };
        var broken = valid with { Severity = new Optional<string?>("dire"), Title = new Optional<string?>(new string('t', 191)), Description = new Optional<string?>(new string('d', 4001)), Quantity = new Optional<decimal?>(-1m) };

        Assert.True(Ncr.Validate(valid).IsValid);
        Assert.Equal(["description", "quantity", "severity", "title"], Ncr.Validate(broken).Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(Ncr.Validate(valid with { Severity = default }).Errors, e => string.Equals(e.PropertyName, "severity", StringComparison.Ordinal));
    }

    private static DecideGoodsReceiptToleranceCommand Decide(Optional<string?> notes) => new() { Id = Guid.NewGuid(), Approve = true, Notes = notes };
}
