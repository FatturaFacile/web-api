// <copyright file="ToolBillingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.Tools;
using FatturaFacile.Application.Tools.Billing;
using FatturaFacile.Application.Tools.PaymentSlip;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The QR invoice and quote tools.</summary>
public sealed class ToolBillingTests
{
    private const string QrIban = "CH44 3199 9123 0008 8901 2";
    private const string Iban = "CH93 0076 2011 6238 5295 7";

    private static readonly PaymentSlipPartyInput Sender = new() { Name = "Test SA", Street = "Via Nassa", HouseNumber = "1", PostalCode = "6900", Town = "Lugano" };
    private static readonly PaymentSlipPartyInput Customer = new() { Name = "Anna Rossi", PostalCode = "8001", Town = "Zurich" };

    /// <summary>Lines are rounded to cents and VAT is computed on the sum of each rate.</summary>
    [Fact]
    public void Calculation_RoundsLinesAndGroupsVat()
    {
        var totals = BillingCalculation.Calculate(new BillingInput
        {
            VatEnabled = true,
            Lines =
            [
                new BillingLineInput { Quantity = 3m, UnitPrice = 0.335m, VatRate = 8.1m },
                new BillingLineInput { Quantity = 1m, UnitPrice = 100m, VatRate = 2.6m },
                new BillingLineInput { Quantity = 1m, UnitPrice = 1m, VatRate = 8.1m },
                new BillingLineInput { Description = "Text only" },
            ],
        });

        Assert.Equal([1.01m, 100m, 1m, null], totals.Amounts);
        Assert.Equal([new BillingVatDto(8.1m, 2.01m, 0.16m), new BillingVatDto(2.6m, 100m, 2.6m)], totals.VatRows);
        Assert.Equal((102.01m, 2.76m, 104.77m), (totals.Net, totals.Tax, totals.Total));
    }

    /// <summary>Without VAT the rates are ignored.</summary>
    [Fact]
    public void Calculation_IgnoresRatesWithoutVat()
    {
        var totals = BillingCalculation.Calculate(new BillingInput { Lines = [new BillingLineInput { Quantity = 2m, UnitPrice = 5m, VatRate = 8.1m }] });

        Assert.Empty(totals.VatRows);
        Assert.Equal((10m, 0m, 10m), (totals.Net, totals.Tax, totals.Total));
    }

    /// <summary>The reference keeps every letter and digit of the number, or there is none.</summary>
    /// <param name="entered">The reference entered.</param>
    /// <param name="number">The invoice number.</param>
    /// <param name="qrAccount">Whether the account is a QR-IBAN.</param>
    /// <param name="type">The expected type.</param>
    /// <param name="issue">The expected issue.</param>
    [Theory]
    [InlineData(null, "2026-001", true, "QRR", null)]
    [InlineData(null, "INV-2026-001", true, "QRR", BillingIssues.NumberNeedsReference)]
    [InlineData(null, "INV-2026-001", false, "SCOR", null)]
    [InlineData(null, "ABCDEFGHIJKLMNOPQRSTUV", false, "SCOR", PaymentSlipIssues.ReferenceTooLong)]
    [InlineData(null, "--", false, "NON", null)]
    [InlineData("1234", "INV-1", true, "QRR", null)]
    public void Reference_ComesFromTheNumber(string? entered, string number, bool qrAccount, string type, string? issue)
    {
        var reference = BillingReference.For(entered, number, qrAccount);

        Assert.Equal((type, issue), (reference.Type, reference.Issue));
    }

    /// <summary>Numbers that differ only after the first 21 characters are refused rather than cut.</summary>
    [Fact]
    public void Reference_DiffersForDifferentNumbers() =>
        Assert.NotEqual(BillingReference.For(null, "2025-001", qrAccount: true).Value, BillingReference.For(null, "2026-001", qrAccount: true).Value);

    /// <summary>The billing information follows the Swico syntax and escapes slashes.</summary>
    [Fact]
    public void BillingInformation_FollowsSwico()
    {
        var full = SwicoBillingInformation.Build("RE/1", new DateOnly(2026, 3, 29), "CHE-123.456.789 MWST", [new BillingVatDto(8.1m, 100m, 8.1m)], 30);
        var bare = SwicoBillingInformation.Build("1", new DateOnly(2026, 1, 2), null, [], 0);

        Assert.Equal("//S1/10/RE\\/1/11/260329/30/123456789/32/8.1:100.00/40/0:30", full);
        Assert.Equal("//S1/10/1/11/260102/40/0:0", bare);
    }

