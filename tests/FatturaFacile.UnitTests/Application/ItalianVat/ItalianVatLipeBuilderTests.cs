// <copyright file="ItalianVatLipeBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;
using FatturaFacile.Application.ItalianVat.Lipe;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.ItalianVatDeclarationHarness;

namespace FatturaFacile.UnitTests.Application.ItalianVat;

public sealed class ItalianVatLipeBuilderTests
{
    private static readonly XNamespace Iv = "urn:www.agenziaentrate.gov.it:specificheTecniche:sco:ivp";

    [Fact]
    public void Build_WritesOneModulePerMonthWithOnlyThePositiveBoxes()
    {
        var xml = ItalianVatLipeXmlBuilder.Build([Module(month: 1), Module(month: 2) with { OutputVat = 50m, InputVat = 80m, Payable = -30m }]);

        Assert.StartsWith("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<iv:Fornitura ", xml, StringComparison.Ordinal);
        Assert.Contains("xmlns:ds=\"http://www.w3.org/2000/09/xmldsig#\"", xml, StringComparison.Ordinal);
        var modules = XDocument.Parse(xml).Descendants(Iv + "Modulo").ToList();
        Assert.Equal(["Mese", "TotaleOperazioniAttive", "IvaEsigibile", "IvaDetratta", "IvaDovuta", "ImportoDaVersare"], modules[0].Elements().Select(e => e.Name.LocalName));
        Assert.Equal("1000,50", modules[0].Element(Iv + "TotaleOperazioniAttive")!.Value);
        Assert.Equal(["Mese", "TotaleOperazioniAttive", "IvaEsigibile", "IvaDetratta", "IvaCredito", "ImportoACredito"], modules[1].Elements().Select(e => e.Name.LocalName));
        Assert.Equal(("30,00", "30,00"), (modules[1].Element(Iv + "IvaCredito")!.Value, modules[1].Element(Iv + "ImportoACredito")!.Value));
        Assert.Empty(ItalianVatLipeSchema.Errors(xml));
    }

    [Fact]
    public void Build_WritesEveryOptionalBoxAndTheDeclarantInSchemaOrder()
    {
        var data = Module(quarter: 2) with
        {
            DeclarantTaxCode = "RSSMRA80A01H501U",
            DeclarantRoleCode = "2",
            PassiveOperations = 1m,
            PreviousDebit = 2m,
            PreviousCredit = 3m,
            PreviousYearCredit = 4m,
            EuAutoPayments = 5m,
            TaxCredits = 6m,
            Interest = 7m,
            Advance = 8m,
            Subcontracting = true,
            ExceptionalEvents = 9,
            AdvanceMethod = 4,
        };

        var xml = ItalianVatLipeXmlBuilder.Build([data]);

        var document = XDocument.Parse(xml);
        Assert.Equal(
            ["Trimestre", "Subfornitura", "EventiEccezionali", "TotaleOperazioniAttive", "TotaleOperazioniPassive", "IvaEsigibile", "IvaDetratta", "IvaDovuta", "DebitoPrecedente", "CreditoPeriodoPrecedente", "CreditoAnnoPrecedente", "VersamentiAutoUE", "CreditiImposta", "InteressiDovuti", "Metodo", "Acconto", "ImportoDaVersare"],
            document.Descendants(Iv + "Modulo").Single().Elements().Select(e => e.Name.LocalName));
        Assert.Equal("2", document.Descendants(Iv + "CodiceCarica").Single().Value);
        Assert.Equal("RSSMRA80A01H501U", document.Descendants(Iv + "CFDichiarante").Single().Value);
        Assert.Empty(ItalianVatLipeSchema.Errors(xml));
    }

