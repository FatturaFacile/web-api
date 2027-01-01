// <copyright file="ConsignmentRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.ConsignmentStock;

/// <summary>
/// Tests of the deadline, traffic light, allocation and register rules of the consignment stock.
/// </summary>
public sealed class ConsignmentRulesTests
{
    /// <summary>The Italian and EU limit is 365 days of Art. 50; Switzerland uses the agreed limit.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="limit">The agreed days.</param>
    /// <param name="expected">The expected days.</param>
    [Theory]
    [InlineData("IT_EU", 900, 365)]
    [InlineData("IT_EU", 90, 90)]
    [InlineData("CH", 900, 900)]
    public void Deadline_FollowsTheJurisdiction(string jurisdiction, int limit, int expected)
    {
        var delivery = new DateOnly(2030, 1, 10);

        Assert.Equal(delivery.AddDays(expected), ConsignmentRules.Deadline(jurisdiction, delivery, limit));
    }

    /// <summary>The jurisdiction comes from the country of the company; only Italy and the EU must invoice.</summary>
    [Fact]
    public void Jurisdiction_ComesFromTheCompanyCountry()
    {
        Assert.Equal(ConsignmentVocabulary.Switzerland, ConsignmentRules.JurisdictionFor("CH"));
        Assert.Equal(ConsignmentVocabulary.ItalyEu, ConsignmentRules.JurisdictionFor("IT"));
        Assert.Equal(ConsignmentVocabulary.ItalyEu, ConsignmentRules.JurisdictionFor(null));
        Assert.True(ConsignmentRules.ExpiryInvoiceIsMandatory(ConsignmentVocabulary.ItalyEu));
        Assert.False(ConsignmentRules.ExpiryInvoiceIsMandatory(ConsignmentVocabulary.Switzerland));
    }

    /// <summary>Red up to 7 days, amber up to 30, green beyond.</summary>
    /// <param name="days">The days left.</param>
    /// <param name="light">The light.</param>
    [Theory]
    [InlineData(-1, "red")]
    [InlineData(7, "red")]
    [InlineData(8, "amber")]
    [InlineData(30, "amber")]
    [InlineData(31, "green")]
    public void TrafficLight_FollowsTheDaysLeft(int days, string light)
    {
        var today = new DateOnly(2030, 1, 1);

        Assert.Equal(light, ConsignmentRules.TrafficLight(days));
        Assert.Equal(days, ConsignmentRules.DaysRemaining(today, today.AddDays(days)));
    }

    /// <summary>The consumption is spread over the oldest delivery notes first.</summary>
    [Fact]
    public void Allocate_TakesTheOldestDeliveryFirst()
    {
        var product = Guid.CreateVersion7();
        var old = Balance(product, new DateOnly(2030, 1, 1), 3m, 10m);
        var recent = Balance(product, new DateOnly(2030, 2, 1), 5m, 12m);

        var allocations = FifoAllocator.Allocate([recent, old], 4m);

        Assert.Equal([old.LotId, recent.LotId], allocations.Select(a => a.LotPositionId));
        Assert.Equal([3m, 1m], allocations.Select(a => a.Quantity));
        Assert.Equal(30m, allocations[0].NetAmount);
    }

    /// <summary>More than what is open cannot be allocated.</summary>
    [Fact]
    public void Allocate_RejectsMoreThanOpen()
    {
        var balance = Balance(Guid.CreateVersion7(), new DateOnly(2030, 1, 1), 3m, 10m);

        var error = Assert.Throws<BusinessRuleViolationException>(() => FifoAllocator.Allocate([balance], 4m));

        Assert.StartsWith(ConsignmentViolations.CodePrefix, error.Code, StringComparison.Ordinal);
    }

    /// <summary>A shelf count above the book quantity is refused, below it is the consumption.</summary>
    [Fact]
    public void ShelfDifference_IsTheMissingQuantity()
    {
        Assert.Equal(4m, ConsignmentRules.ShelfDifference(10m, 6m));
        _ = Assert.Throws<BusinessRuleViolationException>(() => ConsignmentRules.ShelfDifference(10m, 11m));
    }

    private static LotBalance Balance(Guid product, DateOnly delivery, decimal quantity, decimal price) =>
        new(Guid.CreateVersion7(), product, delivery, quantity, price, 22m, "DDT", delivery, BatchOrSerialNumber: null);
}