    /// <summary>The next number counts on, restarts with a new year and never repeats one in use.</summary>
    /// <param name="used">The numbers in use separated by ";", newest first.</param>
    /// <param name="next">The expected number.</param>
    [Theory]
    [InlineData("", "2027-001")]
    [InlineData("2027-004;2027-009", "2027-010")]
    [InlineData("2026-017", "2027-001")]
    [InlineData("RE/2027/07;RE/2027/02", "RE/2027/08")]
    [InlineData("A-9", "A-10")]
    [InlineData("A-007;A-008", "A-009")]
    [InlineData("draft", "2027-001")]
    public void Numbering_SuggestsAFreeNumber(string used, string next) =>
        Assert.Equal(next, BillingNumbering.Next(used.Split(';', StringSplitOptions.RemoveEmptyEntries), 2027));

    /// <summary>A complete invoice gets a QR-bill whose reference matches the printed one.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Invoice_GetsAQrBill()
    {
        var result = await Calculate(ToolIds.QrInvoice, Input(QrIban));

        Assert.Empty(result.Issues);
        Assert.Equal("QRR", result.ReferenceType);
        Assert.Equal(new DateOnly(2026, 4, 1), result.DueDate);
        Assert.Contains("\n10.00\nCHF\n", result.Payload, StringComparison.Ordinal);
        Assert.Contains("//S1/10/2026-001/11/260302/40/0:30", result.Payload, StringComparison.Ordinal);
        Assert.EndsWith("-2026-001.pdf", result.FileName, StringComparison.Ordinal);
    }

    /// <summary>Billing information that does not fit in the 140 characters is left out entirely.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Invoice_LeavesOutBillingInformationThatDoesNotFit()
    {
        var input = Input(Iban, number: "ABCDEFGHIJ", vat: true, rates: [8.1m, 3.8m, 2.6m, 0m, 1m, 2m, 3m]);

        var result = await Calculate(ToolIds.QrInvoice, input);

        Assert.Empty(result.Issues);
        Assert.DoesNotContain("//S1", result.Payload, StringComparison.Ordinal);
    }

    /// <summary>A quote has no account, reference or QR code, and a paid invoice no payment part.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task QuoteAndPaidInvoice_HaveNoQrCode()
    {
        var quote = await Calculate(ToolIds.Quote, Input(account: null));
        var paid = await Calculate(ToolIds.QrInvoice, Input(Iban, closedOn: new DateOnly(2026, 3, 5)));

        Assert.Empty(quote.Issues);
        Assert.Null(quote.Payload);
        Assert.Equal("NON", quote.ReferenceType);
        Assert.Empty(paid.Issues);
        Assert.Null(paid.Payload);
    }

    /// <summary>Everything missing is reported together.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MissingData_IsReported()
    {
        var result = await Calculate(ToolIds.QrInvoice, new BillingInput { Currency = "CHF", Lines = [new BillingLineInput { UnitPrice = 1m }] });

        Assert.Equal(
            [
                BillingIssues.SenderIncomplete,
                BillingIssues.CustomerIncomplete,
                BillingIssues.NumberMissing,
                BillingIssues.DateMissing,
                BillingIssues.LineIncomplete,
                BillingIssues.NoAmount,
                PaymentSlipIssues.IbanMissing,
            ],
            result.Issues);
    }

    /// <summary>Wrong accounts, characters, countries and huge totals are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task BrokenData_IsReported()
    {
        var input = new BillingInput
        {
            Currency = "EUR",
            Sender = Sender,
            Customer = new PaymentSlipPartyInput { Name = "\u6771", PostalCode = "1", Town = "x", Country = "1" },
            Number = "1",
            Date = new DateOnly(2026, 3, 2),
            Iban = "DE89 3704 0044 0532 0130 00",
            Notes = "\u6771",
            Lines = [new BillingLineInput { Description = "\u6771", Quantity = 1m, UnitPrice = 1_000_000_000m }],
        };

        var result = await Calculate(ToolIds.QrInvoice, input);

        Assert.Contains(BillingIssues.TooLarge, result.Issues);
        Assert.Contains(PaymentSlipIssues.IbanCountry, result.Issues);
        Assert.Contains(PaymentSlipIssues.CountryInvalid, result.Issues);
        Assert.Contains(PaymentSlipIssues.CharactersUnsupported, result.Issues);
    }

    /// <summary>The invoice prints its lines, totals, notes and payment part over as many pages as needed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_PrintsAllPages()
    {
        var input = Input(Iban, vat: true, rates: [.. Enumerable.Repeat(8.1m, 80)], notes: "Thank you.\nSee you soon.");

        var file = await Export(ToolIds.QrInvoice, input);
        var text = Encoding.Latin1.GetString(file);

        Assert.StartsWith("%PDF", text, StringComparison.Ordinal);
        Assert.True(text.Split("/Type /Page /").Length > 3);
        Assert.Contains("(See you soon.)", text, StringComparison.Ordinal);
        Assert.Contains("(CH93 0076 2011 6238 5295 7)", text, StringComparison.Ordinal);
    }

