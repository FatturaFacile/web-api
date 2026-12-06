// <copyright file="CamtCreditParserTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.PaymentImports;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.Sales.PaymentImports;

public sealed class CamtCreditParserTests
{
    [Fact]
    public void Parse_RequiresTheContent() =>
        Assert.Throws<ArgumentNullException>(() => CamtCreditParser.Parse(null!));

    [Theory]
    [InlineData("not xml")]
    [InlineData("<Document><Other/></Document>")]
    [InlineData("<!DOCTYPE d [<!ENTITY x \"y\">]><Document><Ntry/></Document>")]
    public void Parse_RefusesAFileThatIsNotAStatement(string content)
    {
        var error = Assert.Throws<BusinessRuleViolationException>(() => CamtCreditParser.Parse(content));

        Assert.Equal(CamtCreditParser.InvalidFileCode, error.Code);
    }

    [Fact]
    public void Parse_ReadsAStructuredCredit()
    {
        const string details = "<NtryDtls><TxDtls>"
            + "<Refs><AcctSvcrRef>BANKREF</AcctSvcrRef></Refs>"
            + "<RltdPties><Dbtr><Nm>Acme SA</Nm></Dbtr></RltdPties>"
            + "<RmtInf><Strd><CdtrRefInf><Tp><CdOrPrtry><Prtry>QRR</Prtry></CdOrPrtry></Tp><Ref>21 00000 00003</Ref></CdtrRefInf></Strd><Ustrd>Invoice INV-1</Ustrd></RmtInf>"
            + "</TxDtls></NtryDtls>";
        var xml = Statement(Entry(
            amount: "150.505",
            booking: "<BookgDt><Dt>2026-03-04</Dt></BookgDt>",
            details: details,
            extra: "<Chrgs><TtlChrgsAndTaxAmt Ccy=\"CHF\">1.234</TtlChrgsAndTaxAmt></Chrgs>"));

        var credit = Assert.Single(CamtCreditParser.Parse(xml));

        Assert.Equal((new DateOnly(2026, 3, 4), 150.51m, "CHF"), (credit.BookingDate!.Value, credit.Amount, credit.Currency));
        Assert.Equal(("BANKREF", "2100000000003", "Invoice INV-1", "Acme SA"), (credit.EntryReference, credit.Reference, credit.RemittanceInfo, credit.DebtorName));
        Assert.Equal((1.23m, "qr"), (credit.FeeAmount, credit.ReferenceType));
        Assert.Equal(64, credit.Hash.Length);
    }

    [Fact]
    public void Parse_SkipsDebitsAndReversals()
    {
        var xml = Statement(
            Entry(indicator: "DBIT"),
            Entry(extra: "<RvslInd>true</RvslInd>"),
            Entry(amount: "7"));

        var credit = Assert.Single(CamtCreditParser.Parse(xml));

        Assert.Equal(7m, credit.Amount);
    }

    [Fact]
    public void Parse_UsesTheDefaultsWhenTheEntryHasNoDetails()
    {
        const string xml = "<Document><Ntry><CdtDbtInd>CRDT</CdtDbtInd><Amt>12</Amt><ValDt><Dt>2026-05-06</Dt></ValDt><AcctSvcrRef>X</AcctSvcrRef></Ntry></Document>";

        var credit = Assert.Single(CamtCreditParser.Parse(xml));

        Assert.Equal((new DateOnly(2026, 5, 6), 12m, "CHF", "X"), (credit.BookingDate!.Value, credit.Amount, credit.Currency, credit.EntryReference));
        Assert.Null(credit.Reference);
        Assert.Null(credit.RemittanceInfo);
        Assert.Null(credit.DebtorName);
        Assert.Equal(0m, credit.FeeAmount);
        Assert.Null(credit.ReferenceType);
    }

    [Fact]
    public void Parse_ReadsTheDateTimeAndToleratesAnUnreadableDateOrAmount()
    {
        const string withTime = "<Document><Ntry><CdtDbtInd>CRDT</CdtDbtInd><Amt Ccy=\"EUR\">1</Amt><BookgDt><DtTm>2026-01-02T10:00:00</DtTm></BookgDt></Ntry></Document>";
        const string broken = "<Document><Ntry><CdtDbtInd>CRDT</CdtDbtInd><Amt>abc</Amt><BookgDt><Dt>garbage</Dt></BookgDt></Ntry></Document>";

        var first = Assert.Single(CamtCreditParser.Parse(withTime));
        var second = Assert.Single(CamtCreditParser.Parse(broken));

        Assert.Equal((new DateOnly(2026, 1, 2), "EUR"), (first.BookingDate!.Value, first.Currency));
        Assert.Null(second.BookingDate);
        Assert.Equal(0m, second.Amount);
    }

