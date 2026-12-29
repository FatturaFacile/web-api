// <copyright file="ToolLetterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Tools;
using FatturaFacile.Application.Tools.Documents;
using FatturaFacile.Application.Tools.Letters;
using FatturaFacile.Application.Tools.PaymentSlip;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The business letter tool and the helpers of the printed documents.</summary>
public sealed class ToolLetterTests
{
    /// <summary>A complete letter has no issues and a file named after the recipient and date.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Letter_IsChecked()
    {
        var letter = await Calculate(Input("Text"));
        var empty = await Calculate(new LetterInput { Recipient = new PaymentSlipPartyInput { Country = "1" } });
        var unprintable = await Calculate(Input("\u6771"));

        Assert.Empty(letter.Issues);
        Assert.EndsWith("-Anna-Rossi-2026-03-01.pdf", letter.FileName, StringComparison.Ordinal);
        Assert.Equal(
            [
                LetterIssues.SenderIncomplete,
                LetterIssues.RecipientIncomplete,
                LetterIssues.DateMissing,
                LetterIssues.ContentMissing,
                PaymentSlipIssues.CountryInvalid,
            ],
            empty.Issues);
        Assert.Equal([PaymentSlipIssues.CharactersUnsupported], unprintable.Issues);
    }

    /// <summary>A long letter continues on further pages with page numbers and the signature.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_PrintsAllPages()
    {
        var body = string.Join("\n\n\n", Enumerable.Repeat("A paragraph of the letter.", 60));

        var text = Encoding.Latin1.GetString(await Export(Input(body)));

        Assert.StartsWith("%PDF", text, StringComparison.Ordinal);
        Assert.Equal(60, text.Split("(A paragraph of the letter.) Tj").Length - 1);
        Assert.True(text.Split("/Type /Page /").Length > 2);
        Assert.Contains("(Kind regards)", text, StringComparison.Ordinal);
        Assert.Contains("(Test SA)", text, StringComparison.Ordinal);
        Assert.Contains("(Mario Bianchi)", text, StringComparison.Ordinal);
    }

    /// <summary>An incomplete letter is not printed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_RefusesAnIncompleteLetter() =>
        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Export(new LetterInput()));

    /// <summary>Every template comes with its texts; certificates have no salutation or closing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Catalog_HasEveryTemplate()
    {
        var catalog = await new GetLetterCatalogQueryHandler(Texts()).Handle(new GetLetterCatalogQuery("de"), CancellationToken.None);

        Assert.Equal(LetterTemplateIds.All, catalog.Templates.Select(t => t.Id));
        Assert.Equal("TOOLS.LETTER.DEFAULT_CLOSING", catalog.Closing);
        var certificate = catalog.Templates.Single(t => string.Equals(t.Id, "work_certificate", StringComparison.Ordinal));
        Assert.Equal((string.Empty, string.Empty), (certificate.Salutation, certificate.Closing));
        Assert.Equal("TOOLS.LETTER.TEMPLATE_DISMISSAL_SALUTATION", catalog.Templates.Single(t => string.Equals(t.Id, LetterTemplateIds.Dismissal, StringComparison.Ordinal)).Salutation);
    }

    /// <summary>The requests limit lengths and codes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Requests_AreValidated()
    {
        var calculate = new CalculateLetterQueryValidator();

        Assert.True((await calculate.ValidateAsync(new CalculateLetterQuery(Input("Text")))).IsValid);
        Assert.True((await new ExportLetterQueryValidator().ValidateAsync(new ExportLetterQuery(Input("Text")))).IsValid);
        Assert.False((await new GetLetterCatalogQueryValidator().ValidateAsync(new GetLetterCatalogQuery("es"))).IsValid);
        foreach (var bad in new[]
        {
            new LetterInput { Language = "es" },
            new LetterInput { Window = "top" },
            new LetterInput { Subject = new string('a', 201) },
            new LetterInput { Body = new string('a', 20_001) },
            new LetterInput { Logo = "x" },
            new LetterInput { Recipient = new PaymentSlipPartyInput { Name = new string('a', 71) } },
        })
        {
            Assert.False((await calculate.ValidateAsync(new CalculateLetterQuery(bad))).IsValid);
        }
    }

    /// <summary>Dates are written in words, with the French first day of the month.</summary>
    [Fact]
    public void LongDates_AreWrittenInWords()
    {
        var labels = new LetterLabels("Lettre", "janvier|février|mars|avril|mai|juin|juillet|août|septembre|octobre|novembre|décembre", ":day :month :year", "Page");

        Assert.Equal("1er mars 2026", labels.Day(new DateOnly(2026, 3, 1), "fr"));
        Assert.Equal("2 mars 2026", labels.Day(new DateOnly(2026, 3, 2), "fr"));
        Assert.Equal("1 3 2026", (labels with { Months = string.Empty }).Day(new DateOnly(2026, 3, 1), "it"));
    }

    /// <summary>Languages, multi-line texts and file names are made safe.</summary>
    [Fact]
    public void Helpers_CleanTheirInput()
    {
        Assert.Equal(("de", "en", "en"), (ToolDocumentLanguages.OrEnglish("de"), ToolDocumentLanguages.OrEnglish("es"), ToolDocumentLanguages.OrEnglish(null)));
        Assert.True(ToolDocumentLanguages.IsKnown(null));
        Assert.Equal(LocaleCode.FrenchSwitzerland, ToolDocumentLanguages.LocaleOf("fr"));
        Assert.Equal(["a", string.Empty, "b"], ToolMultilineText.Lines("\r\n a \r\n\r\n b \n\n"));
        Assert.Empty(ToolMultilineText.Lines(null)!);
        Assert.Null(ToolMultilineText.Lines("\u6771"));
        Assert.Equal("Invoice-2026-01.pdf", ToolFileNames.Pdf("Invoice", "2026/01", null));
        Assert.Equal("document.pdf", ToolFileNames.Pdf("//"));
    }

    private static LetterInput Input(string body) => new()
    {
        Sender = new PaymentSlipPartyInput { Name = "Test SA", Street = "Via Nassa", PostalCode = "6900", Town = "Lugano" },
        SenderEmail = "info@example.ch",
        Recipient = new PaymentSlipPartyInput { Name = "Anna Rossi", PostalCode = "8001", Town = "Zurich" },
        Window = LetterWindows.Left,
        Place = "Lugano",
        Date = new DateOnly(2026, 3, 1),
        Subject = "Subject",
        Salutation = "Hello,",
        Body = body,
        Closing = "Kind regards",
        Signature = "Mario Bianchi",
        Language = "en",
    };

    private static ToolTexts Texts()
    {
        var translator = new Mock<ITranslator>();
        _ = translator
            .Setup(t => t.TranslateAsync(It.IsAny<string>(), It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string?)null);
        return new ToolTexts(translator.Object);
    }

    private static Task<LetterDto> Calculate(LetterInput input) =>
        new CalculateLetterQueryHandler(Texts()).Handle(new CalculateLetterQuery(input), CancellationToken.None);

    private static async Task<byte[]> Export(LetterInput input)
    {
        var file = await new ExportLetterQueryHandler(Texts()).Handle(new ExportLetterQuery(input), CancellationToken.None);
        Assert.Equal("application/pdf", file.ContentType);
        return file.Content.ToArray();
    }
}