    [Fact]
    public void Build_RefusesModulesThatCannotFormOneCommunication()
    {
        _ = Assert.Throws<ArgumentNullException>(() => ItalianVatLipeXmlBuilder.Build(null!));
        _ = Assert.Throws<ArgumentException>(() => ItalianVatLipeXmlBuilder.Build([]));
        _ = Assert.Throws<ArgumentException>(() => ItalianVatLipeXmlBuilder.Build([.. Enumerable.Range(1, 6).Select(m => Module(month: m))]));
        _ = Assert.Throws<ArgumentException>(() => ItalianVatLipeXmlBuilder.Build([Module(month: 1), Module(quarter: 1)]));
    }

    [Theory]
    [InlineData(1, "IT12345678903_LI_00001.xml")]
    [InlineData(37, "IT12345678903_LI_00011.xml")]
    [InlineData(-4, "IT12345678903_LI_00000.xml")]
    [InlineData(60_466_177, "IT12345678903_LI_00001.xml")]
    public void FileName_UsesABase36Progressive(int progressive, string expected) =>
        Assert.Equal(expected, ItalianVatLipeXmlBuilder.FileName("12345678903", progressive));

    [Fact]
    public void FormatAmount_RoundsHalfAwayFromZeroWithADecimalComma() =>
        Assert.Equal(("1234,57", "-0,01"), (ItalianVatLipeXmlBuilder.FormatAmount(1234.565m), ItalianVatLipeXmlBuilder.FormatAmount(-0.005m)));

    [Fact]
    public void Schema_ReportsInvalidAndMalformedDocuments()
    {
        var invalid = ItalianVatLipeXmlBuilder.Build([Module(month: 1) with { VatNumber = "123" }]);

        Assert.NotEmpty(ItalianVatLipeSchema.Errors(invalid));
        Assert.Equal(["The LIPE document is not well-formed XML."], ItalianVatLipeSchema.Errors("<broken>"));
        _ = Assert.Throws<ArgumentNullException>(() => ItalianVatLipeSchema.Errors(null!));
    }

    [Fact]
    public void Identifiers_AreAcceptedForValidData() =>
        Assert.Empty(ItalianVatLipeIdentifierValidator.Errors(Module(month: 3) with { DeclarantTaxCode = "RSSMRA80A01H501U", DeclarantRoleCode = "15" }));

    [Fact]
    public void Identifiers_ReportEveryProblem()
    {
        var data = Module(month: 13) with { VatNumber = "1", TaxCode = "2", DeclarantTaxCode = "3", DeclarantRoleCode = "16", Year = 2016, Quarter = 5 };

        Assert.Equal(8, ItalianVatLipeIdentifierValidator.Errors(data).Count);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("01")]
    [InlineData("x")]
    public void Identifiers_RefuseAnUnlistedRoleCode(string role) =>
        Assert.Equal(
            ["The declarant role code must be between 1 and 15."],
            ItalianVatLipeIdentifierValidator.Errors(Module(month: 1) with { DeclarantTaxCode = "RSSMRA80A01H501U", DeclarantRoleCode = role }));

    [Fact]
    public void DataFactory_ReadsTheSettlementAndTheCompany()
    {
        var harness = new ItalianVatDeclarationHarness();
        harness.Tenant.SetFiscalIdentifiers("rssmra80a01h501u", "it 12345678903", null);
        var settings = new VatTaxSetting();
        settings.Apply(settings.ToValues() with { DeclarantTaxCode = "98765432103", DeclarantRoleCode = "8" });
        var settlement = Calculated(5, Figures() with { PreviousDebit = 3m, PriorCreditUsed = 4m, InterestAmount = 5m });

        var data = ItalianVatLipeDataFactory.Create(settlement, harness.Tenant, settings);

        Assert.Equal(("RSSMRA80A01H501U", "12345678903", 2025, 5, null), (data.TaxCode, data.VatNumber, data.Year, data.Month, data.Quarter));
        Assert.Equal(("98765432103", "8"), (data.DeclarantTaxCode, data.DeclarantRoleCode));
        Assert.Equal((1000m, 500m, 220m, 110m, 3m, 4m, 5m, 110m), (data.ActiveOperations, data.PassiveOperations, data.OutputVat, data.InputVat, data.PreviousDebit, data.PreviousCredit, data.Interest, data.Payable));
    }

