// <copyright file="CamtStatementReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Banking.Statements;

public sealed class CamtStatementReaderTests
{
    private const string Iban = "CH93 0076 2011 6238 5295 7";

    [Fact]
    public void Parse_ReadsAStatementWithItsBalancesAndEntries()
    {
        var xml = BankingHarness.Camt(Iban, BankingHarness.Entry("CRDT", "60.00", "Payment INV-1"), BankingHarness.Entry("DBIT", "12.50", "Fee", "REF-2"));

        var parsed = CamtStatementReader.Parse(xml);

        Assert.Equal((BankingVocabulary.Camt053, "CH9300762011623852957", "EUR", new DateOnly(2026, 7, 5)), (parsed.SourceFormat, parsed.AccountIban, parsed.Currency, parsed.StatementDate));
        Assert.Equal((100m, 150m), (parsed.OpeningBalance, parsed.ClosingBalance));
        Assert.Equal(2, parsed.Lines.Count);
        Assert.Equal((BankingVocabulary.Credit, 60m, "Payment INV-1", "REF-1"), (parsed.Lines[0].Direction, parsed.Lines[0].Amount, parsed.Lines[0].Description, parsed.Lines[0].EntryReference));
        Assert.Equal((BankingVocabulary.Debit, 12.5m), (parsed.Lines[1].Direction, parsed.Lines[1].Amount));
        Assert.NotEqual(parsed.Lines[0].DedupeKey, parsed.Lines[1].DedupeKey);
    }

    [Fact]
    public void Parse_TreatsADebitBalanceAsNegativeAndReadsTheNotificationFormat()
    {
        const string xml = "<Document><BkToCstmrDbtCdtNtfctn><Ntfctn><CreDtTm>2026-07-06T10:00:00</CreDtTm><Acct><Id><Othr><Id>ACC-1</Id></Othr></Id></Acct>"
            + "<Bal><Tp><CdOrPrtry><Cd>PRCD</Cd></CdOrPrtry></Tp><Amt>10</Amt><CdtDbtInd>DBIT</CdtDbtInd></Bal>"
            + "<Bal><Tp><CdOrPrtry><Cd>CLAV</Cd></CdOrPrtry></Tp><Amt>5</Amt><CdtDbtInd>CRDT</CdtDbtInd></Bal>"
            + "<Ntry><Amt Ccy=\"CHF\">5</Amt><CdtDbtInd>CRDT</CdtDbtInd><AddtlNtryInf>Direct info</AddtlNtryInf></Ntry>"
            + "</Ntfctn></BkToCstmrDbtCdtNtfctn></Document>";

        var parsed = CamtStatementReader.Parse(xml);

        Assert.Equal((BankingVocabulary.Camt054, "ACC-1", "CHF", new DateOnly(2026, 7, 6)), (parsed.SourceFormat, parsed.AccountIban, parsed.Currency, parsed.StatementDate));
        Assert.Equal((-10m, 5m), (parsed.OpeningBalance, parsed.ClosingBalance));
        Assert.Equal("Direct info", Assert.Single(parsed.Lines).Description);
    }

    [Fact]
    public void Parse_FallsBackToTheBookingDateOfAnEntryForTheStatementDate()
    {
        const string xml = "<Document><Stmt><Acct><Id><IBAN>CH93</IBAN></Id></Acct>"
            + "<Ntry><Amt>5</Amt><CdtDbtInd>CRDT</CdtDbtInd><BookgDt><DtTm>2026-07-08T00:00:00</DtTm></BookgDt><ValDt><Dt>2026-07-09</Dt></ValDt></Ntry></Stmt></Document>";

        var parsed = CamtStatementReader.Parse(xml);

        Assert.Equal(new DateOnly(2026, 7, 8), parsed.StatementDate);
        Assert.Equal("EUR", parsed.Currency);
        Assert.Null(parsed.OpeningBalance);
        Assert.Equal(new DateOnly(2026, 7, 9), parsed.Lines[0].ValueDate);
    }

    [Fact]
    public void Parse_UsesTheToDateAndTheCreationDateWhenThereIsNoClosingBalanceDate()
    {
        const string withRange = "<Document><Stmt><FrToDt><ToDtTm>2026-07-10T00:00:00</ToDtTm></FrToDt><Acct><Id><IBAN>CH93</IBAN></Id></Acct><Ntry><Amt>5</Amt></Ntry></Stmt></Document>";

        Assert.Equal(new DateOnly(2026, 7, 10), CamtStatementReader.Parse(withRange).StatementDate);
    }

