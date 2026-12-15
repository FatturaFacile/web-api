// <copyright file="RemittanceFilesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Files;
using FatturaFacile.Application.CollectionRemittances.Remittances;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.CollectionRemittances;

/// <summary>The bank files, the return parsers and the rules of the remittances.</summary>
public sealed class RemittanceFilesTests
{
    private const string ItIban = "IT60X0542811101000000123456";
    private const string ChIban = "CH9300762011623852957";

    private static readonly DateOnly Day = new(2026, 3, 1);

    [Fact]
    public void CbiFile_HasFixedRecords_AndItsReceiptsAreReadBack()
    {
        var file = CbiRiBaFile.Build(Context(CollectionBatchTypes.CbiRiba), [Line()]);
        var rows = FixedRecord.Rows(file);
        var back = Assert.Single(CbiRiBaFile.ParseReturns(file));

        Assert.All(rows, r => Assert.Equal(120, r.Length));
        Assert.Equal(("0007000001", 100.5m, "NARR", Day.AddDays(30)), (back.EndToEndId, back.Amount, back.ReasonCode, back.ReturnDate));
        _ = Assert.Throws<FieldRuleViolationException>(() => CbiRiBaFile.Build(Context(CollectionBatchTypes.CbiRiba), [Line() with { DebtorAbi = null }]));
    }

    [Theory]
    [InlineData("001.02", "<BIC>")]
    [InlineData("001.08", "<BICFI>")]
    public void Pain008_FollowsTheVersion(string version, string agent)
    {
        var context = Context(CollectionBatchTypes.SepaSdd) with { Pain008Version = version, CreditorBic = "BCITITMM" };

        var xml = Pain008File.Build(context, [Line()]);

        Assert.Contains("pain.008." + version, xml, StringComparison.Ordinal);
        Assert.Contains(agent, xml, StringComparison.Ordinal);
        Assert.Contains("NOTPROVIDED", xml, StringComparison.Ordinal);
    }

    [Fact]
    public void Pain008_RefusesIncompleteData()
    {
        var context = Context(CollectionBatchTypes.SepaSdd);

        _ = Assert.Throws<FieldRuleViolationException>(() => Pain008File.Build(context with { CreditorIdentifier = "X" }, [Line()]));
        _ = Assert.Throws<FieldRuleViolationException>(() => Pain008File.Build(context, [Line() with { Scheme = null }]));
        _ = Assert.Throws<FieldRuleViolationException>(() => Pain008File.Build(context, [Line() with { DebtorIban = "IT00" }]));
    }

    [Fact]
    public void LsvFile_CarriesTheQrReference_AndReadsRejections()
    {
        var line = Line() with { DebtorIban = ChIban, QrrReference = QrrReference.Build("12", "0000070001") };
        var file = LsvBddFile.Build(Context(CollectionBatchTypes.Bdd, ChIban), [line]);
        var row = "R" + new string(' ', 97) + "00000001005020260401" + "REF".PadRight(35) + "01";

        var back = Assert.Single(LsvBddFile.ParseReturns(row));

        Assert.All(FixedRecord.Rows(file), r => Assert.Equal(160, r.Length));
        Assert.True(QrrReference.IsValid(line.QrrReference));
        Assert.Equal(("REF", "AM04", 100.5m, new DateOnly(2026, 4, 1)), (back.EndToEndId, back.ReasonCode, back.Amount, back.ReturnDate));
        _ = Assert.Throws<FieldRuleViolationException>(() => LsvBddFile.Build(Context(CollectionBatchTypes.LsvPlus, ChIban), [line with { QrrReference = "1" }]));
        _ = Assert.Throws<FieldRuleViolationException>(() => LsvBddFile.Build(Context(CollectionBatchTypes.LsvPlus, ChIban), [line with { DebtorIban = ItIban }]));
    }

    [Theory]
    [InlineData("IT", CollectionBatchTypes.InvoiceAdvance, "assifact")]
    [InlineData("IT", CollectionBatchTypes.FactoringProSoluto, "assifact,fatturapa_cession")]
    [InlineData("CH", CollectionBatchTypes.FactoringProSolvendo, "cession_bordereau")]
    public void Artifacts_FollowTheCountry(string country, string type, string kinds)
    {
        var files = RemittanceArtifacts.Generate(country, Context(type) with { FactorIban = ItIban, FactorName = "Factor" }, [Line()]);

        Assert.Equal(kinds, string.Join(',', files.Select(f => f.Kind)));
        Assert.All(files, f => Assert.Contains("Factor", f.Content, StringComparison.Ordinal));
    }

