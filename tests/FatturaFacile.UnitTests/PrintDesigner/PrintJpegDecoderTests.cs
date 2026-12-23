// <copyright file="PrintJpegDecoderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PrintDesigner;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>Progressive, 12-bit and CMYK JPEG pictures.</summary>
public sealed class PrintJpegDecoderTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    public void Progressive_GivesTheSameSamplesAsBaseline(int restartInterval)
    {
        int[] sampling = [2, 1, 1];
        var baseline = PrintTestJpeg.Build((40, 24), sampling, Noise, restartInterval: restartInterval);
        var progressive = PrintTestJpeg.Build((40, 24), sampling, Noise, progressive: true, restartInterval: restartInterval);

        var expected = PrintImageDecoder.DecodePixels(baseline);
        var actual = PrintImageDecoder.DecodePixels(progressive);

        Assert.NotNull(expected);
        Assert.NotNull(actual);
        Assert.Equal((40, 24, 3), (actual.Width, actual.Height, actual.Components));
        Assert.Equal(expected.Data.ToArray(), actual.Data.ToArray());
        Assert.True(PrintImageDecoder.Decode(progressive)!.IsJpeg);
    }

    [Fact]
    public void Progressive_LongRunsOfEmptyBandsAreRead()
    {
        // Only a few coefficients are set, so whole runs of blocks have an empty band.
        static int Sparse(int component, int column, int row, int index) => (index, column + (100 * (component + row))) switch
        {
            (0, _) => 80,
            (40, 707) => -3,
            (1, 0) => 5,
            _ => 0,
        };
        var baseline = PrintTestJpeg.Build((64, 64), [1], Sparse);
        var progressive = PrintTestJpeg.Build((64, 64), [1], Sparse, progressive: true);

        var actual = PrintImageDecoder.DecodePixels(progressive);

        Assert.NotNull(actual);
        Assert.Equal(PrintImageDecoder.DecodePixels(baseline)!.Data.ToArray(), actual.Data.ToArray());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TwelveBit_IsReducedToEightBits_ForEveryOutput(bool progressive)
    {
        // A flat block: DC = 8 x (sample - 2048).
        var file = PrintTestJpeg.Build((8, 8), [1], (_, _, _, index) => index == 0 ? 8 * (3200 - 2048) : 0, progressive, precision: 12);

        var image = PrintImageDecoder.Decode(file);

        Assert.NotNull(image);
        Assert.False(image.IsJpeg);
        Assert.Equal(1, image.Components);
        Assert.All(image.Data.ToArray(), sample => Assert.Equal(200, sample));
    }

    [Theory]
    [InlineData(null, new[] { 0, 255, 255, 0 }, new byte[] { 255, 0, 0 })]
    [InlineData(0, new[] { 0, 255, 255, 255 }, new byte[] { 0, 255, 255 })]
    [InlineData(2, new[] { 0, 128, 128, 255 }, new byte[] { 255, 255, 255 })]
    public void Cmyk_AndYcck_AreConvertedToRgb(int? transform, int[] inks, byte[] rgb)
    {
        var file = PrintTestJpeg.Build((8, 8), [1, 1, 1, 1], (component, _, _, index) => index == 0 ? 8 * (inks[component] - 128) : 0, adobeTransform: (byte?)transform);

        var image = PrintImageDecoder.Decode(file);

        Assert.NotNull(image);
        Assert.Equal((false, 3), (image.IsJpeg, image.Components));
        Assert.Equal(rgb, image.Data.Span[..3].ToArray());
    }

    [Fact]
    public void Progressive_WithoutEndMarkerIsRead_AndACutScanIsNot()
    {
        var file = PrintTestJpeg.Build((16, 16), [1], Noise, progressive: true);

        Assert.NotNull(PrintImageDecoder.DecodePixels(file[..^2]));
        Assert.Null(PrintImageDecoder.DecodePixels(file[..400]));
        var firstScan = Enumerable.Range(0, file.Length - 1).First(index => file[index] == 0xFF && file[index + 1] == 0xDA);
        Assert.Null(PrintImageDecoder.DecodePixels(file[..(firstScan + 12)]));
    }

    private static int Noise(int component, int column, int row, int index)
    {
        var seed = ((((component * 31) + column) * 31) + row) * 31;
        var value = ((seed + (index * 17)) % 23) - 11;
        var detail = index % 5 == 0 ? value / (1 + (index / 16)) : 0;
        return index == 0 ? value * 20 : detail;
    }
}
