// <copyright file="PrintImageDecoderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;
using FatturaFacile.Application.PrintDesigner;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>The PNG and JPEG reader of the PDF renderer.</summary>
public sealed class PrintImageDecoderTests
{
    private static readonly Func<int, int, byte[]> Rgb = (x, y) => [(byte)(10 + x), (byte)(20 + y), (byte)(x * y)];

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void Png_RgbRoundTripsWithEveryFilterType(int filter)
    {
        var file = PrintTestImages.Png(5, 4, colorType: 2, Rgb, (byte)filter);

        var image = PrintImageDecoder.Decode(file);

        Assert.NotNull(image);
        Assert.False(image.IsJpeg);
        Assert.Equal((5, 4, 3), (image.Width, image.Height, image.Components));
        Assert.True(image.Alpha.IsEmpty);
        var expected = new List<byte>();
        for (var y = 0; y < 4; y++)
        {
            for (var x = 0; x < 5; x++)
            {
                expected.AddRange(Rgb(x, y));
            }
        }

        Assert.Equal(expected, image.Data.ToArray());
    }

    [Fact]
    public void Png_RgbaIsSplitIntoColourAndAlpha()
    {
        var file = PrintTestImages.Png(3, 2, colorType: 6, (x, y) => [1, 2, 3, (byte)(100 + x + y)], filter: 4);

        var image = PrintImageDecoder.Decode(file);

        Assert.NotNull(image);
        Assert.Equal(3, image.Components);
        Assert.Equal([1, 2, 3, 1, 2, 3, 1, 2, 3, 1, 2, 3, 1, 2, 3, 1, 2, 3], image.Data.ToArray());
        Assert.Equal([100, 101, 102, 101, 102, 103], image.Alpha.ToArray());
    }

    [Fact]
    public void Png_GrayAndGrayAlpha()
    {
        var gray = PrintImageDecoder.Decode(PrintTestImages.Png(2, 2, colorType: 0, (x, y) => [(byte)(x + (2 * y))]));
        var grayAlpha = PrintImageDecoder.Decode(PrintTestImages.Png(2, 1, colorType: 4, (x, _) => [(byte)(50 + x), (byte)(200 + x)], filter: 3));

        Assert.NotNull(gray);
        Assert.Equal(1, gray.Components);
        Assert.Equal([0, 1, 2, 3], gray.Data.ToArray());
        Assert.True(gray.Alpha.IsEmpty);
        Assert.NotNull(grayAlpha);
        Assert.Equal(1, grayAlpha.Components);
        Assert.Equal([50, 51], grayAlpha.Data.ToArray());
        Assert.Equal([200, 201], grayAlpha.Alpha.ToArray());
    }

    [Fact]
    public void Png_PaletteBecomesRgb_WithTheAlphaOfTheTransparencyChunk()
    {
        byte[] palette = [255, 0, 0, 0, 255, 0];
        var opaque = PrintImageDecoder.Decode(PrintTestImages.Png(2, 1, colorType: 3, (x, _) => [(byte)x], palette: (palette, null)));
        var transparent = PrintImageDecoder.Decode(PrintTestImages.Png(3, 1, colorType: 3, (x, _) => [(byte)x], palette: (palette, [10])));

        Assert.NotNull(opaque);
        Assert.Equal([255, 0, 0, 0, 255, 0], opaque.Data.ToArray());
        Assert.True(opaque.Alpha.IsEmpty);
        Assert.NotNull(transparent);

        // The entry 1 has no transparency value (opaque) and the entry 2 is outside the palette (black).
        Assert.Equal([10, 255, 255], transparent.Alpha.ToArray());
        Assert.Equal([0, 0, 0], transparent.Data.ToArray()[6..9]);
    }

    [Fact]
    public void Png_PaletteWithoutPaletteChunkIsNotDrawn() =>
        Assert.Null(PrintImageDecoder.Decode(PrintTestImages.Png(2, 1, colorType: 3, (x, _) => [(byte)x])));

    [Fact]
    public void Png_RefusesWhatItCannotRead()
    {
        Assert.Null(PrintImageDecoder.Decode(PrintTestImages.Png(2, 2, colorType: 2, Rgb, format: (16, 0))));
        Assert.Null(PrintImageDecoder.Decode(PrintTestImages.Png(2, 2, colorType: 2, Rgb, format: (8, 1))));
        Assert.Null(PrintImageDecoder.Decode(PrintTestImages.Png(2, 2, colorType: 5, Rgb)));
        Assert.Null(PrintImageDecoder.Decode(PrintTestImages.Png(0, 2, colorType: 2, Rgb)));
    }

