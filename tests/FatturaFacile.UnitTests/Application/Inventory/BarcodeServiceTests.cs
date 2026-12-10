// <copyright file="BarcodeServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.Inventory.Barcodes;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class BarcodeServiceTests
{
    [Theory]
    [InlineData("ean13", BarcodeType.Ean13)]
    [InlineData("ean8", BarcodeType.Ean8)]
    [InlineData("code128", BarcodeType.Code128)]
    [InlineData("code39", BarcodeType.Code39)]
    [InlineData("qrcode", BarcodeType.QrCode)]
    public void Types_ParseAndNameRoundTrip(string name, BarcodeType type)
    {
        Assert.True(BarcodeTypes.TryParse(name, out var parsed));
        Assert.Equal(type, parsed);
        Assert.Equal(type, BarcodeTypes.Parse(name));
        Assert.Equal(name, BarcodeTypes.NameOf(type));
        Assert.Equal(type == BarcodeType.QrCode, BarcodeTypes.IsMatrix(type));
    }

    [Fact]
    public void Types_UnknownNameIsRejected()
    {
        Assert.False(BarcodeTypes.TryParse("nope", out _));
        Assert.False(BarcodeTypes.TryParse(null, out _));
        var failure = Assert.Throws<BarcodeGenerationException>(() => BarcodeTypes.Parse("nope"));
        Assert.Equal(BarcodeFailure.UnsupportedType, failure.Reason);
    }

    [Fact]
    public void Normalize_Ean13_AddsTheCheckDigit()
    {
        Assert.Equal("4006381333931", BarcodeService.Normalize(BarcodeType.Ean13, "400638133393"));
        Assert.Equal("4006381333931", BarcodeService.Normalize(BarcodeType.Ean13, "4006381333931"));
    }

    [Fact]
    public void Normalize_Ean8_AddsTheCheckDigit()
    {
        Assert.Equal("96385074", BarcodeService.Normalize(BarcodeType.Ean8, "9638507"));
        Assert.Equal("96385074", BarcodeService.Normalize(BarcodeType.Ean8, "96385074"));
    }

    [Theory]
    [InlineData(BarcodeType.Ean13, "", BarcodeFailure.EmptyValue)]
    [InlineData(BarcodeType.Ean13, "12AB", BarcodeFailure.InvalidCharacters)]
    [InlineData(BarcodeType.Ean13, "12345", BarcodeFailure.InvalidLength)]
    [InlineData(BarcodeType.Ean13, "4006381333932", BarcodeFailure.InvalidChecksum)]
    [InlineData(BarcodeType.Ean8, "96385075", BarcodeFailure.InvalidChecksum)]
    [InlineData(BarcodeType.Code39, "a@b", BarcodeFailure.InvalidCharacters)]
    [InlineData(BarcodeType.QrCode, "ab", BarcodeFailure.InvalidCharacters)]
    [InlineData(BarcodeType.Code128, "café", BarcodeFailure.InvalidCharacters)]
    public void Normalize_RejectsInvalidValues(BarcodeType type, string value, string reason)
    {
        var failure = Assert.Throws<BarcodeGenerationException>(() => BarcodeService.Normalize(type, value));
        Assert.Equal(reason, failure.Reason);
    }

    [Fact]
    public void Normalize_Qr_RejectsOversizedValues()
    {
        var failure = Assert.Throws<BarcodeGenerationException>(() => BarcodeService.Normalize(BarcodeType.QrCode, new string('x', 1500)));
        Assert.Equal(BarcodeFailure.InvalidLength, failure.Reason);
        Assert.Equal("hello", BarcodeService.Normalize(BarcodeType.QrCode, "hello"));
    }

    [Theory]
    [InlineData(BarcodeType.Ean13, "400638133393")]
    [InlineData(BarcodeType.Ean8, "9638507")]
    [InlineData(BarcodeType.Code128, "SKU-123 abc")]
    [InlineData(BarcodeType.Code39, "SKU-123")]
    public void Encode_LinearSymbologies_ProduceModules(BarcodeType type, string value)
    {
        var symbol = Service().Encode(type, value);

        Assert.False(symbol.IsMatrix);
        Assert.NotEmpty(symbol.Linear!);
        Assert.True(symbol.Linear![0]);
    }

    [Fact]
    public void Encode_Qr_UsesTheEncoder()
    {
        var symbol = Service().Encode(BarcodeType.QrCode, "https://example.org");

        Assert.True(symbol.IsMatrix);
        Assert.Equal(21, symbol.Matrix!.Size);
    }

    [Theory]
    [InlineData(BarcodeType.Code128)]
    [InlineData(BarcodeType.QrCode)]
    public void Render_Svg_ProducesMarkup(BarcodeType type)
    {
        var image = Service().Render(type, "ABC123", "svg", 2, 40);

        Assert.StartsWith("image/svg+xml", image.ContentType, StringComparison.Ordinal);
        Assert.Contains("<svg", Encoding.UTF8.GetString(image.Content.Span), StringComparison.Ordinal);
        Assert.Equal("ABC123", image.Value);
        Assert.Equal(BarcodeTypes.NameOf(type), image.Type);
    }

    [Theory]
    [InlineData(BarcodeType.Code39)]
    [InlineData(BarcodeType.QrCode)]
    public void Render_Png_ProducesAPngFile(BarcodeType type)
    {
        var image = Service().Render(type, "ABC123", "PNG");

        Assert.Equal("image/png", image.ContentType);
        Assert.Equal(0x89, image.Content.Span[0]);
        Assert.Equal((byte)'P', image.Content.Span[1]);
        Assert.Equal((byte)'N', image.Content.Span[2]);
        Assert.Equal((byte)'G', image.Content.Span[3]);
    }

    [Fact]
    public void Encode_Qr_WrapsEncoderFailures()
    {
        var encoder = new Mock<IQrCodeEncoder>();
        _ = encoder.Setup(e => e.Encode(It.IsAny<string>())).Throws(new InvalidOperationException("boom"));

        var failure = Assert.Throws<BarcodeGenerationException>(() => new BarcodeService(encoder.Object).Encode(BarcodeType.QrCode, "x"));

        Assert.Equal(BarcodeFailure.RenderingFailed, failure.Reason);
    }

    [Fact]
    public void Normalize_Code39_UppercasesTheValue() =>
        Assert.Equal("ABC-1", BarcodeService.Normalize(BarcodeType.Code39, "abc-1"));

    [Fact]
    public void Render_UnsupportedFormat_Throws()
    {
        var failure = Assert.Throws<BarcodeGenerationException>(() => Service().Render(BarcodeType.Code128, "ABC", "gif"));
        Assert.Equal(BarcodeFailure.UnsupportedFormat, failure.Reason);
    }

    [Fact]
    public void Render_NullFormat_Throws() =>
        Assert.Throws<ArgumentNullException>(() => Service().Render(BarcodeType.Code128, "ABC", null!));

    private static BarcodeService Service()
    {
        var encoder = new Mock<IQrCodeEncoder>();
        _ = encoder.Setup(e => e.Encode(It.IsAny<string>())).Returns(() =>
        {
            var matrix = new QrCodeMatrix(21);
            matrix.Set(0, 0, true);
            matrix.Set(1, 1, true);
            return matrix;
        });
        return new BarcodeService(encoder.Object);
    }
}
