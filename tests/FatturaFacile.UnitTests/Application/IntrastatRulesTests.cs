// <copyright file="IntrastatRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Intrastat;
using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules of INTRASTAT that do not need a database.</summary>
public sealed class IntrastatRulesTests
{
    /// <summary>The model of a declaration follows its flow.</summary>
    [Fact]
    public void Flow_NamesTheModel()
    {
        Assert.Equal("INTRA-1", IntrastatFlows.ModelOf(IntrastatFlows.Sales));
        Assert.Equal("INTRA-2", IntrastatFlows.ModelOf(IntrastatFlows.Purchases));
    }

    /// <summary>A quarterly declaration has four periods and a monthly one has twelve.</summary>
    [Fact]
    public void Periodicity_LimitsThePeriod()
    {
        Assert.Equal(4, IntrastatPeriodicities.MaxPeriod(IntrastatPeriodicities.Quarterly));
        Assert.Equal(12, IntrastatPeriodicities.MaxPeriod(IntrastatPeriodicities.Monthly));
    }

    /// <summary>Only a submitted declaration is locked.</summary>
    [Fact]
    public void Status_LocksTheSubmittedDeclaration()
    {
        Assert.True(IntrastatDeclarationStatuses.IsEditable(IntrastatDeclarationStatuses.Draft));
        Assert.True(IntrastatDeclarationStatuses.IsEditable(IntrastatDeclarationStatuses.Validated));
        Assert.False(IntrastatDeclarationStatuses.IsEditable(IntrastatDeclarationStatuses.Submitted));
    }

    /// <summary>A validated declaration goes back to draft, the others stay as they are.</summary>
    [Fact]
    public void Store_ReopensOnlyAValidatedDeclaration()
    {
        var validated = new IntrastatDeclaration { Status = IntrastatDeclarationStatuses.Validated, ValidatedAt = DateTime.UtcNow };
        var draft = new IntrastatDeclaration { Status = IntrastatDeclarationStatuses.Draft };

        IntrastatDeclarationStore.ReopenIfValidated(validated);
        IntrastatDeclarationStore.ReopenIfValidated(draft);

        Assert.Equal(IntrastatDeclarationStatuses.Draft, validated.Status);
        Assert.Null(validated.ValidatedAt);
        Assert.Equal(IntrastatDeclarationStatuses.Draft, draft.Status);
        Assert.Throws<ArgumentNullException>(() => IntrastatDeclarationStore.ReopenIfValidated(null!));
    }

    /// <summary>Only the other member states are partners.</summary>
    [Fact]
    public void Countries_AreThePartnersOfItaly()
    {
        Assert.True(IntrastatCountries.IsPartner("DE"));
        Assert.True(IntrastatCountries.IsPartner("fr"));
        Assert.False(IntrastatCountries.IsPartner("IT"));
        Assert.False(IntrastatCountries.IsPartner("CH"));
        Assert.False(IntrastatCountries.IsPartner(null));
        Assert.Equal(28, IntrastatCountries.VatLengths.Count);
    }

    /// <summary>The content and special case codes are the listed ones.</summary>
    [Fact]
    public void Codes_RecogniseTheListedValues()
    {
        Assert.True(IntrastatCodes.IsContentCode(0));
        Assert.True(IntrastatCodes.IsContentCode(8));
        Assert.False(IntrastatCodes.IsContentCode(3));
        Assert.True(IntrastatCodes.IsSpecialCaseCode(7));
        Assert.False(IntrastatCodes.IsSpecialCaseCode(-1));
        Assert.Equal("D", IntrastatCodes.DeliveryGroupOf("DAP"));
        Assert.Null(IntrastatCodes.DeliveryGroupOf("DDP"));
        Assert.Null(IntrastatCodes.DeliveryGroupOf(null));
        Assert.Equal("EL", IntrastatCountries.ToMemberState("gr"));
        Assert.False(IntrastatCountries.IsPartner("IT"));
        Assert.True(IntrastatCountries.IsValidVatCode("EL", "123456789"));
        Assert.Equal(350_000, IntrastatPeriodicityRules.GoodsPurchasesThreshold(2025));
        Assert.DoesNotContain("6", IntrastatCodes.TransportModes.Keys);
    }

    /// <summary>The window of a month or a quarter starts on its first day and ends on its last.</summary>
    /// <param name="year">The year.</param>
    /// <param name="periodicity">The periodicity.</param>
    /// <param name="period">The period.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    [Theory]
    [InlineData(2026, "M", 2, "2026-02-01", "2026-02-28")]
    [InlineData(2028, "M", 2, "2028-02-01", "2028-02-29")]
    [InlineData(2026, "M", 12, "2026-12-01", "2026-12-31")]
    [InlineData(2026, "T", 1, "2026-01-01", "2026-03-31")]
    [InlineData(2026, "T", 4, "2026-10-01", "2026-12-31")]
    public void Generator_FindsTheWindowOfAPeriod(int year, string periodicity, int period, string from, string to)
    {
        var (first, last) = IntrastatGenerator.WindowOf(year, periodicity, period);

        Assert.Equal(DateOnly.Parse(from, System.Globalization.CultureInfo.InvariantCulture), first);
        Assert.Equal(DateOnly.Parse(to, System.Globalization.CultureInfo.InvariantCulture), last);
    }

    /// <summary>The JSON columns tolerate what is missing or damaged.</summary>
    [Fact]
    public void Json_ReadsTheColumns()
    {
        Assert.Empty(IntrastatJson.Strings(null));
        Assert.Empty(IntrastatJson.Strings(" "));
        Assert.Empty(IntrastatJson.Strings("{not json"));
        Assert.Empty(IntrastatJson.Strings("null"));
        Assert.Equal(new[] { "A", "B" }, IntrastatJson.Strings("[\"A\",\"B\"]"));
        Assert.Null(IntrastatJson.Document(null));
        Assert.Null(IntrastatJson.Document(" "));
        Assert.Null(IntrastatJson.Document("{not json"));
        Assert.Equal(3, IntrastatJson.Document(/*lang=json,strict*/ "{\"a\":3}")!.Value.GetProperty("a").GetInt32());
        Assert.Contains("\"documents_considered\":1", IntrastatJson.Write(new { DocumentsConsidered = 1 }), StringComparison.Ordinal);
    }

    /// <summary>The errors carry their codes.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("intrastat_declaration_not_found", IntrastatErrors.DeclarationNotFound().Code);
        Assert.Equal("intrastat_line_not_found", IntrastatErrors.LineNotFound().Code);
        Assert.Equal("intrastat_declaration_locked", IntrastatErrors.DeclarationLocked().Code);
        Assert.Contains("reference_number", IntrastatErrors.ReferenceNumberTaken().Errors.Keys);
        Assert.Contains("period", IntrastatErrors.PeriodOutOfRange("T", 4).Errors.Keys);
    }
}