    [Fact]
    public void Png_RefusesDamagedFiles()
    {
        var head = PrintTestImages.PngSignature().Concat(PrintTestImages.RawChunk("IHDR", Header(4, 4, 2))).ToArray();
        byte[] hugeChunk = [0x7F, 0xFF, 0xFF, 0xFF, 0x49, 0x44, 0x41, 0x54, 0, 0, 0, 0];
        byte[] negativeChunk = [0xFF, 0xFF, 0xFF, 0xFF, 0x49, 0x44, 0x41, 0x54, 0, 0, 0, 0];
        var withoutData = head.Concat(PrintTestImages.RawChunk("IEND", [])).ToArray();
        var notZlib = head.Concat(PrintTestImages.RawChunk("IDAT", [1, 2, 3, 4, 5, 6])).ToArray();
        var shortHeader = PrintTestImages.PngSignature().Concat(PrintTestImages.RawChunk("IHDR", [1, 2, 3])).ToArray();
        var hugeImage = PrintTestImages.PngSignature().Concat(PrintTestImages.RawChunk("IHDR", Header(5000, 5000, 0))).Concat(PrintTestImages.RawChunk("IDAT", [1, 2])).ToArray();

        Assert.Null(PrintImageDecoder.Decode(head.Concat(hugeChunk).ToArray()));
        Assert.Null(PrintImageDecoder.Decode(head.Concat(negativeChunk).ToArray()));
        Assert.Null(PrintImageDecoder.Decode(withoutData));
        Assert.Null(PrintImageDecoder.Decode(notZlib));
        Assert.Null(PrintImageDecoder.Decode(shortHeader));
        Assert.Null(PrintImageDecoder.Decode(hugeImage));
    }

    [Fact]
    public void Png_ClaimingMoreRowsThanItCarriesIsNotDrawn()
    {
        var file = PrintTestImages.Png(4, 2, colorType: 2, Rgb);
        BinaryPrimitives.WriteInt32BigEndian(file.AsSpan(8 + 8 + 4), 40);

        Assert.Null(PrintImageDecoder.Decode(file));
    }

    [Theory]
    [InlineData(0xC0, 3)]
    [InlineData(0xC2, 3)]
    [InlineData(0xC1, 1)]
    public void Jpeg_ReadsTheFrameHeader(int marker, int components)
    {
        var file = PrintTestImages.Jpeg(120, 80, components, marker: (byte)marker);

        var image = PrintImageDecoder.Decode(file);

        Assert.NotNull(image);
        Assert.True(image.IsJpeg);
        Assert.Equal((120, 80, components), (image.Width, image.Height, image.Components));
        Assert.Equal(file, image.Data.ToArray());
        Assert.True(image.Alpha.IsEmpty);
    }

    [Fact]
    public void Jpeg_RefusesWhatItCannotRead()
    {
        Assert.Null(PrintImageDecoder.Decode(PrintTestImages.Jpeg(10, 10, components: 4)));
        Assert.Null(PrintImageDecoder.Decode(PrintTestImages.Jpeg(10, 10, precision: 12)));
        Assert.Null(PrintImageDecoder.Decode(PrintTestImages.Jpeg(0, 10)));
        Assert.Null(PrintImageDecoder.Decode(PrintTestImages.Jpeg(10, 0)));
        Assert.Null(PrintImageDecoder.Decode(PrintTestImages.Jpeg(60000, 60000)));
        Assert.Null(PrintImageDecoder.Decode([0xFF, 0xD8, 0xFF, 0xD9, 0x00, 0x00]));
        Assert.Null(PrintImageDecoder.Decode([0xFF, 0xD8, 0x12, 0x34, 0x56, 0x78]));
        Assert.Null(PrintImageDecoder.Decode([0xFF, 0xD8, 0xFF, 0xC0, 0x00, 0x04, 0x00, 0x00]));
    }

    [Fact]
    public void Jpeg_SkipsFillBytesBeforeAMarker()
    {
        var file = PrintTestImages.Jpeg(30, 20);
        var withFill = new byte[] { 0xFF, 0xD8, 0xFF }.Concat(file.Skip(2)).ToArray();

        var image = PrintImageDecoder.Decode(withFill);

        Assert.NotNull(image);
        Assert.Equal(30, image.Width);
    }

    [Fact]
    public void Decode_RefusesOtherFormats()
    {
        Assert.Null(PrintImageDecoder.Decode([]));
        Assert.Null(PrintImageDecoder.Decode("GIF89a......"u8));
        Assert.Null(PrintImageDecoder.Decode("<svg xmlns=\"http://www.w3.org/2000/svg\"/>"u8));
    }

    private static byte[] Header(int width, int height, byte colorType)
    {
        var header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        header[8] = 8;
        header[9] = colorType;
        return header;
    }
}
