// <copyright file="PrintImageFormatsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable MA0136 // The multi-line SVG documents are written as raw strings; their line endings do not matter.

using System.Text;
using FatturaFacile.Application.PrintDesigner;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>The picture formats of the letterhead beyond 8-bit PNG and JPEG: deep, packed and interlaced PNG, GIF, SVG and the JPEG pixels.</summary>
public sealed class PrintImageFormatsTests
{
    private const string Svg = "xmlns=\"http://www.w3.org/2000/svg\"";

    private const string SmallJpeg = "/9j/4AAQSkZJRgABAQEAYABgAAD/2wBDAAMCAgMCAgMDAwMEAwMEBQgFBQQEBQoHBwYIDAoMDAsKCwsNDhIQDQ4RDgsLEBYQERMUFRUVDA8XGBYUGBIUFRT/2wBDAQMEBAUEBQkFBQkUDQsNFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBT/wAARCAAQABADASIAAhEBAxEB/8QAHwAAAQUBAQEBAQEAAAAAAAAAAAECAwQFBgcICQoL/8QAtRAAAgEDAwIEAwUFBAQAAAF9AQIDAAQRBRIhMUEGE1FhByJxFDKBkaEII0KxwRVS0fAkM2JyggkKFhcYGRolJicoKSo0NTY3ODk6Q0RFRkdISUpTVFVWV1hZWmNkZWZnaGlqc3R1dnd4eXqDhIWGh4iJipKTlJWWl5iZmqKjpKWmp6ipqrKztLW2t7i5usLDxMXGx8jJytLT1NXW19jZ2uHi4+Tl5ufo6erx8vP09fb3+Pn6/8QAHwEAAwEBAQEBAQEBAQAAAAAAAAECAwQFBgcICQoL/8QAtREAAgECBAQDBAcFBAQAAQJ3AAECAxEEBSExBhJBUQdhcRMiMoEIFEKRobHBCSMzUvAVYnLRChYkNOEl8RcYGRomJygpKjU2Nzg5OkNERUZHSElKU1RVVldYWVpjZGVmZ2hpanN0dXZ3eHl6goOEhYaHiImKkpOUlZaXmJmaoqOkpaanqKmqsrO0tba3uLm6wsPExcbHyMnK0tPU1dbX2Nna4uPk5ebn6Onq8vP09fb3+Pn6/9oADAMBAAIRAxEAPwD8qq/qor+Vev6qKAP/2Q==";

    private static readonly byte[] Palette = [255, 0, 0, 0, 255, 0, 0, 0, 255, 255, 255, 255];

    [Fact]
    public void Png_SixteenBitSamplesKeepTheirHighByte()
    {
        var file = PrintTestImages.PngPacked(2, 1, colorType: 2, depth: 16, interlaced: false, (x, _) => x == 0 ? [0x1234, 0x5678, 0x9ABC] : [0xFFFF, 0, 0x8000]);

        var image = PrintImageDecoder.Decode(file);

        Assert.NotNull(image);
        Assert.Equal(3, image.Components);
        Assert.Equal(new byte[] { 0x12, 0x56, 0x9A, 0xFF, 0x00, 0x80 }, image.Data.ToArray());
        Assert.True(image.Alpha.IsEmpty);
    }

    [Fact]
    public void Png_SixteenBitGrayWithAlphaIsSplit()
    {
        var file = PrintTestImages.PngPacked(2, 1, colorType: 4, depth: 16, interlaced: true, (x, _) => x == 0 ? [0x4000, 0xFFFF] : [0xFF00, 0x2000]);

        var image = PrintImageDecoder.Decode(file);

        Assert.NotNull(image);
        Assert.Equal(1, image.Components);
        Assert.Equal(new byte[] { 0x40, 0xFF }, image.Data.ToArray());
        Assert.Equal(new byte[] { 0xFF, 0x20 }, image.Alpha.ToArray());
    }

