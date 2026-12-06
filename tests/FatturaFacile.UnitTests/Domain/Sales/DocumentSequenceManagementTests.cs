// <copyright file="DocumentSequenceManagementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class DocumentSequenceManagementTests
{
    [Fact]
    public void NewSeries_IsNotInUseAndStartsAtOne()
    {
        var sequence = new DocumentSequence(DocumentTypes.Invoice, 2026, "INV-", 4);

        Assert.False(sequence.InUse);
        Assert.Equal(1, sequence.NextNumber);
    }

    [Fact]
    public void TakeNext_MarksTheSeriesInUse()
    {
        var sequence = new DocumentSequence(DocumentTypes.Invoice, 2026, "INV-", 4);

        _ = sequence.TakeNext();

        Assert.True(sequence.InUse);
        Assert.Equal(2, sequence.NextNumber);
    }

    [Fact]
    public void Configure_ChangesThePrefixAndThePadding()
    {
        var sequence = new DocumentSequence(DocumentTypes.Invoice, 2026, "INV-", 4);

        sequence.Configure("FT/", 6);

        Assert.Equal(("FT/", 6), (sequence.Prefix, sequence.Padding));
    }

    [Theory]
    [InlineData(" ", 4)]
    [InlineData("ABCDEFGHIJKLMNOPQRSTU", 4)]
    public void Configure_RefusesABlankOrTooLongPrefix(string prefix, int padding) =>
        Assert.Throws<ArgumentException>(() => new DocumentSequence(DocumentTypes.Invoice, 2026, "INV-", 4).Configure(prefix, padding));

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void Configure_RefusesAPaddingOutOfRange(int padding) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DocumentSequence(DocumentTypes.Invoice, 2026, "INV-", 4).Configure("A-", padding));

    [Fact]
    public void StartAt_SetsTheNextNumber()
    {
        var sequence = new DocumentSequence(DocumentTypes.Invoice, 2026, "INV-", 4);

        sequence.StartAt(100);

        Assert.Equal((99, 100), (sequence.LastNumber, sequence.NextNumber));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1_000_000_000)]
    public void StartAt_RefusesANumberOutOfRange(int number) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DocumentSequence(DocumentTypes.Invoice, 2026, "INV-", 4).StartAt(number));

    [Fact]
    public void Numbered_ListsTheConfigurableTypesWithADefaultPrefix()
    {
        Assert.Equal(10, DocumentTypes.Numbered.Count);
        Assert.DoesNotContain(DocumentTypes.PassiveInvoice, DocumentTypes.Numbered);
        Assert.All(DocumentTypes.Numbered, type => Assert.EndsWith("-", DocumentTypes.DefaultPrefix(type), StringComparison.Ordinal));
    }
}