    [Fact]
    public void ReturnParser_ReadsCamtAndStatusReports()
    {
        const string Camt = "<Document><BkToCstmrDbtCdtNtfctn><Ntfctn><Ntry><Amt>10.00</Amt><BookgDt><Dt>2026-04-02</Dt></BookgDt><NtryDtls>"
            + "<TxDtls><Refs><EndToEndId>A</EndToEndId></Refs><Amt>10.00</Amt><Chrgs><TtlChrgsAndTaxAmt>2.50</TtlChrgsAndTaxAmt></Chrgs><RtrInf><Rsn><Cd>MD06</Cd></Rsn></RtrInf></TxDtls>"
            + "<TxDtls><Refs><EndToEndId>B</EndToEndId></Refs></TxDtls></NtryDtls></Ntry></Ntfctn></BkToCstmrDbtCdtNtfctn></Document>";
        const string Status = "<Document><CstmrPmtStsRpt><TxInfAndSts><OrgnlEndToEndId>C</OrgnlEndToEndId><TxSts>RJCT</TxSts></TxInfAndSts></CstmrPmtStsRpt></Document>";

        var returned = Assert.Single(ReturnFileParser.Parse("camt054", Camt));
        var rejected = Assert.Single(ReturnFileParser.Parse("pain002", Status));

        Assert.Equal(("A", "MD06", "REFUND", 2.5m, new DateOnly(2026, 4, 2)), (returned.EndToEndId, returned.ReasonCode, returned.RTransaction, returned.BankCharges, returned.ReturnDate));
        Assert.Equal(("C", "NARR", "REJECT"), (rejected.EndToEndId, rejected.ReasonCode, rejected.RTransaction));
        _ = Assert.Throws<FieldRuleViolationException>(() => ReturnFileParser.Parse("camt054", "<a/>"));
        _ = Assert.Throws<FieldRuleViolationException>(() => ReturnFileParser.Parse("camt054", "not xml"));
    }

    [Fact]
    public void Math_UsesTheDayBasisOfTheCurrency()
    {
        Assert.Equal(80m, RemittanceMath.Advance(100m, 80m));
        Assert.Equal(10m, RemittanceMath.Interest(1000m, 3.6m, Day, Day.AddDays(100), "EUR"));
        Assert.Equal(9.86m, RemittanceMath.Interest(1000m, 3.6m, Day, Day.AddDays(100), "CHF"));
        Assert.Equal(0m, RemittanceMath.Interest(1000m, 3.6m, Day, Day.AddDays(-1), "EUR"));
    }

    [Fact]
    public void Rating_DropsFasterFromTheThirdUnpaid()
    {
        var rating = new CustomerCollectionRating();

        rating.RecordUnpaid(10m, customerFault: true, Day);
        rating.RecordUnpaid(10m, customerFault: false, Day);
        rating.RecordUnpaid(10m, customerFault: true, Day);

        Assert.Equal((70, 3, 30m, "BLOCKED"), (rating.Score, rating.UnpaidCount, rating.UnpaidTotalAmount, rating.RiskStatus));
    }

    [Theory]
    [InlineData("01", "CBI", "AM04")]
    [InlineData("03", "LSV", "MD01")]
    [InlineData("", "ISO", "NARR")]
    [InlineData("zz99", "ISO", "ZZ99")]
    public void Reasons_AreTranslatedToIso(string code, string source, string expected) =>
        Assert.Equal(expected, ReturnReasonCatalog.ToIso(code, source));

    [Fact]
    public void BatchStatus_FollowsTheReceivables()
    {
        static CollectionRemittanceItem Item(string status) => new() { Status = status };

        Assert.Equal("X", BatchClosing.StatusOf("X", [Item(CollectionItemStatuses.Presented)]));
        Assert.Equal(CollectionBatchStatuses.PartiallySettled, BatchClosing.StatusOf("X", [Item(CollectionItemStatuses.Pending), Item(CollectionItemStatuses.Collected)]));
        Assert.Equal(CollectionBatchStatuses.ClosedWithUnpaids, BatchClosing.StatusOf("X", [Item(CollectionItemStatuses.Recalled)]));
        Assert.Equal(CollectionBatchStatuses.Settled, BatchClosing.StatusOf("X", [Item(CollectionItemStatuses.Collected)]));
    }

    private static RemittanceContext Context(string type, string iban = ItIban) => new()
    {
        BatchType = type,
        AccountingMode = AccountingModes.AfterCollection,
        BatchNumber = 7,
        RemittanceDate = Day,
        ExecutionDate = Day.AddDays(5),
        Currency = "EUR",
        CreditorName = "Società Ùno",
        CreditorIban = iban,
        CreditorIdentifier = "IT58ZZZ12345678901",
        BankName = "Banca",
        GeneratedAt = new DateTime(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc),
        AdvancePercentage = 80m,
        AdvanceAmount = 80m,
    };

    private static RemittanceLine Line() => new()
    {
        EndToEndId = "0007000001",
        Amount = 100.5m,
        DueDate = Day.AddDays(30),
        DebtorName = "Cliente",
        InvoiceNumber = "INV-1",
        InvoiceDate = Day,
        DebtorFiscalId = "IT01234567890",
        DebtorIban = ItIban,
        DebtorAbi = "05428",
        DebtorCab = "11101",
        MandateReference = "MND-1",
        MandateSignedAt = Day,
        SequenceType = MandateSequenceTypes.First,
        Scheme = MandateSchemes.SepaCore,
    };
}