    [Fact]
    public void Parse_SplitsABatchIntoOneCreditPerTransaction()
    {
        const string details = "<NtryDtls>"
            + "<TxDtls><AmtDtls><TxAmt><Amt Ccy=\"EUR\">10</Amt></TxAmt></AmtDtls><RmtInf><Ustrd>A</Ustrd><Ustrd>B</Ustrd></RmtInf><Chrgs><Rcrd><Amt>0.5</Amt></Rcrd><Rcrd><Amt>0.25</Amt></Rcrd></Chrgs></TxDtls>"
            + "<TxDtls><Amt>20</Amt><RltdPties><Dbtr><Pty><Nm>Bob</Nm></Pty></Dbtr></RltdPties></TxDtls>"
            + "<TxDtls/>"
            + "</NtryDtls>";
        var xml = Statement(Entry(
            amount: "30",
            details: details,
            extra: "<Chrgs><TtlChrgsAndTaxAmt>9</TtlChrgsAndTaxAmt></Chrgs>"));

        var credits = CamtCreditParser.Parse(xml);

        Assert.Equal(3, credits.Count);
        Assert.Equal((10m, "EUR", "A B", 0.75m), (credits[0].Amount, credits[0].Currency, credits[0].RemittanceInfo, credits[0].FeeAmount));
        Assert.Equal((20m, "Bob", 0m), (credits[1].Amount, credits[1].DebtorName, credits[1].FeeAmount));
        Assert.Equal(30m, credits[2].Amount);
        Assert.Equal(3, credits.Select(c => c.Hash).Distinct().Count());
    }

    [Fact]
    public void Parse_FallsBackToTheEntryChargesForASingleTransaction()
    {
        var xml = Statement(Entry(
            details: "<NtryDtls><TxDtls/></NtryDtls>",
            extra: "<Chrgs><TtlChrgsAndTaxAmt>2</TtlChrgsAndTaxAmt></Chrgs>"));

        Assert.Equal(2m, Assert.Single(CamtCreditParser.Parse(xml)).FeeAmount);
    }

    [Theory]
    [InlineData("<Prtry>ISR</Prtry>", "pvr")]
    [InlineData("<Cd>SCOR</Cd>", "scor")]
    [InlineData("", "other")]
    public void Parse_ClassifiesTheReference(string type, string expected)
    {
        var tp = type.Length == 0 ? string.Empty : $"<Tp><CdOrPrtry>{type}</CdOrPrtry></Tp>";
        var xml = Statement(Entry(details: $"<NtryDtls><TxDtls><RmtInf><Strd><CdtrRefInf>{tp}<Ref>123</Ref></CdtrRefInf></Strd></RmtInf></TxDtls></NtryDtls>"));

        Assert.Equal(expected, Assert.Single(CamtCreditParser.Parse(xml)).ReferenceType);
    }

    [Fact]
    public void Parse_TreatsAnRfReferenceAsACreditorReference()
    {
        var xml = Statement(Entry(details: "<NtryDtls><TxDtls><RmtInf><Strd><CdtrRefInf><Ref>RF18 5390</Ref></CdtrRefInf></Strd></RmtInf></TxDtls></NtryDtls>"));

        var credit = Assert.Single(CamtCreditParser.Parse(xml));

        Assert.Equal(("RF185390", "scor"), (credit.Reference, credit.ReferenceType));
    }

    [Fact]
    public void Parse_CutsTheLongTexts()
    {
        var longText = new string('x', 700);
        var xml = Statement(Entry(details: $"<NtryDtls><TxDtls><Refs><AcctSvcrRef>{longText}</AcctSvcrRef></Refs><RmtInf><Ustrd>{longText}</Ustrd></RmtInf></TxDtls></NtryDtls>"));

        var credit = Assert.Single(CamtCreditParser.Parse(xml));

        Assert.Equal((100, 500), (credit.EntryReference!.Length, credit.RemittanceInfo!.Length));
    }

    [Fact]
    public void Parse_GivesTheSameHashToTheSameCredit() =>
        Assert.Equal(
            CamtCreditParser.Parse(Statement(Entry(amount: "5")))[0].Hash,
            CamtCreditParser.Parse(Statement(Entry(amount: "5")))[0].Hash);

    private static string Statement(params string[] entries) =>
        $"<Document xmlns=\"urn:iso:std:iso:20022:tech:xsd:camt.053.001.04\"><BkToCstmrStmt><Stmt>{string.Concat(entries)}</Stmt></BkToCstmrStmt></Document>";

    private static string Entry(string indicator = "CRDT", string amount = "10", string booking = "", string details = "", string extra = "") =>
        $"<Ntry><Amt Ccy=\"CHF\">{amount}</Amt><CdtDbtInd>{indicator}</CdtDbtInd>{booking}{extra}{details}</Ntry>";
}
