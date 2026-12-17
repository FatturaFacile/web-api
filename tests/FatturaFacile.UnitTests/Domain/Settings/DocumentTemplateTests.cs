// <copyright file="DocumentTemplateTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Settings;

namespace FatturaFacile.UnitTests.Domain.Settings;

public sealed class DocumentTemplateTests
{
    private static readonly byte[] PngBytes = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00];
    private static readonly byte[] JpegBytes = [0xFF, 0xD8, 0xFF, 0xE0, 0x00];

    [Fact]
    public void Constructor_StartsEmptyForASupportedType()
    {
        var template = new DocumentTemplate("invoice");

        Assert.Equal("invoice", template.DocumentType);
        Assert.Null(template.LogoDataUri);
        Assert.Null(template.PrimaryColor);
        Assert.Null(template.SecondaryColor);
        Assert.Null(template.FooterText);
        Assert.Null(template.TenantId);
    }

    [Theory]
    [InlineData("Invoice")]
    [InlineData("receipt")]
    [InlineData("")]
    public void Constructor_UnsupportedType_Throws(string type) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DocumentTemplate(type));

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var template = new DocumentTemplate("quote");
        var tenant = Guid.CreateVersion7();

        template.AssignTenant(tenant);

        Assert.Equal(tenant, template.TenantId);
    }

    [Fact]
    public void Colors_AcceptHexValuesAndClear()
    {
        var template = new DocumentTemplate(DocumentTemplateTypes.Default);

        template.ChangePrimaryColor("#A1b2C3");
        template.ChangeSecondaryColor("#000000");
        var set = (template.PrimaryColor, template.SecondaryColor);
        template.ChangePrimaryColor(null);
        template.ChangeSecondaryColor(null);

        Assert.Equal(("#A1b2C3", "#000000"), set);
        Assert.Null(template.PrimaryColor);
        Assert.Null(template.SecondaryColor);
    }

    [Theory]
    [InlineData("red")]
    [InlineData("#fff")]
    [InlineData("#12345g")]
    [InlineData("123456")]
    [InlineData("#1234567")]
    public void Colors_RejectOtherFormats(string color)
    {
        var template = new DocumentTemplate("order");

        Assert.Throws<ArgumentOutOfRangeException>(() => template.ChangePrimaryColor(color));
        Assert.Throws<ArgumentOutOfRangeException>(() => template.ChangeSecondaryColor(color));
        Assert.False(DocumentTemplate.IsHexColor(color));
    }

    [Fact]
    public void IsHexColor_NullIsNotAColor() => Assert.False(DocumentTemplate.IsHexColor(null));

    [Theory]
    [InlineData("  Thank you  ", "Thank you")]
    [InlineData("<b>Bold</b> <script>alert(1)</script>text", "Bold alert(1)text")]
    [InlineData("<i></i>", "")]
    public void FooterText_StripsMarkupAndTrims(string input, string expected)
    {
        var template = new DocumentTemplate("proforma");

        template.ChangeFooterText(input);

        Assert.Equal(expected, template.FooterText);
    }

    [Fact]
    public void FooterText_NullClearsAndTooLongThrows()
    {
        var template = new DocumentTemplate("proforma");
        template.ChangeFooterText("text");

        template.ChangeFooterText(null);
        var cleared = template.FooterText;
        template.ChangeFooterText(new string('f', DocumentTemplate.FooterMaxLength));

        Assert.Null(cleared);
        Assert.Equal(DocumentTemplate.FooterMaxLength, template.FooterText!.Length);
        Assert.Throws<ArgumentOutOfRangeException>(() => template.ChangeFooterText(new string('f', DocumentTemplate.FooterMaxLength + 1)));
    }

    [Fact]
    public void Logo_BuildsADataUriFromPngOrJpegAndClears()
    {
        var template = new DocumentTemplate("credit_note");

        template.ChangeLogo(Convert.ToBase64String(PngBytes));
        var png = template.LogoDataUri;
        template.ChangeLogo(Convert.ToBase64String(JpegBytes));
        var jpeg = template.LogoDataUri;
        template.ChangeLogo(null);

        Assert.Equal("data:image/png;base64," + Convert.ToBase64String(PngBytes), png);
        Assert.Equal("data:image/jpeg;base64," + Convert.ToBase64String(JpegBytes), jpeg);
        Assert.Null(template.LogoDataUri);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not base64!")]
    [InlineData("PHN2Zz48L3N2Zz4=")]
    [InlineData("AAAA")]
    public void Logo_InvalidContent_Throws(string base64)
    {
        var template = new DocumentTemplate("credit_note");

        Assert.Throws<ArgumentException>(() => template.ChangeLogo(base64));
    }

    [Fact]
    public void DocumentLogo_RejectsOversizedImagesAndNull()
    {
        var oversized = new byte[DocumentLogo.MaxBytes + 1];
        PngBytes.CopyTo(oversized, 0);
        var atLimit = new byte[DocumentLogo.MaxBytes];
        PngBytes.CopyTo(atLimit, 0);

        Assert.False(DocumentLogo.TryCreateDataUri(Convert.ToBase64String(oversized), out var tooBig));
        Assert.Null(tooBig);
        Assert.True(DocumentLogo.TryCreateDataUri(Convert.ToBase64String(atLimit), out var accepted));
        Assert.StartsWith("data:image/png;base64,", accepted, StringComparison.Ordinal);
        Assert.False(DocumentLogo.TryCreateDataUri(null, out _));
    }

    [Fact]
    public void Types_ListEveryTemplateTypeCaseSensitively()
    {
        Assert.Equal(9, DocumentTemplateTypes.All.Count);
        Assert.True(DocumentTemplateTypes.IsValid("service_report"));
        Assert.False(DocumentTemplateTypes.IsValid("Default"));
        Assert.False(DocumentTemplateTypes.IsValid(null));
    }
}