    [Fact]
    public void Png_InterlacedPixelsLandWhereTheyBelong()
    {
        static int[] Sample(int x, int y) => [x * 40, y * 40, x + y];
        var plain = PrintImageDecoder.Decode(PrintTestImages.PngPacked(5, 5, colorType: 2, depth: 8, interlaced: false, Sample));
        var woven = PrintImageDecoder.Decode(PrintTestImages.PngPacked(5, 5, colorType: 2, depth: 8, interlaced: true, Sample));

        Assert.NotNull(plain);
        Assert.NotNull(woven);
        Assert.Equal(plain.Data.ToArray(), woven.Data.ToArray());
        Assert.Equal(new byte[] { 160, 160, 8 }, woven.Data.ToArray().Skip(72).Take(3).ToArray());
    }

    [Theory]
    [InlineData(1, 1, 255)]
    [InlineData(2, 1, 85)]
    [InlineData(4, 5, 85)]
    public void Png_PackedGrayIsExpandedTo8Bits(int depth, int value, int expected)
    {
        var image = PrintImageDecoder.Decode(PrintTestImages.PngPacked(3, 1, colorType: 0, depth, interlaced: false, (x, _) => [x == 1 ? value : 0]));

        Assert.NotNull(image);
        Assert.Equal(new byte[] { 0, (byte)expected, 0 }, image.Data.ToArray());
    }

    [Fact]
    public void Png_PackedPaletteWithTransparency()
    {
        var palette = PrintTestImages.RawChunk("PLTE", [255, 0, 0, 0, 255, 0, 0, 0, 255]);
        var transparency = PrintTestImages.RawChunk("tRNS", [255, 128]);
        var file = PrintTestImages.PngPacked(3, 1, colorType: 3, depth: 4, interlaced: true, (x, _) => [x], palette, transparency);

        var image = PrintImageDecoder.Decode(file);

        Assert.NotNull(image);
        Assert.Equal(new byte[] { 255, 0, 0, 0, 255, 0, 0, 0, 255 }, image.Data.ToArray());
        Assert.Equal(new byte[] { 255, 128, 255 }, image.Alpha.ToArray());
    }

    [Fact]
    public void Png_TransparentColourKeysOfGrayAndRgb()
    {
        var grayKey = PrintTestImages.RawChunk("tRNS", [0, 7]);
        var gray = PrintImageDecoder.Decode(PrintTestImages.PngPacked(2, 1, colorType: 0, depth: 8, interlaced: false, (x, _) => [x == 0 ? 7 : 9], grayKey));
        var rgbKey = PrintTestImages.RawChunk("tRNS", [0, 1, 0, 2, 0, 3]);
        var rgb = PrintImageDecoder.Decode(PrintTestImages.PngPacked(2, 1, colorType: 2, depth: 8, interlaced: false, (x, _) => x == 0 ? [1, 2, 3] : [1, 2, 4], rgbKey));
        var short16 = PrintImageDecoder.Decode(PrintTestImages.PngPacked(1, 1, colorType: 2, depth: 8, interlaced: false, (_, _) => [1, 2, 3], PrintTestImages.RawChunk("tRNS", [0, 1])));

        Assert.NotNull(gray);
        Assert.Equal(new byte[] { 0, 255 }, gray.Alpha.ToArray());
        Assert.NotNull(rgb);
        Assert.Equal(new byte[] { 0, 255 }, rgb.Alpha.ToArray());
        Assert.NotNull(short16);
        Assert.Equal(new byte[] { 255 }, short16.Alpha.ToArray());
    }

    [Fact]
    public void Png_RefusesADepthTheColourTypeDoesNotAllow_AndAnUnknownInterlaceMethod()
    {
        var depth = PrintTestImages.PngPacked(2, 1, colorType: 2, depth: 8, interlaced: false, (_, _) => [1, 2, 3]);
        depth[24] = 4;
        var palette = PrintTestImages.PngPacked(2, 1, colorType: 3, depth: 8, interlaced: false, (_, _) => [0], PrintTestImages.RawChunk("PLTE", [1, 2, 3]));
        palette[24] = 16;
        var interlace = PrintTestImages.PngPacked(2, 1, colorType: 2, depth: 8, interlaced: false, (_, _) => [1, 2, 3]);
        interlace[28] = 2;
        var wide = PrintTestImages.PngPacked(2, 1, colorType: 2, depth: 8, interlaced: false, (_, _) => [1, 2, 3]);
        wide[24] = 32;

        Assert.Null(PrintImageDecoder.Decode(depth));
        Assert.Null(PrintImageDecoder.Decode(palette));
        Assert.Null(PrintImageDecoder.Decode(interlace));
        Assert.Null(PrintImageDecoder.Decode(wide));
    }