    /// <summary>A very long description flows over pages, and an accepted quote carries a stamp.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_FlowsLongRows()
    {
        var input = new BillingInput
        {
            Currency = "CHF",
            Sender = Sender,
            Customer = Customer,
            Number = "1",
            Date = new DateOnly(2026, 3, 2),
            ClosedOn = new DateOnly(2026, 3, 9),
            Lines = [new BillingLineInput { Description = string.Join('\n', Enumerable.Repeat("line", 100)), Quantity = 1m, UnitPrice = 1m }],
        };

        var text = Encoding.Latin1.GetString(await Export(ToolIds.Quote, input));

        Assert.Equal(100, text.Split("(line) Tj").Length - 1);
        Assert.Contains("TOOLS.DOCUMENT.PDF_ACCEPTED_ON", text.ToUpperInvariant(), StringComparison.Ordinal);
    }

    /// <summary>An incomplete document is not printed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_RefusesAnIncompleteDocument() =>
        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Export(ToolIds.Quote, new BillingInput { Currency = "CHF" }));

    /// <summary>The requests limit lengths and codes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Requests_AreValidated()
    {
        var calculate = new CalculateBillingQueryValidator();
        var export = new ExportBillingQueryValidator();
        var valid = Input(Iban);

        Assert.True((await calculate.ValidateAsync(new CalculateBillingQuery(ToolIds.QrInvoice, valid))).IsValid);
        Assert.True((await export.ValidateAsync(new ExportBillingQuery(ToolIds.Quote, valid))).IsValid);
        Assert.False((await calculate.ValidateAsync(new CalculateBillingQuery("other", valid))).IsValid);
        Assert.False((await new GetBillingOverviewQueryValidator().ValidateAsync(new GetBillingOverviewQuery("other"))).IsValid);
        foreach (var bad in new[]
        {
            new BillingInput(),
            new BillingInput { Currency = "CHF", Language = "es" },
            new BillingInput { Currency = "CHF", TermDays = 366 },
            new BillingInput { Currency = "CHF", Number = new string('1', 31) },
            new BillingInput { Currency = "CHF", Logo = "data:text/plain,x" },
            new BillingInput { Currency = "CHF", Lines = [null!] },
            new BillingInput { Currency = "CHF", Lines = [new BillingLineInput { VatRate = 101m }] },
            new BillingInput { Currency = "CHF", Lines = [.. Enumerable.Repeat(new BillingLineInput(), 201)] },
            new BillingInput { Currency = "CHF", Customer = new PaymentSlipPartyInput { Town = new string('a', 36) } },
        })
        {
            Assert.False((await calculate.ValidateAsync(new CalculateBillingQuery(ToolIds.QrInvoice, bad))).IsValid);
        }
    }

    private static BillingInput Input(
        string? account,
        string number = "2026-001",
        bool vat = false,
        IReadOnlyList<decimal>? rates = null,
        string? notes = null,
        DateOnly? closedOn = null) => new()
        {
            Sender = Sender,
            Customer = Customer,
            Iban = account,
            Currency = "CHF",
            Language = "it",
            Number = number,
            Date = new DateOnly(2026, 3, 2),
            TermDays = 30,
            VatEnabled = vat,
            Notes = notes,
            ClosedOn = closedOn,
            Lines = [.. (rates ?? [0m]).Select(rate => new BillingLineInput { Description = "Consulting", Quantity = 1m, UnitPrice = 10m, VatRate = rate })],
        };

    private static ToolTexts Texts()
    {
        var translator = new Mock<ITranslator>();
        _ = translator
            .Setup(t => t.TranslateAsync(It.IsAny<string>(), It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string?)null);
        return new ToolTexts(translator.Object);
    }

    private static Task<BillingDto> Calculate(string tool, BillingInput input) =>
        new CalculateBillingQueryHandler(Texts()).Handle(new CalculateBillingQuery(tool, input), CancellationToken.None);

    private static async Task<byte[]> Export(string tool, BillingInput input)
    {
        var encoder = new Mock<IQrCodeEncoder>();
        _ = encoder.Setup(e => e.Encode(It.IsAny<string>())).Returns(new QrCodeMatrix(2));
        var file = await new ExportBillingQueryHandler(Texts(), encoder.Object).Handle(new ExportBillingQuery(tool, input), CancellationToken.None);
        Assert.Equal("application/pdf", file.ContentType);
        return file.Content.ToArray();
    }
}
