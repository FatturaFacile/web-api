// <copyright file="ToolCamtTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable MA0136 // Raw XML literals read better on several lines.

using FatturaFacile.Application.Tools.CamtStatement;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The account statement reader.</summary>
public sealed class ToolCamtTests
{
    /// <summary>The header, the balances and a single transaction are read.</summary>
    [Fact]
    public void Read_ShowsTheStatementAndItsMovement()
    {
        const string detail = """
            <TxDtls><Refs><AcctSvcrRef>T1</AcctSvcrRef></Refs>
              <AmtDtls><InstdAmt><Amt Ccy="EUR">210.00</Amt></InstdAmt></AmtDtls>
              <RltdPties><Dbtr><Nm>Rossi SA</Nm></Dbtr><DbtrAcct><Id><IBAN>CH44 3199 9123 0008 8901 2</IBAN></Id></DbtrAcct></RltdPties>
              <RmtInf><Ustrd>Invoice 7</Ustrd><Strd><CdtrRefInf><Ref>rf18 5390 0754 7034</Ref></CdtrRefInf></Strd></RmtInf>
              <AddtlTxInf>Thank you</AddtlTxInf></TxDtls>
            """;

        var view = CamtViewReader.Read([CamtSamples.File(CamtSamples.Statement(CamtSamples.Entry("200.00", details: detail)), @"C:\bank\march.xml")]);

        var statement = Assert.Single(view.Statements);
        Assert.Equal(("march.xml", "camt.053", "S-1", CamtSamples.Account, "CHF"), (statement.FileName, statement.Kind, statement.Id, statement.Account, statement.Currency));
        Assert.Equal(("Test SA", "TESTCHZZ"), (statement.Owner, statement.Bank));
        Assert.Equal((-100m, 50m), (statement.Opening!.Amount, statement.Closing!.Amount));
        Assert.Equal((new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31)), (statement.From, statement.To));
        var movement = Assert.Single(view.Movements);
        Assert.Equal(200m, movement.Amount);
        Assert.Equal(CamtMovementStatuses.Booked, movement.Status);
        Assert.Equal(("Rossi SA", "CH4431999123000889012"), (movement.Counterparty, movement.CounterpartyIban));
        Assert.Equal("Invoice 7 · Thank you", movement.Description);
        Assert.Equal(("RF18539007547034", "T1"), (movement.Reference, movement.BankReference));
        Assert.Equal((210m, "EUR"), (movement.OriginalAmount, movement.OriginalCurrency));
        Assert.Equal(0, view.SkippedFiles);
    }

    /// <summary>A batch is split only when its transactions add up to the booked amount.</summary>
    /// <param name="second">The amount of the second transaction.</param>
    /// <param name="currency">Its currency.</param>
    /// <param name="rows">The expected number of movements.</param>
    [Theory]
    [InlineData("40.00", "CHF", 2)]
    [InlineData("39.00", "CHF", 1)]
    [InlineData("40.00", "EUR", 1)]
    public void Read_NeverOverwritesTheBookedAmount(string second, string currency, int rows)
    {
        var details = $"""<TxDtls><Amt Ccy="CHF">60.00</Amt></TxDtls><TxDtls><Amt Ccy="{currency}">{second}</Amt></TxDtls>""";

        var view = CamtViewReader.Read([CamtSamples.File(CamtSamples.Statement(CamtSamples.Entry("100.00", "DBIT", details)))]);

        Assert.Equal(rows, view.Movements.Count);
        Assert.Equal(-100m, view.Movements.Sum(m => m.Amount));
        Assert.All(view.Movements, m => Assert.Equal((2, "CHF"), (m.Batch, m.Currency)));
    }

    /// <summary>Pending entries and reversals are marked, and movements are in date order.</summary>
    [Fact]
    public void Read_MarksPendingEntriesAndReversals()
    {
        var reversal = CamtSamples.Entry("10.00", details: "<TxDtls><RltdPties><Dbtr><Nm>Payer</Nm></Dbtr><Cdtr><Nm>Payee</Nm></Cdtr></RltdPties></TxDtls>", date: "2026-03-09")
            .Replace("<Sts>", "<RvslInd>true</RvslInd><Sts>", StringComparison.Ordinal);
        var entries = reversal + CamtSamples.Entry("5.00", status: "PDNG", date: "2026-03-03") + CamtSamples.Entry("1.00", status: "INFO", date: "2026-03-04");

        var view = CamtViewReader.Read([CamtSamples.File(CamtSamples.Statement(entries, "BkToCstmrAcctRpt", "Rpt"))]);

        Assert.Equal("camt.052", view.Statements[0].Kind);
        Assert.Equal([CamtMovementStatuses.Pending, CamtMovementStatuses.Info, CamtMovementStatuses.Booked], view.Movements.Select(m => m.Status));
        Assert.Equal([1, 2, 0], view.Movements.Select(m => m.Row));
        Assert.True(view.Movements[2].Reversal);
        Assert.Equal("Payee", view.Movements[2].Counterparty);
        Assert.Equal("Entry text", view.Movements[0].Description);
    }

    /// <summary>A thousands separator or a decimal comma is refused instead of being read as another amount.</summary>
    /// <param name="amount">The written amount.</param>
    [Theory]
    [InlineData("1.234,50")]
    [InlineData("1,234.50")]
    [InlineData("1234,50")]
    [InlineData("-5")]
    public void Read_RefusesAmountsThatAreNotXmlDecimals(string amount)
    {
        var file = CamtSamples.File(CamtSamples.Statement(CamtSamples.Entry(amount)));

        var refused = Assert.Throws<BusinessRuleViolationException>(() => CamtViewReader.Read([file]));

        Assert.Equal(CamtErrors.UnreadableCode, refused.Code);
    }

    /// <summary>Entity declarations, other messages and broken XML are refused.</summary>
    /// <param name="content">The document.</param>
    /// <param name="code">The expected code.</param>
    [Theory]
    [InlineData("<!DOCTYPE Document [<!ENTITY a \"aaaa\">]><Document>&a;</Document>", CamtErrors.UnreadableCode)]
    [InlineData("<Document", CamtErrors.UnreadableCode)]
    [InlineData("<Other/>", CamtErrors.UnsupportedCode)]
    [InlineData("<Document><CstmrCdtTrfInitn/></Document>", CamtErrors.UnsupportedCode)]
    public void Read_RefusesOtherDocuments(string content, string code)
    {
        var refused = Assert.Throws<BusinessRuleViolationException>(() => CamtViewReader.Read([CamtSamples.File(content)]));

        Assert.Equal(code, refused.Code);
    }

    /// <summary>An archive is opened and its unreadable documents are counted.</summary>
    [Fact]
    public void Read_OpensArchives()
    {
        var good = CamtSamples.Statement(CamtSamples.Entry("1.00"), "BkToCstmrDbtCdtNtfctn", "Ntfctn");

        var view = CamtViewReader.Read([CamtSamples.Zip(("in/a.xml", good), ("b.xml", "<broken"), ("notes.txt", "x"), ("__MACOSX/c.xml", "x"))]);

        Assert.Equal(("statements.zip/a.xml", "camt.054"), (view.Statements[0].FileName, view.Statements[0].Kind));
        Assert.Equal(1, view.SkippedFiles);
        Assert.Single(view.Movements);
    }

    /// <summary>Empty, damaged and oversized inputs are refused.</summary>
    [Fact]
    public void Read_RefusesBadArchivesAndLargeFiles()
    {
        var empty = Assert.Throws<BusinessRuleViolationException>(() => CamtViewReader.Read([CamtSamples.Zip(("a.txt", "x"))]));
        var damaged = Assert.Throws<BusinessRuleViolationException>(() => CamtViewReader.Read([new CamtFile("a.zip", new byte[] { 0x50, 0x4B, 0x03, 0x04, 0x00 })]));
        var large = Assert.Throws<BusinessRuleViolationException>(() => CamtViewReader.Read([new CamtFile("a.xml", new byte[CamtLimits.MaxXmlBytes + 1])]));
        var bomb = Assert.Throws<BusinessRuleViolationException>(() => CamtViewReader.Read([CamtSamples.Zip(("a.xml", new string(' ', CamtLimits.MaxXmlBytes + 1)))]));

        Assert.Equal("camt_zip_empty", empty.Code);
        Assert.Equal("camt_zip_invalid", damaged.Code);
        Assert.Equal("camt_too_large", large.Code);
        Assert.Equal("camt_too_large", bomb.Code);
    }

    /// <summary>The number and the size of the files are limited.</summary>
    [Fact]
    public void Validator_LimitsTheFiles()
    {
        var validator = new ReadCamtFilesQueryValidator();
        var file = CamtSamples.File("<a/>");

        Assert.True(validator.Validate(new ReadCamtFilesQuery([file])).IsValid);
        Assert.False(validator.Validate(new ReadCamtFilesQuery([])).IsValid);
        Assert.False(validator.Validate(new ReadCamtFilesQuery([.. Enumerable.Repeat(file, CamtLimits.MaxFiles + 1)])).IsValid);
        Assert.False(validator.Validate(new ReadCamtFilesQuery([new CamtFile("a.xml", new byte[CamtLimits.MaxUploadBytes + 1])])).IsValid);
    }
}