    [Fact]
    public void Gif_ReadsTheColoursAndTheTransparentIndex()
    {
        var file = PrintTestImages.Gif(2, 2, Palette, [0, 1, 2, 3], transparent: 3);

        var image = PrintImageDecoder.Decode(file);

        Assert.NotNull(image);
        Assert.Equal((2, 2, 3, false), (image.Width, image.Height, image.Components, image.IsJpeg));
        Assert.Equal(new byte[] { 255, 0, 0, 0, 255, 0, 0, 0, 255, 0, 0, 0 }, image.Data.ToArray());
        Assert.Equal(new byte[] { 255, 255, 255, 0 }, image.Alpha.ToArray());
    }

    [Fact]
    public void Gif_InterlacedRowsAreRestoredToPictureOrder()
    {
        var indexes = Enumerable.Range(0, 10).Select(row => (byte)(row % 3)).ToArray();

        var image = PrintImageDecoder.Decode(PrintTestImages.Gif(1, 10, Palette, indexes, interlaced: true));

        Assert.NotNull(image);
        var expected = indexes.SelectMany(index => Palette.Skip(index * 3).Take(3)).ToArray();
        Assert.Equal(expected, image.Data.ToArray());
        Assert.All(image.Alpha.ToArray(), value => Assert.Equal(255, value));
    }

    [Fact]
    public void Gif_ADamagedFileIsNotDrawn()
    {
        var file = PrintTestImages.Gif(2, 2, Palette, [0, 1, 2, 3]);
        var noTable = file.ToArray();
        noTable[10] = 0;
        var zeroWidth = file.ToArray();
        zeroWidth[6] = 0;
        zeroWidth[7] = 0;
        var unknownBlock = file.ToArray();
        unknownBlock[Array.IndexOf(unknownBlock, (byte)0x2C, 13)] = 0x99;
        var badCodeSize = file.ToArray();
        badCodeSize[Array.IndexOf(badCodeSize, (byte)0x2C, 13) + 10] = 12;

        Assert.Null(PrintImageDecoder.Decode(file[..20]));
        Assert.Null(PrintImageDecoder.Decode(file[..^6]));
        Assert.Null(PrintImageDecoder.Decode(noTable));
        Assert.Null(PrintImageDecoder.Decode(zeroWidth));
        Assert.Null(PrintImageDecoder.Decode(unknownBlock));
        Assert.Null(PrintImageDecoder.Decode(badCodeSize));
        Assert.Null(PrintImageDecoder.Decode("GIF89a"u8));
    }

    [Fact]
    public void Gif_AFrameThatDoesNotCoverTheScreenLeavesTheRestTransparent()
    {
        var file = PrintTestImages.Gif(2, 1, Palette, [1, 2]);
        file[Array.IndexOf(file, (byte)0x2C, 13) + 5] = 1;

        var image = PrintImageDecoder.Decode(file);

        Assert.NotNull(image);
        Assert.Equal(new byte[] { 0, 255, 0, 0, 0, 0 }, image.Data.ToArray());
        Assert.Equal(new byte[] { 255, 0 }, image.Alpha.ToArray());
    }

    [Fact]
    public void Svg_ARectangleIsRasterisedToAKeptAspectBitmap()
    {
        var image = Rasterise($"<svg {Svg} viewBox=\"0 0 20 10\"><rect x=\"0\" y=\"0\" width=\"10\" height=\"10\" fill=\"#ff0000\"/></svg>");

        Assert.Equal((1000, 500, 3, false), (image.Width, image.Height, image.Components, image.IsJpeg));
        Assert.Equal((255, 0, 0, 255), Pixel(image, 250, 250));
        Assert.Equal(0, Pixel(image, 750, 250).A);
    }

    [Theory]
    [InlineData("width=\"40mm\" height=\"20mm\"", 1000, 500)]
    [InlineData("width=\"10\" height=\"20\"", 500, 1000)]
    [InlineData("width=\"1in\" height=\"72pt\"", 1000, 1000)]
    [InlineData("width=\"2cm\" height=\"4cm\"", 500, 1000)]
    [InlineData("width=\"8px\" height=\"4\"", 1000, 500)]
    public void Svg_TheSizeComesFromWidthAndHeightWithoutAViewBox(string size, int width, int height)
    {
        var image = Rasterise($"<svg {Svg} {size}><rect width=\"4\" height=\"4\"/></svg>");

        Assert.Equal((width, height), (image.Width, image.Height));
    }