    [Fact]
    public void Parse_SplitsAnEntryWithSeveralTransactionDetailsAndReadsTheirParties()
    {
        const string xml = "<Document><Stmt><CreDtTm>2026-07-05</CreDtTm><Acct><Id><IBAN>CH93</IBAN></Id></Acct>"
            + "<Ntry><Amt Ccy=\"EUR\">30</Amt><CdtDbtInd>DBIT</CdtDbtInd><BookgDt><Dt>2026-07-05</Dt></BookgDt><NtryDtls>"
            + "<TxDtls><Refs><EndToEndId>E2E-1</EndToEndId></Refs><AmtDtls><TxAmt><Amt Ccy=\"EUR\">10</Amt></TxAmt></AmtDtls>"
            + "<Chrgs><TtlChrgsAndTaxAmt>1.5</TtlChrgsAndTaxAmt></Chrgs>"
            + "<RltdPties><Cdtr><Nm>Acme</Nm></Cdtr><CdtrAcct><Id><IBAN>CH11</IBAN></Id></CdtrAcct></RltdPties>"
            + "<RmtInf><Strd><CdtrRefInf><Ref>RF18 5390</Ref></CdtrRefInf></Strd><Ustrd>First</Ustrd><Ustrd>part</Ustrd></RmtInf></TxDtls>"
            + "<TxDtls><Refs><EndToEndId>NOTPROVIDED</EndToEndId></Refs><Amt Ccy=\"EUR\">20</Amt>"
            + "<Chrgs><Rcrd><Amt>0.5</Amt></Rcrd><Rcrd><Amt>0.25</Amt></Rcrd></Chrgs>"
            + "<RltdPties><Cdtr><Pty><Nm>Beta</Nm></Pty></Cdtr></RltdPties></TxDtls>"
            + "</NtryDtls></Ntry></Stmt></Document>";

        var parsed = CamtStatementReader.Parse(xml);

        Assert.Equal(2, parsed.Lines.Count);
        var first = parsed.Lines[0];
        Assert.Equal((10m, 1.5m, "E2E-1", "RF185390", "First part", "Acme", "CH11"), (first.Amount, first.FeeAmount, first.Reference, first.QrReference, first.Description, first.CounterpartName, first.CounterpartIban));
        var second = parsed.Lines[1];
        Assert.Equal((20m, 0.75m, null, "Beta"), (second.Amount, second.FeeAmount, second.Reference, second.CounterpartName));
    }

    [Fact]
    public void Parse_TakesTheChargesOfTheEntryWhenTheSingleDetailHasNone()
    {
        const string xml = "<Document><Stmt><CreDtTm>2026-07-05</CreDtTm><Acct><Id><IBAN>CH93</IBAN></Id></Acct>"
            + "<Ntry><Amt>30</Amt><CdtDbtInd>CRDT</CdtDbtInd><Chrgs><TtlChrgsAndTaxAmt>2</TtlChrgsAndTaxAmt></Chrgs><AcctSvcrRef>ENTRY-1</AcctSvcrRef>"
            + "<NtryDtls><TxDtls><RmtInf><Ustrd>Info</Ustrd></RmtInf></TxDtls></NtryDtls></Ntry></Stmt></Document>";

        var line = Assert.Single(CamtStatementReader.Parse(xml).Lines);

        Assert.Equal((2m, "ENTRY-1"), (line.FeeAmount, line.EntryReference));
    }

    [Fact]
    public void Parse_SkipsReversalsAndEntriesWithoutAnAmount()
    {
        const string xml = "<Document><Stmt><CreDtTm>2026-07-05</CreDtTm><Acct><Id><IBAN>CH93</IBAN></Id></Acct>"
            + "<Ntry><Amt>5</Amt><RvslInd>true</RvslInd></Ntry><Ntry><Amt>0</Amt></Ntry><Ntry><Amt>7</Amt><RvslInd>false</RvslInd></Ntry></Stmt></Document>";

        var line = Assert.Single(CamtStatementReader.Parse(xml).Lines);

        Assert.Equal(7m, line.Amount);
        Assert.Null(line.Description);
    }

    [Theory]
    [InlineData("<not-xml")]
    [InlineData("<Document><Other/></Document>")]
    [InlineData("<Document><Stmt><Acct><Id/></Acct><Ntry><Amt>5</Amt></Ntry></Stmt></Document>")]
    [InlineData("<Document><Stmt><Acct><Id><IBAN>CH93</IBAN></Id></Acct></Stmt></Document>")]
    [InlineData("<Document><Stmt><Acct><Id><IBAN>CH93</IBAN></Id></Acct><Ntry><Amt>5</Amt></Ntry></Stmt></Document>")]
    public void Parse_RejectsAFileThatIsNotAUsableStatement(string xml)
    {
        var error = Assert.Throws<BusinessRuleViolationException>(() => CamtStatementReader.Parse(xml));

        Assert.Equal(CamtXml.InvalidFileCode, error.Code);
    }

    [Fact]
    public void Parse_RejectsNull() => Assert.Throws<ArgumentNullException>(() => CamtStatementReader.Parse(null!));
}
