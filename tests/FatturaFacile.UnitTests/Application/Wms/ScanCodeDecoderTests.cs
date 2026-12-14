// <copyright file="ScanCodeDecoderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Scanning.Decoding;

namespace FatturaFacile.UnitTests.Application.Wms;

/// <summary>
/// Decoding of scanned texts.
/// </summary>
public sealed class ScanCodeDecoderTests
{
    private static readonly DateOnly Today = new(2026, 6, 15);

    [Fact]
    public void Gs1ElementString_ReadsGtinDatesMeasuresAndSeparators()
    {
        var scan = ScanCodeDecoder.Decode("]C101095011010209171727060010AB<GS>3102001250", Today);

        Assert.Equal(("gs1", "gs1_128", true), (scan.Kind, scan.Symbology, scan.Valid));
        Assert.Equal("09501101020917", scan.Attribute("gtin"));
        Assert.Equal("2027-06-30", scan.Attribute("expiry_date"));
        Assert.Equal("AB", scan.Attribute("lot"));
        Assert.Equal("12.50", scan.Attribute("net_weight_kg"));
    }

    [Theory]
    [InlineData("(01)09501101020918", "check_digit:01")]
    [InlineData("(17)271399", "date:17")]
    [InlineData("(55)1", "unknown_ai:55")]
    [InlineData("(30)ABC", "format:30")]
    public void Gs1Errors_AreReported(string raw, string error) =>
        Assert.Contains(error, ScanCodeDecoder.Decode(raw, Today).Errors);

    [Fact]
    public void DigitalLink_IsReadAsGs1()
    {
        var scan = ScanCodeDecoder.Decode("https://id.gs1.org/01/09501101020917/10/L1?17=270630", Today);

        Assert.Equal(("gs1_digital_link", "L1"), (scan.Symbology, scan.Attribute("lot")));
        Assert.Equal("url", ScanCodeDecoder.Decode("https://example.com/a", Today).Kind);
    }

    [Theory]
    [InlineData("urn:epc:id:sgtin:0614141.812345.6789", "gtin", "80614141123458")]
    [InlineData("urn:epc:id:sscc:0614141.1234567890", "sscc", "106141412345678908")]
    [InlineData("3074257BF7194E4000001A85", "serial", "6789")]
    public void RfidTags_AreDecoded(string raw, string key, string value)
    {
        var scan = ScanCodeDecoder.Decode(raw, Today);

        Assert.Equal("epc", scan.Kind);
        Assert.Equal(value, scan.Attribute(key));
    }

    [Fact]
    public void PharmaCodesJsonAndNumbers_AreRecognised()
    {
        var aic = ScanCodeDecoder.Decode("A012345676", Today);
        var json = ScanCodeDecoder.Decode(/*lang=json,strict*/ "{\"sku\":\"X1\",\"qty\":3}", Today);

        Assert.Equal(AicCode.IsValid("012345676"), string.Equals(aic.Kind, "aic", StringComparison.Ordinal));
        Assert.Equal(("X1", "3"), (json.Attribute("sku"), json.Attribute("count")));
        Assert.Contains("malformed_json", ScanCodeDecoder.Decode("{oops", Today).Errors);
        Assert.Equal("ean13", ScanCodeDecoder.Decode("4006381333931", Today).Kind);
        Assert.Contains("check_digit", ScanCodeDecoder.Decode("4006381333932", Today).Warnings);
        Assert.Equal("code", ScanCodeDecoder.Decode("BIN-7", Today).Kind);
        Assert.Contains("empty", ScanCodeDecoder.Decode(" ", Today).Errors);
    }
}