    [Fact]
    public void Svg_ShapesStrokesAndStylesAreDrawn()
    {
        var image = Rasterise(
            $"""
            <svg {Svg} viewBox="0 0 100 100">
              <circle cx="20" cy="20" r="10" fill="rgb(0, 128, 255)"/>
              <ellipse cx="60" cy="20" rx="10" ry="5" style="fill:#00ff00;opacity:1"/>
              <line x1="0" y1="50" x2="100" y2="50" stroke="black" stroke-width="10"/>
              <polygon points="10,70 30,70 20,90" fill="blue" fill-opacity="1"/>
              <polyline points="50,70 70,90 90,70" fill="none" stroke="red" stroke-width="4" stroke-opacity="1"/>
              <rect x="70" y="5" width="20" height="20" rx="4" fill="white" stroke="gray"/>
            </svg>
            """);

        Assert.Equal((0, 128, 255, 255), Pixel(image, 200, 200));
        Assert.Equal((0, 255, 0, 255), Pixel(image, 600, 200));
        Assert.Equal((0, 0, 0, 255), Pixel(image, 500, 500));
        Assert.Equal((0, 0, 255, 255), Pixel(image, 200, 760));
        Assert.Equal(255, Pixel(image, 600, 800).A);
        Assert.Equal(0, Pixel(image, 500, 300).A);
        Assert.Equal((255, 255, 255, 255), Pixel(image, 800, 150));
    }

    [Fact]
    public void Svg_PathsCoverEveryCommand()
    {
        var image = Rasterise(
            $"""
            <svg {Svg} viewBox="0 0 100 100">
              <path d="M10 10 H40 V40 H10 Z" fill="#111111"/>
              <path d="m50 10 l30 0 l0 30 l-30 0 z" fill="#222222"/>
              <path d="M10 60 C10 50 40 50 40 60 S70 70 40 80 Q25 90 10 80 T10 60 Z" fill="#333333"/>
              <path d="M60 60 A15 15 0 1 1 90 60 a15 15 0 0 1 -30 0" fill="#444444"/>
              <path d="M5 95 L95 95" stroke="#555555" stroke-width="2" fill="none"/>
              <path d="M0 0 L" fill="red"/>
            </svg>
            """);

        Assert.Equal((17, 17, 17, 255), Pixel(image, 250, 250));
        Assert.Equal((34, 34, 34, 255), Pixel(image, 650, 250));
        Assert.Equal(255, Pixel(image, 250, 580).A);
        Assert.Equal((68, 68, 68, 255), Pixel(image, 750, 600));
        Assert.Equal(255, Pixel(image, 500, 950).A);
    }

    [Fact]
    public void Svg_TheEvenOddRuleLeavesAHole_AndTheNonZeroRuleDoesNot()
    {
        const string Squares = "M10 10 H90 V90 H10 Z M30 30 H70 V70 H30 Z";
        var hole = Rasterise($"<svg {Svg} viewBox=\"0 0 100 100\"><path d=\"{Squares}\" fill-rule=\"evenodd\"/></svg>");
        var solid = Rasterise($"<svg {Svg} viewBox=\"0 0 100 100\"><path d=\"{Squares}\"/></svg>");

        Assert.Equal(0, Pixel(hole, 500, 500).A);
        Assert.Equal(255, Pixel(hole, 200, 500).A);
        Assert.Equal(255, Pixel(solid, 500, 500).A);
    }

