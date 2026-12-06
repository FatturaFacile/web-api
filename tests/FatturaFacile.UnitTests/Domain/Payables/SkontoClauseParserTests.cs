// <copyright file="SkontoClauseParserTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Payables;

namespace FatturaFacile.UnitTests.Domain.Payables;

public sealed class SkontoClauseParserTests
{
    [Theory]
    [InlineData("30 gg data fattura, 2% skonto entro 10 gg", "2.00", 10, 30)]
    [InlineData("2% Skonto innerhalb 10 Tagen, netto 30 Tage", "2.00", 10, 30)]
    [InlineData("3% escompte sous 8 jours, net 45 jours", "3.00", 8, 45)]
    [InlineData("2/10 net 30", "2.00", 10, 30)]
    [InlineData("1,5/15 netto 60", "1.50", 15, 60)]
    [InlineData("2,5% sconto entro 15 giorni", "2.50", 15, null)]
    [InlineData("2% 10 days", "2.00", 10, null)]
    [InlineData("  2% ENTRO 10 GG  ", "2.00", 10, null)]
    [InlineData("2.999% entro 10 gg", "2.99", 10, null)]
    [InlineData("2% entro 10 gg, 10 gg", "2.00", 10, null)]
    [InlineData("2/30 net 10", "2.00", 30, null)]
    public void Parse_ReadsThePercentageTheDiscountDaysAndTheNetTerm(string clause, string percentage, int days, int? netDays)
    {
        var terms = SkontoClauseParser.Parse(clause);

        Assert.NotNull(terms);
        Assert.Equal((percentage, days, netDays, SkontoSources.SupplierAgreement), (terms.Percentage.ToString("F2", CultureInfo.InvariantCulture), terms.Days, terms.NetDays, terms.Source));
        Assert.True(terms.IsUsable);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("net 30")]
    [InlineData("2% skonto")]
    [InlineData("0% entro 10 gg")]
    [InlineData("150% entro 10 gg")]
    [InlineData("2/99999999999 net 5")]
    [InlineData("99999999999999999999999999999999% entro 10 gg")]
    public void Parse_ReturnsNothingWhenTheClauseCarriesNoUsableDiscount(string? clause) =>
        Assert.Null(SkontoClauseParser.Parse(clause));
}
