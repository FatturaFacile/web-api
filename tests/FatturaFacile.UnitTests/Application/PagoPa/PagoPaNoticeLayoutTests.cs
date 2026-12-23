// <copyright file="PagoPaNoticeLayoutTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PagoPa;
using FatturaFacile.Domain.PagoPaEbillHub;

namespace FatturaFacile.UnitTests.Application.PagoPa;

/// <summary>The text of a payment notice.</summary>
public sealed class PagoPaNoticeLayoutTests
{
    /// <summary>A notice of a single payment shows the creditor, the debtor, the amount, the notice number in groups and the QR code.</summary>
    [Fact]
    public void Lines_ShowTheSinglePayment()
    {
        var lines = PagoPaNoticeLayout.Lines(Config(cbill: "ABC123"), Position(), []);

        Assert.Contains("Ente creditore: Comune di Test", lines);
        Assert.Contains("Codice CBILL: ABC123", lines);
        Assert.Contains("Intestatario: Mario Rossi", lines);
        Assert.Contains("Codice fiscale intestatario: RSSMRA80A01H501U", lines);
        Assert.Contains("Causale: Rent", lines);
        Assert.Contains("Importo: EUR 122.00 entro il 31/07/2026", lines);
        Assert.Contains("Codice avviso: 3010 0000 0000 0001 41", lines);
        Assert.Contains("IUV: 000000000000141", lines);
        Assert.Contains("QR code: PAGOPA|002|301000000000000141|12345678901|12200", lines);
    }

    /// <summary>A notice of a plan shows every installment, and what is not known is left out.</summary>
    [Fact]
    public void Lines_ShowTheInstallmentsOfAPlan()
    {
        var position = Position();
        position.Causale = null;
        position.DebtorFiscalCode = null;
        PagoPaInstallment[] plan =
        [
            new() { InstallmentNumber = 1, Iuv = "I1", NoticeNumber = "301000000000000001", AmountCents = 4000, DueDate = new DateOnly(2026, 7, 31) },
            new() { InstallmentNumber = 2, Iuv = "I2", NoticeNumber = "301000000000000002", AmountCents = 8200, DueDate = new DateOnly(2026, 8, 31) },
        ];

        var lines = PagoPaNoticeLayout.Lines(Config(cbill: null), position, plan);

        Assert.DoesNotContain(lines, line => line.StartsWith("Codice CBILL", StringComparison.Ordinal));
        Assert.DoesNotContain(lines, line => line.StartsWith("Codice fiscale intestatario", StringComparison.Ordinal));
        Assert.Contains("Causale: -", lines);
        Assert.Contains("Rata 1: EUR 40.00 entro il 31/07/2026", lines);
        Assert.Contains("Rata 2: EUR 82.00 entro il 31/08/2026", lines);
        Assert.Contains("IUV: I2", lines);
    }

    /// <summary>The number of a notice is grouped by four digits, and the arguments are checked.</summary>
    [Fact]
    public void Grouped_AndArguments()
    {
        Assert.Equal("3010 0000 0000 0001 41", PagoPaNoticeLayout.Grouped("301000000000000141"));
        Assert.Equal("123", PagoPaNoticeLayout.Grouped("123"));
        Assert.Throws<ArgumentNullException>(() => PagoPaNoticeLayout.Grouped(null!));
        Assert.Throws<ArgumentNullException>(() => PagoPaNoticeLayout.Lines(null!, Position(), []));
        Assert.Throws<ArgumentNullException>(() => PagoPaNoticeLayout.Lines(Config(null), null!, []));
        Assert.Throws<ArgumentNullException>(() => PagoPaNoticeLayout.Lines(Config(null), Position(), null!));
    }

    private static PagoPaIntermediaryConfig Config(string? cbill) =>
        new() { CreditorName = "Comune di Test", CreditorFiscalCode = "12345678901", CbillCode = cbill };

    private static PagoPaDebtPosition Position() => new()
    {
        DebtorFullName = "Mario Rossi",
        DebtorFiscalCode = "RSSMRA80A01H501U",
        Causale = "Rent",
        Iuv = "000000000000141",
        NoticeNumber = "301000000000000141",
        AmountCents = 12200,
        DueDate = new DateOnly(2026, 7, 31),
    };
}