    [Fact]
    public void Svg_GroupsApplyTransformsAndOpacity_AndHiddenOrDefinedShapesAreSkipped()
    {
        var image = Rasterise(
            $"""
            <svg {Svg} viewBox="0 0 100 100">
              <defs><rect id="x" width="100" height="100" fill="red"/><linearGradient id="g"><stop offset="0" stop-color="#00ff00"/><stop offset="1" stop-color="red"/></linearGradient></defs>
              <g transform="translate(50 0) scale(1 1)" opacity="0.5"><rect width="20" height="20" fill="black"/></g>
              <g transform="rotate(90 10 70)"><rect x="0" y="60" width="20" height="10" fill="#0000ff"/></g>
              <g transform="matrix(1 0 0 1 0 0) skewX(0) skewY(0) bogus(1)"><rect x="0" y="40" width="10" height="10" fill="url('#g')"/></g>
              <rect x="30" y="40" width="10" height="10" fill="url(#missing)"/>
              <rect x="40" y="40" width="10" height="10" fill="url(broken"/>
              <rect x="0" y="0" width="30" height="30" display="none"/>
              <rect x="0" y="0" width="30" height="30" visibility="hidden"/>
              <g display="none"><rect x="60" y="60" width="30" height="30"/></g>
              <image x="1" y="1" width="9" height="9"/>
              <use href="#x"/>
              <rect x="80" y="80" width="10" height="10" fill="none" stroke="none"/>
              <rect x="80" y="40" width="10" height="10" fill="inherit"/>
            </svg>
            """);

        var (red, green, blue, alpha) = Pixel(image, 600, 100);
        Assert.Equal((0, 0, 0), (red, green, blue));
        Assert.InRange(alpha, 126, 129);
        // Half way between the two stops of the gradient.
        var (startRed, startGreen, _, startAlpha) = Pixel(image, 50, 450);
        Assert.InRange(startRed, 126, 130);
        Assert.InRange(startGreen, 126, 130);
        Assert.Equal(255, startAlpha);
        Assert.Equal(0, Pixel(image, 100, 100).A);
        Assert.Equal(0, Pixel(image, 750, 750).A);
        Assert.Equal(0, Pixel(image, 350, 450).A);
        Assert.Equal(0, Pixel(image, 450, 450).A);
        Assert.Equal(255, Pixel(image, 850, 450).A);
        Assert.Equal(0, Pixel(image, 850, 850).A);
    }

    [Fact]
    public void Svg_ColoursAreReadInEveryNotation()
    {
        Assert.Equal((255, 170, 0), PrintSvgColorFor("#fa0"));
        Assert.Equal((18, 52, 86), PrintSvgColorFor("#123456"));
        Assert.Equal((255, 0, 128), PrintSvgColorFor("rgb(100%, 0%, 50%)"));
        Assert.Equal((255, 165, 0), PrintSvgColorFor("ORANGE"));
        Assert.Equal((0, 0, 0), PrintSvgColorFor("currentColor"));
        Assert.Null(PrintSvgColorFor("none"));
        Assert.Null(PrintSvgColorFor("#12"));
        Assert.Null(PrintSvgColorFor("rgb(1,2)"));
        Assert.Null(PrintSvgColorFor("rgb(a,b,c)"));
        Assert.Null(PrintSvgColorFor(string.Empty));
        Assert.Null(PrintSvgColorFor("#zzzzzz"));
    }

    [Fact]
    public void Svg_RefusesWhatItCannotDraw()
    {
        Assert.Null(PrintImageDecoder.Decode(Encoding.UTF8.GetBytes($"<svg {Svg}><rect width=\"1\" height=\"1\"/></svg>")));
        Assert.Null(PrintImageDecoder.Decode(Encoding.UTF8.GetBytes($"<svg {Svg} viewBox=\"0 0 0 10\"/>")));
        Assert.Null(PrintImageDecoder.Decode(Encoding.UTF8.GetBytes($"<svg {Svg} width=\"50%\" height=\"50%\"/>")));
        Assert.Null(PrintImageDecoder.Decode(Encoding.UTF8.GetBytes($"<svg {Svg} viewBox=\"0 0 10 10\"><rect")));
        Assert.Null(PrintImageDecoder.Decode(Encoding.UTF8.GetBytes($"<html><svg {Svg} viewBox=\"0 0 10 10\"/></html>")));
        Assert.Null(PrintImageDecoder.Decode(Encoding.UTF8.GetBytes($"<!DOCTYPE svg [<!ENTITY x \"y\">]><svg {Svg} viewBox=\"0 0 10 10\"/>")));
        Assert.Null(PrintImageDecoder.Decode("plain text"u8));
    }

