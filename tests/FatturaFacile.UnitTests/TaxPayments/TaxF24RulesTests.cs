// <copyright file="TaxF24RulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TaxPayments;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.UnitTests.TaxPayments;

/// <summary>Tests <see cref="TaxF24Rules"/>.</summary>
public sealed class TaxF24RulesTests
{
    /// <summary>A delegation without lines has one issue.</summary>
    [Fact]
    public void Check_WithoutLines_ReportsNoLines()
    {
        var issue = Assert.Single(TaxF24Rules.Check(new TaxF24Delegation(), [], Catalog(), 0m));

        Assert.Equal("F24_NO_LINES", issue.Code);
    }

    /// <summary>Every failed check of a line and of the delegation is reported.</summary>
    [Fact]
    public void Check_ReportsLineAndOffsetIssues()
    {
        var delegation = new TaxF24Delegation { ModelType = TaxF24ModelTypes.All[0], TransmissionChannel = TaxTransmissionChannels.All[0] };
        TaxF24Line[] lines =
        [
            new() { Section = TaxF24Sections.All[0], TaxCode = "none", DebitAmount = 1m },
            new() { Section = "erario", TaxCode = "1001", CreditAmount = 500m, ReferenceYear = "26" },
        ];

        var codes = TaxF24Rules.Check(delegation, lines, Catalog(), 2000m).Select(i => i.Code).ToList();

        Assert.Contains("F24_UNKNOWN_TAX_CODE", codes);
        Assert.Contains("F24_CREDIT_NOT_ALLOWED", codes);
        Assert.Contains("F24_FIELD_REQUIRED", codes);
        Assert.Contains("F24_YEAR_FORMAT", codes);
        Assert.Contains("F24_NEGATIVE_BALANCE", codes);
        Assert.Contains("F24_OFFSET_BLOCKED_OVERDUE_ROLLS", codes);
    }

    /// <summary>An offset forces Entratel.</summary>
    [Fact]
    public void ResolveChannel_WithOffset_ForcesEntratel()
    {
        Assert.Equal(TaxTransmissionChannels.AdeF24Entratel, TaxF24Rules.ResolveChannel([new TaxF24Line { CreditAmount = 1m }], "cbi"));
        Assert.Equal("cbi", TaxF24Rules.ResolveChannel([new TaxF24Line { DebitAmount = 1m }], "cbi"));
    }

    private static Dictionary<string, TaxPaymentCode> Catalog() => new(StringComparer.Ordinal)
    {
        ["1001"] = new TaxPaymentCode { Code = "1001", Section = "erario", RequiresMese = true, RequiresAnno = true, AllowedDebit = true },
    };
}
