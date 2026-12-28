// <copyright file="FiscalComplianceRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Infrastructure.FiscalPrinters;

namespace FatturaFacile.UnitTests.FiscalPrinters;

/// <summary>The Italian and Swiss receipt rules and the driver dialects.</summary>
public sealed class FiscalComplianceRulesTests
{
    /// <summary>An Italian sale gets departments, VAT totals and a tender split.</summary>
    [Fact]
    public void Prepare_Italian_AssignsDepartmentsAndTender()
    {
        var draft = Sale(new ReceiptLine("Coffee", 2m, 10m, 22m), new ReceiptLine("Book", 1m, 5m, 0m)) with { ElectronicAmount = 10m, LotteryCode = "ABCD1234" };

        var receipt = FiscalComplianceRules.Prepare(draft, Italian());

        Assert.Equal(29.40m, receipt.TotalAmount);
        Assert.Equal(19.40m, receipt.CashAmount);
        Assert.Equal([1, 8], receipt.LineDepartments);
        Assert.Equal("N4", receipt.VatBreakdown[1].Nature);
    }

    /// <summary>Swiss cash is rounded to 5 Rappen.</summary>
    [Fact]
    public void Prepare_Swiss_RoundsCash()
    {
        var receipt = FiscalComplianceRules.Prepare(Sale(new ReceiptLine("Tea", 1m, 11.41m, 8.1m)), Swiss());

        Assert.Equal(12.33m, receipt.TotalAmount);
        Assert.Equal(12.35m, receipt.CashAmount);
        Assert.Equal(0.02m, receipt.CashRoundingDelta);
    }

    /// <summary>Broken rules name their field.</summary>
    [Fact]
    public void Prepare_RejectsBrokenRules()
    {
        var line = new ReceiptLine("Coffee", 1m, 1m, 22m);

        Assert.Equal("lottery_code", Field(Sale(line) with { LotteryCode = "ABCD1234" }, Italian()));
        Assert.Equal("cash_amount", Field(Sale(line) with { CashAmount = 100m }, Italian()));
        Assert.Equal("lines", Field(Sale(), Italian()));
        Assert.Equal("lines", Field(Sale(line), Swiss()));
        Assert.Equal("original_emission_id", Field(Sale(line) with { DocumentType = FiscalDocumentTypes.VoidReceipt }, Italian()));
    }

    /// <summary>The UID check digit is verified.</summary>
    [Fact]
    public void SwissUid_ChecksTheDigit()
    {
        Assert.Equal("CHE-116.281.710 MWST", SwissUidMwst.Normalize("che-116.281.710"));
        Assert.Null(SwissUidMwst.Normalize("CHE-116.281.711"));
    }

    /// <summary>Unreadable answers are reported as unknown, never as refused.</summary>
    [Fact]
    public void Builders_TellUnknownFromRefused()
    {
        var epson = new EpsonFiscalXmlBuilder();
        var swiss = new SwissEscPosBuilder();
        var cloud = new AdeCloudProtocolBuilder();

        Assert.False(epson.ParseReceiptResponse("<html").Understood);
        Assert.False(cloud.ParseReceiptResponse("[]").Understood);
        Assert.False(swiss.ParseReceiptResponse("noise").Understood);
        Assert.False(epson.ParseReceiptResponse("<response success=\"false\"/>").Accepted);
        Assert.True(swiss.ParseReceiptResponse(string.Empty).Accepted);
        Assert.Equal(3, epson.ParseReceiptResponse(epson.SimulateReceiptResponse(2, 3)).ProgressiveNumber);
        Assert.Equal(2, cloud.ParseReceiptResponse(cloud.SimulateReceiptResponse(2, 3)).ZClosureNumber);
    }

    private static ReceiptDraft Sale(params ReceiptLine[] lines) => new(FiscalDocumentTypes.SaleReceipt, lines);

    private static FiscalPrinterDevice Italian() => new() { CountryCode = "IT", DriverProtocol = FiscalDriverProtocols.EpsonFiscalXml, MatricolaRt = "99IEC000123" };

    private static FiscalPrinterDevice Swiss() => new() { CountryCode = "CH", DriverProtocol = FiscalDriverProtocols.SwissEscPos, UidMwst = "CHE-116.281.710 MWST" };

    private static string Field(ReceiptDraft draft, FiscalPrinterDevice device) =>
        Assert.Throws<FieldRuleViolationException>(() => FiscalComplianceRules.Prepare(draft, device)).Field;
}
