// <copyright file="ConsolidationLedgerWindowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationLedgerWindowTests
{
    private static readonly DateOnly YearStart = new(2026, 1, 1);

    [Fact]
    public void For_KeepsTheDatesOfTheGroupWithoutShift()
    {
        var (start, end) = ConsolidationLedgerWindow.For(Member(0, ConsolidationVocabulary.BasisOwnYear), YearStart, new DateOnly(2026, 6, 30));

        Assert.Equal((YearStart, new DateOnly(2026, 6, 30)), (start, end));
    }

    [Fact]
    public void For_ShiftsTheYearAndKeepsTheEndOfTheMonth()
    {
        var (start, end) = ConsolidationLedgerWindow.For(Member(-3, ConsolidationVocabulary.BasisOwnYear), YearStart, new DateOnly(2026, 6, 30));

        Assert.Equal((new DateOnly(2025, 10, 1), new DateOnly(2026, 3, 31)), (start, end));
    }

    [Fact]
    public void For_ShiftsForwardToTheLastDayOfAShorterMonth()
    {
        var (_, end) = ConsolidationLedgerWindow.For(Member(2, ConsolidationVocabulary.BasisOwnYear), YearStart, new DateOnly(2026, 12, 31));

        Assert.Equal(new DateOnly(2027, 2, 28), end);
    }

    [Fact]
    public void For_ShiftsAMidMonthDateByTheSameDay()
    {
        var (_, end) = ConsolidationLedgerWindow.For(Member(1, ConsolidationVocabulary.BasisOwnYear), YearStart, new DateOnly(2026, 6, 15));

        Assert.Equal(new DateOnly(2026, 7, 15), end);
    }

    [Fact]
    public void For_ReadsTwelveMonthsEndingWithThePeriodOnTheInterimBasis()
    {
        var (start, end) = ConsolidationLedgerWindow.For(Member(0, ConsolidationVocabulary.BasisInterimTwelveMonths), YearStart, new DateOnly(2026, 6, 30));

        Assert.Equal((new DateOnly(2025, 7, 1), new DateOnly(2026, 6, 30)), (start, end));
    }

    [Fact]
    public void For_RejectsANullMember() =>
        Assert.Throws<ArgumentNullException>(() => ConsolidationLedgerWindow.For(null!, YearStart, YearStart));

    private static ConsolidationMember Member(int offset, string basis)
    {
        var member = new ConsolidationMember(Guid.NewGuid(), Guid.NewGuid(), 100m, ConsolidationVocabulary.MethodFull);
        member.Reconfigure(100m, ConsolidationVocabulary.MethodFull, holderTenantId: null, offset, basis, taxRate: null);
        return member;
    }
}
