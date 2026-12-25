// <copyright file="GroupConsolidationValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GroupConsolidation;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.GroupConsolidation;

/// <summary>Tests of the validators.</summary>
public sealed class GroupConsolidationValidatorTests
{
    /// <summary>A new perimeter needs its fields.</summary>
    [Fact]
    public void Perimeter_RequiresTheFieldsOnCreate()
    {
        var fields = new SavePerimeterCommandValidator().Validate(new SavePerimeterCommand()).Errors.Select(e => e.PropertyName).ToList();

        Assert.Contains("code", fields);
        Assert.Contains("fiscal_year", fields);
        Assert.Contains("period_end", fields);
    }

    /// <summary>A change checks only what is sent.</summary>
    [Fact]
    public void Perimeter_ChecksTheValuesSent()
    {
        var command = new SavePerimeterCommand
        {
            Id = Guid.NewGuid(),
            PresentationCurrency = new Optional<string?>("USD"),
            FiscalYear = new Optional<int?>(1999),
        };

        var fields = new SavePerimeterCommandValidator().Validate(command).Errors.Select(e => e.PropertyName).ToList();

        Assert.Equal(["presentation_currency", "fiscal_year"], fields);
    }

    /// <summary>The percentages and vocabularies of a node are checked.</summary>
    [Fact]
    public void Node_ChecksRangesAndCodes()
    {
        var command = new SaveOwnershipNodeCommand
        {
            NodeId = Guid.NewGuid(),
            Country = new Optional<string?>("C"),
            DirectOwnershipPct = new Optional<decimal?>(0m),
            ConsolidationMethod = new Optional<string?>("other"),
            GoodwillAmortizationYears = new Optional<int?>(4),
        };

        var fields = new SaveOwnershipNodeCommandValidator().Validate(command).Errors.Select(e => e.PropertyName).ToList();

        Assert.Equal(["country", "consolidation_method", "direct_ownership_pct", "goodwill_amortization_years"], fields);
    }

    /// <summary>The rates are checked one by one.</summary>
    [Fact]
    public void Rates_AreChecked()
    {
        var validator = new ReplaceExchangeRatesCommandValidator();
        var rate = new ExchangeRateInput(NodeId: null, "EUR", "closing", 0.95m, RateDate: null);

        var missing = validator.Validate(new ReplaceExchangeRatesCommand(Guid.NewGuid(), Rates: null));
        var twice = validator.Validate(new ReplaceExchangeRatesCommand(Guid.NewGuid(), [rate, rate]));
        var bad = validator.Validate(new ReplaceExchangeRatesCommand(Guid.NewGuid(), [new ExchangeRateInput(NodeId: null, Currency: null, "spot", 0m, RateDate: null)]));
        var many = validator.Validate(new ReplaceExchangeRatesCommand(Guid.NewGuid(), [.. Enumerable.Repeat(rate, 501)]));

        Assert.False(missing.IsValid);
        Assert.Equal("rates.1.rate_type", Assert.Single(twice.Errors).PropertyName);
        Assert.Equal(3, bad.Errors.Count);
        Assert.Equal("rates", Assert.Single(many.Errors).PropertyName);
        Assert.True(validator.Validate(new ReplaceExchangeRatesCommand(Guid.NewGuid(), [rate])).IsValid);
    }
}