    [Fact]
    public void Svg_ABomAndLeadingSpaceAreAccepted()
    {
        var bytes = new byte[] { 0xEF, 0xBB, 0xBF }.Concat(Encoding.UTF8.GetBytes($"\r\n  <svg {Svg} viewBox=\"0 0 10 10\"><rect width=\"10\" height=\"10\"/></svg>")).ToArray();

        var image = PrintImageDecoder.Decode(bytes);

        Assert.NotNull(image);
        Assert.Equal((1000, 1000), (image.Width, image.Height));
    }

    [Fact]
    public void Svg_AMalformedPathStopsWhereItBreaks()
    {
        var image = Rasterise($"<svg {Svg} viewBox=\"0 0 100 100\"><path d=\"M10 10 H50 V50 H10 Z X 60 60 L90 90 L90 60\" fill=\"black\"/></svg>");

        Assert.Equal(255, Pixel(image, 250, 250).A);
        Assert.Equal(0, Pixel(image, 800, 700).A);
    }

    [Fact]
    public void Jpeg_ABaselinePictureIsDecodedToSamples()
    {
        var file = Convert.FromBase64String(SmallJpeg);

        var kept = PrintImageDecoder.Decode(file);
        var pixels = PrintImageDecoder.DecodePixels(file);

        Assert.NotNull(kept);
        Assert.True(kept.IsJpeg);
        Assert.NotNull(pixels);
        Assert.False(pixels.IsJpeg);
        Assert.Equal((16, 16, 3), (pixels.Width, pixels.Height, pixels.Components));
        Assert.True(pixels.Data.Span[0] < 40);
        Assert.True(pixels.Data.Span[15 * 3] > 215);
        Assert.True(pixels.Data.Span[((15 * 16) + 15) * 3] > 215);
    }

    [Fact]
    public void Jpeg_ThingsThatAreNotDecodedAreNotDrawnAsPixels()
    {
        var file = Convert.FromBase64String(SmallJpeg);
        var truncated = file[..300];
        var progressive = PrintTestImages.Jpeg(8, 8, marker: 0xC2);
        var headerOnly = PrintTestImages.Jpeg(8, 8);
        var noTables = file.ToArray();
        var scan = Enumerable.Range(0, noTables.Length - 1).Last(index => noTables[index] == 0xFF && noTables[index + 1] == 0xDA);
        noTables[scan + 5] = 7;

        Assert.Null(PrintImageDecoder.DecodePixels(truncated));
        Assert.Null(PrintImageDecoder.DecodePixels(progressive));
        Assert.Null(PrintImageDecoder.DecodePixels(headerOnly));
        Assert.Null(PrintImageDecoder.DecodePixels(noTables));
        Assert.Null(PrintImageDecoder.DecodePixels([0xFF, 0xD8, 0x12]));
        Assert.Null(PrintImageDecoder.DecodePixels("not a picture"u8));
        Assert.Equal(PrintImageDecoder.Decode(PrintTestImages.Png(1, 1, colorType: 0, (_, _) => [9]))!.Data.ToArray(), PrintImageDecoder.DecodePixels(PrintTestImages.Png(1, 1, colorType: 0, (_, _) => [9]))!.Data.ToArray());
    }

    private static (int R, int G, int B)? PrintSvgColorFor(string text)
    {
        var image = Rasterise($"<svg {Svg} viewBox=\"0 0 1 1\"><rect width=\"1\" height=\"1\" fill=\"{text}\"/></svg>", allowEmpty: true);
        return image is null || Pixel(image, 500, 500).A == 0 ? null : (Pixel(image, 500, 500).R, Pixel(image, 500, 500).G, Pixel(image, 500, 500).B);
    }

    private static PrintDecodedImage Rasterise(string svg) => Rasterise(svg, allowEmpty: false)!;

    private static PrintDecodedImage? Rasterise(string svg, bool allowEmpty)
    {
        var image = PrintImageDecoder.Decode(Encoding.UTF8.GetBytes(svg));
        if (!allowEmpty)
        {
            Assert.NotNull(image);
        }

        return image;
    }

    private static (int R, int G, int B, int A) Pixel(PrintDecodedImage image, int x, int y)
    {
        var index = (y * image.Width) + x;
        var data = image.Data.Span;
        return (data[index * 3], data[(index * 3) + 1], data[(index * 3) + 2], image.Alpha.Span[index]);
    }
}
