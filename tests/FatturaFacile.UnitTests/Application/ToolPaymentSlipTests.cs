// <copyright file="ToolPaymentSlipTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.Tools.PaymentSlip;
using FatturaFacile.Domain.Exceptions;
using Moq;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The Swiss QR payment slip tool.</summary>
public sealed class ToolPaymentSlipTests
{
    private const string QrIban = "CH44 3199 9123 0008 8901 2";
    private const string Iban = "CH93 0076 2011 6238 5295 7";

    /// <summary>A QR-IBAN takes a QR reference, made from the entered number or the automatic digits.</summary>
    /// <param name="entered">The reference.</param>
    /// <param name="printed">The reference as printed.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("1234", "00 00000 00000 00000 00000 12344")]
    [InlineData("21 00000 00003 13947 14300 09017", "21 00000 00003 13947 14300 09017")]
    public async Task QrIban_GetsAQrReference(string entered, string printed)
    {
        var slip = await Calculate(Input(QrIban, entered));

        Assert.Empty(slip.Issues);
        Assert.Equal("QRR", slip.ReferenceType);
        Assert.Equal(printed.Length, slip.Reference.Length);
        Assert.StartsWith(printed[..^1], slip.Reference, StringComparison.Ordinal);
        Assert.StartsWith("SPC\n", slip.Payload, StringComparison.Ordinal);
    }

    /// <summary>An ordinary IBAN takes a creditor reference in groups of four, or none.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Iban_GetsACreditorReferenceOrNone()
    {
        var made = await Calculate(Input(Iban, "INV-2026/01"));
        var typed = await Calculate(Input(Iban, "RF18 5390 0754 7034"));
        var none = await Calculate(Input(Iban, null));

        Assert.Equal("SCOR", made.ReferenceType);
        Assert.Matches("^RF[0-9]{2} INV2 0260 1$", made.Reference);
        Assert.Equal("RF18 5390 0754 7034", typed.Reference);
        Assert.Equal(("NON", string.Empty), (none.ReferenceType, none.Reference));
    }

    /// <summary>A reference is never cut or silently changed.</summary>
    /// <param name="account">The IBAN.</param>
    /// <param name="reference">The reference.</param>
    /// <param name="issue">Why it is refused.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData(QrIban, "", PaymentSlipIssues.ReferenceMissing)]
    [InlineData(QrIban, "INV-1", PaymentSlipIssues.ReferenceDigitsOnly)]
    [InlineData(QrIban, "000000000000000000000000001", PaymentSlipIssues.ReferenceInvalid)]
    [InlineData(QrIban, "1234567890123456789012345678", PaymentSlipIssues.ReferenceInvalid)]
    [InlineData(Iban, "RF00 1234", PaymentSlipIssues.ReferenceInvalid)]
    [InlineData(Iban, "210000000003139471430009017", PaymentSlipIssues.ReferenceNeedsQrIban)]
    [InlineData(Iban, "A#1", PaymentSlipIssues.ReferenceInvalid)]
    [InlineData(Iban, "--", PaymentSlipIssues.ReferenceInvalid)]
    [InlineData(Iban, "ABCDEFGHIJKLMNOPQRSTUV", PaymentSlipIssues.ReferenceTooLong)]
    public async Task References_AreRefused(string account, string reference, string issue)
    {
        var slip = await Calculate(Input(account, reference));

        Assert.Equal([issue], slip.Issues);
        Assert.Null(slip.Payload);
    }

    /// <summary>Accounts, parties, amounts and texts are checked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Input_IsChecked()
    {
        var empty = await Calculate(new PaymentSlipInput { Currency = "CHF" });
        var foreign = await Calculate(Input("DE89 3704 0044 0532 0130 00", null));
        var broken = await Calculate(new PaymentSlipInput
        {
            Creditor = new PaymentSlipPartyInput { Name = "\u4E2D", PostalCode = "6900", Town = "Lugano", Country = "1" },
            Iban = "CH00",
            Currency = "CHF",
            Amount = 0.001m,
            Debtor = new PaymentSlipPartyInput { Name = "Anna" },
            Message = new string('\u20AC', 60),
        });

        Assert.Equal([PaymentSlipIssues.CreditorIncomplete, PaymentSlipIssues.IbanMissing], empty.Issues);
        Assert.Equal([PaymentSlipIssues.IbanCountry], foreign.Issues);
        Assert.Equal(
            [
                PaymentSlipIssues.CharactersUnsupported,
                PaymentSlipIssues.CountryInvalid,
                PaymentSlipIssues.DebtorIncomplete,
                PaymentSlipIssues.IbanInvalid,
                PaymentSlipIssues.AmountInvalid,
                PaymentSlipIssues.TextTooLong,
            ],
            broken.Issues);
    }

