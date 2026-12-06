// <copyright file="ClosingLedgerBooksTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Domain.Accounting;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ClosingLedgerBooksTests
{
    [Theory]
    [InlineData("01")]
    [InlineData("02")]
    [InlineData("03")]
    [InlineData("statutory")]
    [InlineData("tax")]
    [InlineData("ifrs")]
    [InlineData("")]
    [InlineData(null)]
    public void IsAccepted_AcceptsTheBooksAndAnEmptyValue(string? value) =>
        Assert.True(ClosingLedgerBooks.IsAccepted(value));

    [Theory]
    [InlineData("04")]
    [InlineData("IFRS")]
    [InlineData("international")]
    [InlineData("x")]
    public void IsAccepted_RejectsAnythingElse(string value) =>
        Assert.False(ClosingLedgerBooks.IsAccepted(value));

    [Theory]
    [InlineData(null, LedgerBook.Statutory)]
    [InlineData("", LedgerBook.Statutory)]
    [InlineData("01", LedgerBook.Statutory)]
    [InlineData("statutory", LedgerBook.Statutory)]
    [InlineData("02", LedgerBook.Tax)]
    [InlineData("tax", LedgerBook.Tax)]
    [InlineData("03", LedgerBook.Ifrs)]
    [InlineData("ifrs", LedgerBook.Ifrs)]
    public void Resolve_MapsTheValueToTheBook(string? value, LedgerBook expected) =>
        Assert.Equal(expected, ClosingLedgerBooks.Resolve(value));

    [Fact]
    public void Accepted_ListsTheSixValues() =>
        Assert.Equal(["01", "02", "03", "statutory", "tax", "ifrs"], ClosingLedgerBooks.Accepted);
}
