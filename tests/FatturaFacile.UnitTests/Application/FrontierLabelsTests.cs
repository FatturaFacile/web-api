// <copyright file="FrontierLabelsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The labels of the frontier documents.</summary>
public sealed class FrontierLabelsTests
{
    /// <summary>A label found in the dictionary is returned as it is.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Label_FromTheDictionary_IsReturned()
    {
        var translator = new Mock<ITranslator>();
        _ = translator
            .Setup(t => t.TranslateAsync("payrollFrontier.pdf.cert_title", null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync("Lohnausweis");

        var text = await new FrontierLabels(translator.Object).TextAsync("cert_title", CancellationToken.None);

        Assert.Equal("Lohnausweis", text);
    }

    /// <summary>A label missing from the dictionary shows its English text with the placeholders replaced.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task MissingLabel_ShowsTheEnglishText()
    {
        var translator = new Mock<ITranslator>();
        _ = translator
            .Setup(t => t.TranslateAsync(It.IsAny<string>(), It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string?)null);
        var labels = new FrontierLabels(translator.Object);

        var plain = await labels.TextAsync("cert_title", CancellationToken.None);
        var filled = await labels.TextAsync(
            "cert_remark_municipality",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = "Como", ["istat"] = "013075" },
            CancellationToken.None);
        var unknown = await labels.TextAsync("not_a_label", CancellationToken.None);

        Assert.Equal("Salary certificate", plain);
        Assert.Equal("Municipality of residence: Como (ISTAT 013075).", filled);
        Assert.Equal("not_a_label", unknown);
    }

    /// <summary>The headers of a two column document are the item and the value.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Headers_AreTheItemAndTheValue()
    {
        var translator = new Mock<ITranslator>();
        _ = translator
            .Setup(t => t.TranslateAsync(It.IsAny<string>(), It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string?)null);

        var headers = await new FrontierLabels(translator.Object).ItemValueHeadersAsync(CancellationToken.None);

        Assert.Equal(["Item", "Value"], headers);
    }

    /// <summary>A missing key is rejected.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task MissingKey_IsRejected()
    {
        var labels = new FrontierLabels(new Mock<ITranslator>().Object);

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => labels.TextAsync(null!, CancellationToken.None));
    }
}
