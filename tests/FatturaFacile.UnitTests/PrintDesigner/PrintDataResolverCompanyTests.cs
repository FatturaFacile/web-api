// <copyright file="PrintDataResolverCompanyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>The data of a preview: the company and the brand, the logos, the texts of the payment part and the files of the document.</summary>
public sealed class PrintDataResolverCompanyTests
{
    private readonly Mock<ITranslator> _translator = new();
    private readonly Mock<IPrintCompanyReader> _company = new();
    private readonly Mock<IPrintDocumentData> _source = new();

    public PrintDataResolverCompanyTests()
    {
        _ = _translator
            .Setup(translator => translator.TranslateAsync(It.IsAny<string>(), It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string?)null);
        _ = _translator
            .Setup(translator => translator.TranslateAsync("printDesigner.qrBill.Receipt", LocaleCode.FrenchSwitzerland, It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("Récépissé");
        _ = _source.Setup(source => source.Supports("invoice")).Returns(true);
        _ = _company
            .Setup(reader => reader.ReadAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PrintCompanyData(new Dictionary<string, string>(StringComparer.Ordinal), new Dictionary<string, PrintImage>(StringComparer.Ordinal)));
    }

    [Fact]
    public async Task TheSample_TakesTheCompanyAndTheBrand_AndKeepsItsOwnValuesWhereTheCompanyHasNone()
    {
        var logo = new PrintImage("logo.png", new byte[] { 1, 2 });
        var profile = Guid.NewGuid();
        _ = _company
            .Setup(reader => reader.ReadAsync(profile, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PrintCompanyData(
                new Dictionary<string, string>(StringComparer.Ordinal) { ["Company.Name"] = "Real SA", ["Company.Address"] = string.Empty, ["Brand.Logo"] = "logo.png" },
                new Dictionary<string, PrintImage>(StringComparer.Ordinal) { ["Brand.Logo"] = logo }));

        var data = await Resolver().ResolveAsync("invoice", null, "it", profile, CancellationToken.None);

        Assert.Equal("Real SA", data.Values["Company.Name"]);
        Assert.Equal("Via Esempio 10", data.Values["Company.Address"]);
        Assert.Equal("logo.png", data.Values["Brand.Logo"]);
        Assert.Same(logo, data.Images["Brand.Logo"]);
        _company.Verify(reader => reader.ReadAsync(profile, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AStoredDocument_ShowsTheCompanyAsItIs_EvenWhenAValueIsEmpty()
    {
        var id = Guid.NewGuid();
        var stored = new PrintRenderData(
            new Dictionary<string, string>(StringComparer.Ordinal) { ["Document.Number"] = "REAL-1", ["Company.Address"] = "stale" },
            [],
            "it")
        {
            Attachments = [new PrintAttachment("a.xml", "application/xml", "<"u8.ToArray())],
        };
        _ = _source.Setup(source => source.LoadAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(stored);
        _ = _company
            .Setup(reader => reader.ReadAsync(null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PrintCompanyData(new Dictionary<string, string>(StringComparer.Ordinal) { ["Company.Address"] = string.Empty }, new Dictionary<string, PrintImage>(StringComparer.Ordinal)));

        var data = await Resolver().ResolveAsync("invoice", id, null, CancellationToken.None);

        Assert.Equal(string.Empty, data.Values["Company.Address"]);
        Assert.Equal("REAL-1", data.Values["Document.Number"]);
        Assert.Equal("a.xml", Assert.Single(data.Attachments).FileName);
        Assert.Empty(data.Images);
    }

    [Fact]
    public async Task ThePaymentPart_GetsItsTextsInTheLanguageOfTheDocument_WithAnEnglishFallback()
    {
        var data = await Resolver().ResolveAsync("invoice", null, "fr", CancellationToken.None);

        var labels = data.QrBill!.Labels;
        Assert.Equal("Récépissé", labels["Receipt"]);
        Assert.Equal("Payment part", labels["PaymentPart"]);
        Assert.Equal(PrintQrBillLabels.Keys.Count, labels.Count);
        Assert.NotNull(data.QrBill.Payload);
    }

    [Fact]
    public async Task ADocumentWithoutAPaymentPart_HasNoBill()
    {
        var data = await Resolver().ResolveAsync("payslip", null, "it", CancellationToken.None);

        Assert.Null(data.QrBill);
        Assert.Empty(data.Attachments);
    }

    [Fact]
    public async Task TheStoredBill_IsKeptAndTranslated()
    {
        var id = Guid.NewGuid();
        var sample = PrintSampleData.For("invoice", "it");
        _ = _source.Setup(source => source.LoadAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(new PrintRenderData(sample.Values, [], "fr") { QrBill = sample.QrBill });

        var data = await Resolver().ResolveAsync("invoice", id, null, CancellationToken.None);

        Assert.Equal(sample.QrBill!.Payload, data.QrBill!.Payload);
        Assert.Equal("Récépissé", data.QrBill.Labels["Receipt"]);
    }

    private PrintDataResolver Resolver() => new([_source.Object], _translator.Object, _company.Object);
}