    /// <summary>The printed slip has the separation notice, the grouped reference and the country of a foreign payer.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_PrintsTheSlip()
    {
        var input = Input(Iban, "ABC12345", new PaymentSlipPartyInput { Name = "Anna", PostalCode = "20100", Town = "Milano", Country = "IT" });

        var file = await Export(input);
        var text = Encoding.Latin1.GetString(file);

        Assert.Contains("(Separate before paying in)", text, StringComparison.Ordinal);
        Assert.Matches("\\(RF[0-9]{2} ABC1 2345\\) Tj", text);
        Assert.Contains("(IT-20100 Milano)", text, StringComparison.Ordinal);
    }

    /// <summary>Long names leave the street out of the receipt and shrink the payment part.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_FitsLongTexts()
    {
        var party = new PaymentSlipPartyInput
        {
            Name = string.Join(' ', Enumerable.Repeat("Consulting", 6)),
            Street = string.Join(' ', Enumerable.Repeat("Boulevard", 7)),
            HouseNumber = "1",
            PostalCode = "6900",
            Town = "Lugano",
        };
        var input = new PaymentSlipInput
        {
            Creditor = party,
            Debtor = party,
            Iban = QrIban,
            Currency = "CHF",
            Reference = "1",
            Message = string.Join(' ', Enumerable.Repeat("message", 17)),
            Language = "de",
        };

        var text = Encoding.Latin1.GetString(await Export(input));

        // The payment part takes the smaller size; the street is printed there for both parties and left out of the receipt.
        Assert.DoesNotMatch("/F1 10 Tf [0-9. ]+Td \\(CH44", text);
        Assert.Equal(2, text.Split(" 1) Tj").Length - 1);
    }

    /// <summary>An incomplete slip is not printed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_RefusesAnIncompleteSlip() =>
        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Export(new PaymentSlipInput { Currency = "CHF" }));

    /// <summary>The queries limit lengths and codes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Queries_AreValidated()
    {
        var calculate = new CalculatePaymentSlipQueryValidator();
        var export = new ExportPaymentSlipQueryValidator();
        var valid = Input(Iban, null);

        Assert.True((await calculate.ValidateAsync(new CalculatePaymentSlipQuery(valid))).IsValid);
        Assert.True((await export.ValidateAsync(new ExportPaymentSlipQuery(valid))).IsValid);
        foreach (var bad in new[]
        {
            new PaymentSlipInput(),
            new PaymentSlipInput { Currency = "CHF", Language = "es" },
            new PaymentSlipInput { Currency = "CHF", AutoReference = "1a" },
            new PaymentSlipInput { Currency = "CHF", Message = new string('a', 141) },
            new PaymentSlipInput { Currency = "CHF", Creditor = new PaymentSlipPartyInput { Name = new string('a', 71) } },
            new PaymentSlipInput { Currency = "CHF", Debtor = new PaymentSlipPartyInput { Town = new string('a', 36) } },
        })
        {
            Assert.False((await calculate.ValidateAsync(new CalculatePaymentSlipQuery(bad))).IsValid);
        }
    }

    private static PaymentSlipInput Input(string account, string? reference, PaymentSlipPartyInput? debtor = null) => new()
    {
        Creditor = new PaymentSlipPartyInput { Name = "Test SA", PostalCode = "6900", Town = "Lugano" },
        Iban = account,
        Currency = "CHF",
        Amount = 10m,
        Debtor = debtor,
        Reference = reference,
    };

    private static Task<PaymentSlipDto> Calculate(PaymentSlipInput input) =>
        new CalculatePaymentSlipQueryHandler().Handle(new CalculatePaymentSlipQuery(input), CancellationToken.None);

    private static async Task<byte[]> Export(PaymentSlipInput input)
    {
        var encoder = new Mock<IQrCodeEncoder>();
        _ = encoder.Setup(e => e.Encode(It.IsAny<string>())).Returns(new QrCodeMatrix(2));
        var file = await new ExportPaymentSlipQueryHandler(encoder.Object).Handle(new ExportPaymentSlipQuery(input), CancellationToken.None);
        return file.Content.ToArray();
    }
}