    [Fact]
    public void DataFactory_DefaultsTheTaxCodeAndDropsADeclarantEqualToTheCompany()
    {
        var harness = new ItalianVatDeclarationHarness();
        var settings = new VatTaxSetting();
        settings.Apply(settings.ToValues() with { DeclarantTaxCode = "12345678903" });

        var data = ItalianVatLipeDataFactory.Create(Calculated(4, periodType: "quarterly"), harness.Tenant, settings);

        Assert.Equal(("12345678903", null, 4, null, "1"), (data.TaxCode, data.Month, data.Quarter, data.DeclarantTaxCode, data.DeclarantRoleCode));
    }

    [Fact]
    public void DataFactory_RefusesACompanyWithoutAVatNumber()
    {
        var harness = new ItalianVatDeclarationHarness();
        harness.Tenant.SetFiscalIdentifiers(null, null, null);

        var refusal = Assert.Throws<BusinessRuleViolationException>(() => ItalianVatLipeDataFactory.Create(Calculated(1), harness.Tenant, new VatTaxSetting()));

        Assert.Equal("italian_vat_lipe_vat_number_missing", refusal.Code);
    }

    [Fact]
    public void Covering_AcceptsThreeMonthsInOrderOrOneQuarter()
    {
        var months = ItalianVatLipeCalculator.Covering([Calculated(6), Calculated(4), Calculated(5)], 2025, 2);
        var quarter = ItalianVatLipeCalculator.Covering([Calculated(2, periodType: "quarterly")], 2025, 2);

        Assert.Equal([4, 5, 6], months.Select(s => s.Period));
        _ = Assert.Single(quarter);
    }

    [Fact]
    public void Covering_RefusesAnIncompleteOrMixedQuarter()
    {
        var empty = Assert.Throws<BusinessRuleViolationException>(() => ItalianVatLipeCalculator.Covering([], 2025, 2));
        var partial = Assert.Throws<BusinessRuleViolationException>(() => ItalianVatLipeCalculator.Covering([Calculated(5)], 2025, 2));
        var mixed = Assert.Throws<BusinessRuleViolationException>(
            () => ItalianVatLipeCalculator.Covering([Calculated(4), Calculated(5), Calculated(6), Calculated(2, periodType: "quarterly")], 2025, 2));

        Assert.Equal("4,5,6", empty.Parameters!["missing"]);
        Assert.Equal(("italian_vat_lipe_incomplete_periods", "4,6"), (partial.Code, partial.Parameters!["missing"]));
        Assert.Equal(string.Empty, mixed.Parameters!["missing"]);
    }

    [Fact]
    public void Totals_AddUpTheQuarterAndTakeTheFirstCredit()
    {
        var first = Calculated(1, Figures() with { PriorCreditUsed = 9m, PreviousDebit = 1m, InterestAmount = 2m });
        var second = Calculated(2, Figures() with { PriorCreditUsed = 7m });

        var totals = ItalianVatLipeCalculator.Totals([first, second]);

        Assert.Equal(new ItalianVatLipeTotals("2000.00", "1000.00", "440.00", "220.00", "220.00", "1.00", "9.00", "2.00", "220.00"), totals);
        Assert.Equal("0.00", ItalianVatLipeCalculator.Totals([]).PreviousCredit);
    }

    private static ItalianVatLipeModuleData Module(int? month = null, int? quarter = null) => new()
    {
        TaxCode = "12345678903",
        VatNumber = "12345678903",
        Year = 2025,
        Month = month,
        Quarter = quarter,
        ActiveOperations = 1000.50m,
        OutputVat = 220m,
        InputVat = 110m,
        Payable = 110m,
    };
}
